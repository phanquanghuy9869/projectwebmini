# Build Instruction: Mini LMS – ASP.NET Core Web API

## Overview

Build a mini Learning Management System (LMS) Web API using **ASP.NET Core** with **Entity Framework Core** and **LocalDB (SQL Server LocalDB)**. The app manages Students, Parents, Classes, Registrations, and Subscriptions.

---

## Tech Stack

- **Framework**: ASP.NET Core 8 Web API (minimal API or controller-based)
- **ORM**: Entity Framework Core 8
- **Database**: SQL Server LocalDB (`(localdb)\\mssqllocaldb`)
- **Migrations**: EF Core code-first migrations
- **Containerization**: Dockerfile + shell build/run scripts

---

## Project Structure

```
LmsApi/
├── Controllers/
│   ├── ParentsController.cs
│   ├── StudentsController.cs
│   ├── ClassesController.cs
│   ├── RegistrationsController.cs
│   └── SubscriptionsController.cs
├── Data/
│   └── AppDbContext.cs
├── Models/
│   ├── Parent.cs
│   ├── Student.cs
│   ├── Class.cs
│   ├── ClassRegistration.cs
│   └── Subscription.cs
├── DTOs/               # Request/Response DTOs
├── Services/           # Business logic (optional layer)
├── Migrations/
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
├── Dockerfile
└── build.sh
```

---

## Database Models

### `Parent`
```csharp
public class Parent
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public ICollection<Student> Students { get; set; }
}
```

### `Student`
```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public DateOnly Dob { get; set; }
    public string Gender { get; set; }
    public string CurrentGrade { get; set; }
    public int ParentId { get; set; }
    public Parent Parent { get; set; }
    public ICollection<ClassRegistration> Registrations { get; set; }
    public ICollection<Subscription> Subscriptions { get; set; }
}
```

### `Class`
```csharp
public class Class
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Subject { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public string TimeSlot { get; set; }  // e.g. "08:00-09:30"
    public string TeacherName { get; set; }
    public int MaxStudents { get; set; }
    public ICollection<ClassRegistration> Registrations { get; set; }
}
```

### `ClassRegistration`
```csharp
public class ClassRegistration
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public Class Class { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime? ScheduledDateTime { get; set; } // next class occurrence
}
```

### `Subscription`
```csharp
public class Subscription
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; }
    public string PackageName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalSessions { get; set; }
    public int UsedSessions { get; set; }
    public int RemainingSession => TotalSessions - UsedSessions;
}
```

---

## Connection String (`appsettings.Development.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LmsDb;Trusted_Connection=True;"
  }
}
```

---

## API Endpoints

### Parents

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/parents` | Create a parent |
| GET | `/api/parents/{id}` | Get parent detail |

### Students

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/students` | Create student (with `parentId`) |
| GET | `/api/students/{id}` | Get student detail including parent info |

### Classes

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/classes` | Create a new class |
| GET | `/api/classes?day={weekday}` | List classes by day of week |

### Class Registrations

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/classes/{classId}/register` | Register a student into a class |
| DELETE | `/api/registrations/{id}` | Cancel a registration (with conditional refund) |

#### Registration Business Rules

**On Register (`POST /api/classes/{classId}/register`):**
1. **Capacity check**: Reject if `registrations.Count >= class.MaxStudents`
2. **Schedule conflict**: Reject if the student already has another class on the same `DayOfWeek` with overlapping `TimeSlot`
3. **Subscription check**: Student must have an active subscription where `EndDate >= today` and `UsedSessions < TotalSessions`. Increment `UsedSessions` by 1 on success.

**On Cancel (`DELETE /api/registrations/{id}`):**
- If class is scheduled **more than 24 hours away**: decrement `UsedSessions` by 1 (refund session)
- If class is scheduled **within 24 hours**: delete registration only, no refund

### Subscriptions

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/subscriptions` | Create a subscription package |
| PATCH | `/api/subscriptions/{id}/use` | Mark 1 session as used (increment `UsedSessions`) |
| GET | `/api/subscriptions/{id}` | Get subscription status (total vs used vs remaining) |

---

## `TimeSlot` Overlap Logic

Parse `TimeSlot` strings (e.g., `"08:00-09:30"`) into `TimeSpan` ranges and check for overlap:

```csharp
bool Overlaps(string slot1, string slot2)
{
    var (s1, e1) = ParseSlot(slot1);
    var (s2, e2) = ParseSlot(slot2);
    return s1 < e2 && s2 < e1;
}
```

---

## Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["LmsApi.csproj", "."]
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LmsApi.dll"]
```

> **Note**: LocalDB is Windows-only and not available inside Docker. For containerized deployment, switch the connection string to SQL Server (`mcr.microsoft.com/mssql/server`) and use an environment variable override.

---

## Build & Run Scripts

### `build.sh`
```bash
#!/bin/bash
dotnet restore
dotnet build -c Release
dotnet ef database update
```

### `run.sh`
```bash
#!/bin/bash
dotnet run --project LmsApi.csproj --launch-profile Development
```

---

## EF Core Setup (`Program.cs`)

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
```

Run migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## Notes

- Return `400 Bad Request` with descriptive error messages for all business rule violations
- Use DTOs to avoid circular reference issues in JSON serialization
- Enable `System.Text.Json` with `ReferenceHandler.IgnoreCycles` or use `Newtonsoft.Json`
- Add `[ApiController]` and `[Route("api/[controller]")]` on all controllers
