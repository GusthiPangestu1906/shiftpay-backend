using Microsoft.EntityFrameworkCore;
using PayrollApi.Models;

namespace PayrollApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<RoleDefinition> Roles => Set<RoleDefinition>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
    public DbSet<WorkLog> WorkLogs => Set<WorkLog>();
    public DbSet<AttendanceCorrection> AttendanceCorrections => Set<AttendanceCorrection>();
    public DbSet<PayrollRecord> PayrollRecords => Set<PayrollRecord>();
    public DbSet<FinanceTarget> FinanceTargets => Set<FinanceTarget>();
    public DbSet<FinanceTransaction> FinanceTransactions => Set<FinanceTransaction>();
    public DbSet<DailyTask> DailyTasks => Set<DailyTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoleDefinition>(entity =>
        {
            entity.HasIndex(r => r.Name).IsUnique();
            entity.Property(r => r.MinHourlyRate).HasPrecision(18, 2);
            entity.Property(r => r.DefaultHourlyRate).HasPrecision(18, 2);
            entity.Property(r => r.MaxHourlyRate).HasPrecision(18, 2);
            entity.Property(r => r.OvertimeRate).HasPrecision(18, 2);
            entity.Property(r => r.DailyWorkHours).HasPrecision(5, 2);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.HourlyRate).HasPrecision(18, 2);
            entity.Property(e => e.OvertimeRate).HasPrecision(18, 2);
            entity.Property(e => e.DailyWorkHours).HasPrecision(5, 2);
        });

        modelBuilder.Entity<WorkSchedule>(entity =>
        {
            entity.HasIndex(s => s.Name).IsUnique();
            entity.Property(s => s.DailyWorkHours).HasPrecision(5, 2);
        });

        modelBuilder.Entity<WorkLog>(entity =>
        {
            entity.Property(w => w.RegularHours).HasPrecision(8, 2);
            entity.Property(w => w.OvertimeHours).HasPrecision(8, 2);
        });

        modelBuilder.Entity<AttendanceCorrection>(entity =>
        {
            entity.HasIndex(c => new { c.EmployeeId, c.Date });
        });

        modelBuilder.Entity<PayrollRecord>(entity =>
        {
            entity.Property(p => p.RegularPay).HasPrecision(18, 2);
            entity.Property(p => p.OvertimePay).HasPrecision(18, 2);
            entity.Property(p => p.Deductions).HasPrecision(18, 2);
            entity.Property(p => p.NetSalary).HasPrecision(18, 2);
        });

        modelBuilder.Entity<FinanceTarget>(entity =>
        {
            entity.Property(f => f.Amount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<FinanceTransaction>(entity =>
        {
            entity.Property(f => f.Amount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<DailyTask>(entity =>
        {
            entity.HasIndex(t => new { t.EmployeeId, t.Date });
        });
    }
}
