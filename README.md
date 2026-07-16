# CleanArchitect Poll Voting Application

## Project Description
This project is a web application built with ASP.NET Core MVC following Clean Architecture principles. It allows users to create polls, add questions and options, vote, view statistics, and share poll links. The solution is organized into separate layers for Domain, Application, Infrastructure, and Presentation.

## Key Features
- User authentication and authorization
- Poll creation and management
- Multiple question types, including text-based responses
- Voting flow with duplicate-vote protection
- Poll statistics and real-time updates
- QR code generation and public share links
- FluentValidation and rate limiting

## Architecture Overview
The solution is split into the following layers:

- Presentation: CleanArchitect.MVC
  - Controllers, Views, ViewModels, Razor Pages
- Application: CleanArchitect.Application
  - DTOs, interfaces, business logic abstractions
- Domain: CleanArchitect.Domain
  - Core entities, enums, domain rules
- Infrastructure: CleanArchitect.Infrastructure
  - EF Core DbContext, repositories/services, external integrations
- Common: CleanArchitect.Common
  - Shared constants, helpers, and base utilities

```text
Client / Browser
      |
      v
ASP.NET Core MVC (CleanArchitect.MVC)
      |
      v
Application Layer
      |
      v
Domain Layer
      |
      v
Infrastructure Layer
      |
      v
SQL Server / Identity Database
```

## Prerequisites
- .NET SDK 10.0
- SQL Server (local instance or containerized setup)
- Git

## Local Setup
1. Clone the repository:
   ```bash
   git clone <your-repository-url>
   cd CleanArchitect
   ```
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Update the connection strings in the application configuration if needed.
4. Run the application:
   ```bash
   dotnet run --project CleanArchitect.MVC/CleanArchitect.MVC.csproj
   ```
5. Open your browser at:
   - http://localhost:5000
   - or https://localhost:5001

## Database Setup
The application uses Entity Framework Core. If migrations are not applied automatically, run:

```bash
dotnet ef database update --project CleanArchitect.Infrastructure --startup-project CleanArchitect.MVC
```

## Docker
A Dockerfile is included for containerized deployment. Build and run the container with:

```bash
docker build -t cleanarchitect-mvc -f CleanArchitect.MVC/Dockerfile .
docker run -p 8080:8080 cleanarchitect-mvc
```

## CI/CD
A GitHub Actions workflow is included to build the solution automatically on push and pull request events.

## Live Deployment
Live deployment link: [https://your-deployed-app-url.example.com](https://your-deployed-app-url.example.com)

## Project Structure
```text
CleanArchitect/
├── CleanArchitect.API/
├── CleanArchitect.Application/
├── CleanArchitect.Common/
├── CleanArchitect.Domain/
├── CleanArchitect.Infrastructure/
├── CleanArchitect.MVC/
└── README.md
```

## Notes
This repository is intended for educational and demonstration purposes and can be extended with additional features such as admin dashboards, export reports, and deployment automation.
