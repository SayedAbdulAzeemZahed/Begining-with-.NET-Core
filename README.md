# Begining with .NET Core

A beginner-level ASP.NET Core MVC application implementing a basic Employee CRUD (Create, Read, Update, Delete) workflow with Entity Framework Core. This project was built as a learning exercise while getting started with .NET Core.

## Description

The app exposes a simple employee directory: list employees, add a new one, edit an existing record, and delete a record, all through Razor views backed by an EF Core `DbContext` and SQL Server.

## Tech Stack

- ASP.NET Core 2.2 (MVC)
- Entity Framework Core 2.2 (Code First, with migrations)
- SQL Server (via `Microsoft.EntityFrameworkCore.SqlServer`)
- Razor views, Bootstrap, jQuery (client-side assets under `wwwroot/lib`)
- C#

## Features

- List all employees
- Add a new employee
- Edit/update an existing employee
- Delete an employee
- Basic model validation (`FullName` required) via data annotations

## Architecture Overview

- `Crud with .NetCore/Controllers/EmployeeController.cs` — MVC controller exposing the CRUD actions
- `Crud with .NetCore/Controllers/HomeController.cs` — default home/privacy pages from the project template
- `Crud with .NetCore/Models/Employee.cs` — EF Core entity (`EmployeeID`, `FullName`, `EmpCode`, `Position`, `OfficeLocation`)
- `Crud with .NetCore/Models/EmployeeContext.cs` — EF Core `DbContext`
- `Crud with .NetCore/Migrations/` — EF Core migrations for the `Employee` table
- `Crud with .NetCore/Views/Employee/` — Index and AddOrEdit Razor views
- `Crud with .NetCore/Startup.cs` — app configuration, including `UseSqlServer(Configuration.GetConnectionString("Devconnection"))`

## Getting Started

### Prerequisites

- .NET Core 2.2 SDK
- SQL Server (local or remote instance)

### Setup

1. Clone the repository.
2. Open `Begining with .NET Core.sln` (or the `Crud with .NetCore` project) in Visual Studio / your IDE of choice.
3. Update the connection string in `Crud with .NetCore/appsettings.json` (see Configuration below) to point at your own SQL Server instance.
4. Apply EF Core migrations to create the database:
   ```
   dotnet ef database update
   ```
5. Run the project:
   ```
   dotnet run
   ```

## Configuration

`Crud with .NetCore/appsettings.json` contains a connection string under `connectionstrings:Devconnection`:

```json
"connectionstrings": {
  "Devconnection": "server=localhost;Database=EmployeeDB;Trusted_Connection=true;MultipleActiveResultSets=True"
}
```

This uses Windows integrated authentication (no password is stored). Replace `server=localhost` with your own SQL Server instance name/host before running, and point `Database` at whatever database name you want EF Core to create/use.

## Project Context

This repository is part of a personal portfolio showcasing early, hands-on learning projects with the .NET ecosystem. It is intentionally a small, beginner-scope CRUD example rather than a production-ready application.

## Author

Sayed Abdul Azeem Zahed — eng.sazeem@gmail.com
