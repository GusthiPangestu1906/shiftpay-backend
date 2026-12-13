# ShiftPay Backend

ASP.NET Core 8 LTS Clean Architecture REST API for **ShiftPay** (Work-Hour Payroll, RBAC Master Roles & Salary Bands, Attendance Tracking, and Cashflow Sync).

## Run with Docker

```powershell
docker build -t shiftpay-backend .
docker run -p 4000:4000 shiftpay-backend
```

- **API Base**: `http://localhost:4000`
- **Swagger UI**: `http://localhost:4000/swagger`
