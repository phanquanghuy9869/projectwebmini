
Run migrations for the LMS.Api project.

If `dotnet-ef` is not installed (one-time):
```powershell
dotnet tool install --global dotnet-ef
```

From the LMS.Api folder:
```powershell
cd LMS.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

Or from the solution root (explicit project/startup):
```powershell
dotnet ef migrations add InitialCreate --project LMS.Api --startup-project LMS.Api
dotnet ef database update --project LMS.Api --startup-project LMS.Api
```

Let me know if you need a different migration name or a specific startup project.