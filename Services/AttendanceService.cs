using System.Globalization;
using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class AttendanceService(
    AttendanceRepository repo,
    AttendanceCorrectionRepository correctionRepo,
    EmployeeRepository employeeRepo,
    RoleRepository roleRepo,
    WorkScheduleRepository scheduleRepo)
{
    private const int MaxMonthlyCorrections = 3;
    private static readonly TimeZoneInfo LocalTz = ResolveLocalTimeZone();

    private static TimeZoneInfo ResolveLocalTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Asia/Jakarta"); }
        catch { return TimeZoneInfo.CreateCustomTimeZone("WIB", TimeSpan.FromHours(7), "WIB", "WIB"); }
    }

    private WorkSchedule ResolveSchedule(int employeeId)
    {
        var employee = employeeRepo.FindById(employeeId);
        if (employee?.CustomScheduleId is int customId && scheduleRepo.FindById(customId) is { } custom)
            return custom;

        if (employee is not null)
        {
            var role = roleRepo.FindById(employee.RoleId);
            if (role?.DefaultScheduleId is int roleScheduleId && scheduleRepo.FindById(roleScheduleId) is { } roleSchedule)
                return roleSchedule;
        }

        return scheduleRepo.FindAll().FirstOrDefault() ?? new WorkSchedule
        {
            Name = "Default (09:00 - 17:00)",
            WorkStartTime = "09:00",
            WorkEndTime = "17:00",
            DailyWorkHours = employee?.DailyWorkHours ?? 8m,
            BreakMinutes = 60,
            GracePeriodMinutes = 15,
            WorkDays = "Mon,Tue,Wed,Thu,Fri",
            IsFlexible = false
        };
    }

    private static (bool IsLate, int LateMinutes) EvaluateLateness(DateTime clockInUtc, WorkSchedule schedule)
    {
        if (schedule.IsFlexible) return (false, 0);
        if (!TimeSpan.TryParseExact(schedule.WorkStartTime, "hh\\:mm", CultureInfo.InvariantCulture, out var startSpan))
            return (false, 0);

        var localTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(clockInUtc, DateTimeKind.Utc), LocalTz);
        var graceLimit = startSpan + TimeSpan.FromMinutes(schedule.GracePeriodMinutes);
        if (localTime.TimeOfDay <= graceLimit)
            return (false, 0);

        var lateMins = Math.Max(1, (int)Math.Ceiling((localTime.TimeOfDay - startSpan).TotalMinutes));
        return (true, lateMins);
    }

    private static (decimal RegularHours, decimal OvertimeHours) ComputeHours(DateTime clockInUtc, DateTime clockOutUtc, WorkSchedule schedule)
    {
        var rawHours = Math.Max(0m, (decimal)(clockOutUtc - clockInUtc).TotalHours);
        var breakHours = schedule.BreakMinutes / 60m;
        var netHours = rawHours >= (breakHours + 4m) ? Math.Max(0m, rawHours - breakHours) : rawHours;

        var standard = schedule.DailyWorkHours > 0 ? schedule.DailyWorkHours : 8m;
        var regular = Math.Round(Math.Min(netHours, standard), 2);
        var overtime = Math.Round(Math.Max(0m, netHours - standard), 2);
        return (regular, overtime);
    }

    public WorkLog ClockIn(int employeeId)
    {
        if (repo.FindOpenByEmployee(employeeId) is not null)
            throw new InvalidOperationException("You already have an active shift. Please clock out first.");

        var nowUtc = DateTime.UtcNow;
        var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, LocalTz);
        var schedule = ResolveSchedule(employeeId);
        var (isLate, lateMinutes) = EvaluateLateness(nowUtc, schedule);

        return repo.Create(new WorkLog
        {
            EmployeeId = employeeId,
            Date = nowLocal.ToString("yyyy-MM-dd"),
            ClockIn = nowUtc,
            ScheduleName = schedule.Name,
            IsLate = isLate,
            LateMinutes = lateMinutes
        });
    }

    public WorkLog ClockOut(int employeeId)
    {
        var log = repo.FindOpenByEmployee(employeeId)
            ?? throw new KeyNotFoundException("Active clock-in not found.");

        var nowUtc = DateTime.UtcNow;
        var schedule = ResolveSchedule(employeeId);
        var (regular, overtime) = ComputeHours(log.ClockIn, nowUtc, schedule);

        log.ClockOut = nowUtc;
        log.RegularHours = regular;
        log.OvertimeHours = overtime;
        if (string.IsNullOrEmpty(log.ScheduleName))
            log.ScheduleName = schedule.Name;

        return repo.Update(log);
    }

    public List<WorkLog> List(int? employeeId, string? startDate, string? endDate) =>
        repo.Query(employeeId, startDate, endDate);

    public List<AttendanceCorrection> ListCorrections(int? employeeId) =>
        correctionRepo.Query(employeeId);

    private static DateTime ParseLocalDateAndTimeToUtc(string dateStr, string timeStr)
    {
        var dt = DateTime.ParseExact($"{dateStr} {timeStr}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(dt, DateTimeKind.Unspecified), LocalTz);
    }

    public AttendanceCorrection RequestCorrection(int employeeId, CreateAttendanceCorrectionRequest req)
    {
        var (normalizedDate, type) = ValidateCorrectionRequest(employeeId, req);
        var (reqIn, reqOut) = ParseRequestedCorrectionTimes(normalizedDate, type, req);
        ValidateReferencedWorkLog(employeeId, req.WorkLogId);

        return correctionRepo.Create(new AttendanceCorrection
        {
            EmployeeId = employeeId,
            WorkLogId = req.WorkLogId,
            Date = normalizedDate,
            CorrectionType = type,
            RequestedClockIn = reqIn,
            RequestedClockOut = reqOut,
            Reason = req.Reason.Trim(),
            Status = CorrectionStatuses.Pending
        });
    }

    private (string NormalizedDate, string Type) ValidateCorrectionRequest(int employeeId, CreateAttendanceCorrectionRequest req)
    {
        if (employeeId <= 0)
            throw new ArgumentException("No employee profile linked to your account.");
        if (string.IsNullOrWhiteSpace(req.Reason))
            throw new ArgumentException("Reason for correction is required.");

        var normalizedDate = req.Date?.Trim() ?? string.Empty;
        if (!DateOnly.TryParseExact(normalizedDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            throw new ArgumentException("Invalid date format (expected YYYY-MM-DD).");

        var todayLocal = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, LocalTz));
        if (parsedDate > todayLocal)
            throw new ArgumentException("Correction date cannot be in the future.");

        if (correctionRepo.CountMonthlyForEmployee(employeeId, parsedDate.ToString("yyyy-MM")) >= MaxMonthlyCorrections)
            throw new InvalidOperationException($"Monthly correction limit ({MaxMonthlyCorrections} per month) reached.");

        var type = req.CorrectionType?.Trim() ?? CorrectionTypes.MissedClockOut;
        if (!CorrectionTypes.All.Contains(type))
            throw new ArgumentException("CorrectionType must be Missed Clock-In, Missed Clock-Out, or Both.");

        return (normalizedDate, type);
    }

    private static (DateTime? ClockIn, DateTime? ClockOut) ParseRequestedCorrectionTimes(
        string normalizedDate, string type, CreateAttendanceCorrectionRequest req)
    {
        DateTime? reqIn = null;
        DateTime? reqOut = null;

        if (type is CorrectionTypes.MissedClockIn or CorrectionTypes.Both)
        {
            if (string.IsNullOrWhiteSpace(req.RequestedClockInTime))
                throw new ArgumentException("Requested clock-in time (HH:mm) is required.");
            reqIn = ParseLocalDateAndTimeToUtc(normalizedDate, req.RequestedClockInTime.Trim());
        }

        if (type is CorrectionTypes.MissedClockOut or CorrectionTypes.Both)
        {
            if (string.IsNullOrWhiteSpace(req.RequestedClockOutTime))
                throw new ArgumentException("Requested clock-out time (HH:mm) is required.");
            reqOut = ParseLocalDateAndTimeToUtc(normalizedDate, req.RequestedClockOutTime.Trim());
        }

        return (reqIn, reqOut);
    }

    private void ValidateReferencedWorkLog(int employeeId, int? workLogId)
    {
        if (workLogId is not int logId) return;

        var existingLog = repo.FindById(logId)
            ?? throw new KeyNotFoundException("Referenced attendance log not found.");
        if (existingLog.EmployeeId != employeeId)
            throw new UnauthorizedAccessException("You can only request corrections for your own attendance logs.");
    }

    public AttendanceCorrection ReviewCorrection(int correctionId, int reviewerUserId, int reviewerEmployeeId, ReviewCorrectionRequest req)
    {
        var correction = correctionRepo.FindById(correctionId)
            ?? throw new KeyNotFoundException("Correction request not found.");

        if (correction.EmployeeId == reviewerEmployeeId && reviewerEmployeeId > 0)
            throw new UnauthorizedAccessException("You cannot approve or reject your own correction request.");
        if (correction.Status != CorrectionStatuses.Pending)
            throw new InvalidOperationException($"Correction request is already {correction.Status}.");

        correction.Status = req.Approve ? CorrectionStatuses.Approved : CorrectionStatuses.Rejected;
        correction.ReviewedByUserId = reviewerUserId;
        correction.ReviewNote = (req.ReviewNote ?? string.Empty).Trim();

        if (req.Approve)
        {
            ApplyApprovedCorrection(correction, reviewerUserId);
        }

        return correctionRepo.Update(correction);
    }

    private void ApplyApprovedCorrection(AttendanceCorrection correction, int reviewerUserId)
    {
        var schedule = ResolveSchedule(correction.EmployeeId);
        var existingLog = correction.WorkLogId is int wid ? repo.FindById(wid) : null;

        if (existingLog is null)
        {
            var created = CreateWorkLogFromCorrection(correction, schedule, reviewerUserId);
            correction.WorkLogId = created.Id;
            return;
        }

        UpdateExistingWorkLogFromCorrection(existingLog, correction, schedule, reviewerUserId);
    }

    private WorkLog CreateWorkLogFromCorrection(AttendanceCorrection correction, WorkSchedule schedule, int reviewerUserId)
    {
        var clockIn = correction.RequestedClockIn ?? ParseLocalDateAndTimeToUtc(correction.Date, schedule.WorkStartTime);
        var clockOut = correction.RequestedClockOut ?? ParseLocalDateAndTimeToUtc(correction.Date, schedule.WorkEndTime);
        if (clockOut < clockIn) clockOut = clockOut.AddDays(1);

        var log = new WorkLog
        {
            EmployeeId = correction.EmployeeId,
            Date = correction.Date,
            ClockIn = clockIn,
            ClockOut = clockOut
        };
        ApplyRecalculatedMetrics(log, schedule, correction.Reason, reviewerUserId);
        return repo.Create(log);
    }

    private void UpdateExistingWorkLogFromCorrection(WorkLog log, AttendanceCorrection correction, WorkSchedule schedule, int reviewerUserId)
    {
        if (correction.RequestedClockIn is DateTime newIn) log.ClockIn = newIn;
        if (correction.RequestedClockOut is DateTime newOut) log.ClockOut = newOut;
        if (log.ClockOut is DateTime finalOut && finalOut < log.ClockIn)
            log.ClockOut = finalOut.AddDays(1);

        ApplyRecalculatedMetrics(log, schedule, correction.Reason, reviewerUserId);
        repo.Update(log);
    }

    private static void ApplyRecalculatedMetrics(WorkLog log, WorkSchedule schedule, string reason, int reviewerUserId)
    {
        if (log.ClockOut is DateTime clockOut)
        {
            var (regular, overtime) = ComputeHours(log.ClockIn, clockOut, schedule);
            log.RegularHours = regular;
            log.OvertimeHours = overtime;
        }

        var (isLate, lateMinutes) = EvaluateLateness(log.ClockIn, schedule);
        log.IsLate = isLate;
        log.LateMinutes = lateMinutes;
        log.ScheduleName = string.IsNullOrEmpty(log.ScheduleName) ? schedule.Name : log.ScheduleName;
        log.IsCorrected = true;
        log.CorrectionReason = reason;
        log.CorrectedByUserId = reviewerUserId;
    }
}
