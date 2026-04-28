# Feedback System

A simple ASP.NET Core MVC application for collecting user feedback, rating submissions, and reviewing them through an admin dashboard.

## Features

- Submit user feedback with name, email, rating, and comments
- Admin dashboard with:
  - feedback list
  - filtering by rating
  - sorting by date or rating
  - summary metrics and rating breakdown
- Dedicated feedback summary page
- SQL Server / LocalDB database storage via Entity Framework Core

## Technologies

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server / LocalDB
- Bootstrap (built-in ASP.NET Core template styling)

## Project Structure

- `Controllers/` - MVC controllers
- `Models/` - domain models and view models
- `Views/` - Razor views
- `Data/` - Entity Framework Core `DbContext`
- `wwwroot/` - static assets and CSS
- `Program.cs` - app startup and service registration
- `appsettings.json` - connection string and app settings

## Setup

1. Open the project folder in Visual Studio Code or Visual Studio.
2. Ensure the .NET SDK is installed. This project targets `.NET 10.0`.
3. Restore packages and build:

```bash
dotnet restore
dotnet build
```

4. Run the application:

```bash
dotnet run
```

5. Open the application in your browser:

```text
http://localhost:5206
```

## Database

This project uses LocalDB by default with the connection string in `appsettings.json`:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FeedbackSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

The database is created automatically on first run using EF Core `EnsureCreated()`.

## Usage

- Visit `/Feedback/Create` to submit feedback
- Visit `/Feedback/Index` to access the admin dashboard
- Visit `/Feedback/Summary` to view aggregated feedback metrics

## Notes

- If you want to use a full SQL Server instance, update the connection string in `appsettings.json`.
- The admin dashboard is currently accessible without authentication.

## License

This project is provided as-is.
