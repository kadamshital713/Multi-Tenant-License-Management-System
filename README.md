# Multi-Tenant License Management System

This is a scaffold for the Multi-Tenant License Management System assignment.

Contents:
- `src/LicenseService` - License Service Web API (.NET 6) with SQL Server, JWT, and CQRS scaffold using MediatR
- `tests/LicenseService.Tests` - integration test sample

Quickstart
1. Open PowerShell and navigate to `D:\New folder\Multi-Tenant-License-Management-System`
2. Update `src/LicenseService/appsettings.json` with your SQL Server connection string
3. Run:
   dotnet restore
   dotnet build
   dotnet run --project src/LicenseService

Notes
- API expects `X-Tenant-ID` header to scope data per tenant.
- Development environment uses `TestAuthHandler` to bypass JWT for local tests.
- Add EF migrations with `dotnet ef migrations add InitialCreate -p src/LicenseService -s src/LicenseService` and `dotnet ef database update -p src/LicenseService -s src/LicenseService` (install EF tools if needed).
