# Project Task Management API

A backend API for managing projects and tasks.  
The system allows authenticated users to create projects and manage tasks inside each project.

## Technologies Used

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- Clean Architecture
- Swagger / OpenAPI

## Architecture

The solution follows Clean Architecture principles and is divided into four projects:

### ProjectTaskManagement.Domain

Contains the core business models:

- Project
- TaskItem
- TaskItemStatus
- TaskPriority
- BaseEntity

### ProjectTaskManagement.Application

Contains application contracts and shared application models:

- DTOs
- Service interfaces
- Generic API response wrapper
- Custom exceptions

### ProjectTaskManagement.Infrastructure

Contains implementation details:

- ApplicationDbContext
- ASP.NET Core Identity
- Entity Framework Core configuration
- AuthService
- ProjectService
- TaskService

### ProjectTaskManagement.API

Contains the presentation layer:

- Controllers
- JWT authentication configuration
- Swagger configuration
- Global exception handling middleware

## Features

- User registration
- User login
- JWT authentication
- Create, get, update, and delete projects
- Create, get, update, and delete tasks
- Get tasks by project
- Update task status
- Validation using Data Annotations
- Global exception handling
- Generic API response wrapper
- Swagger documentation

## Database

The project uses SQL Server with Entity Framework Core migrations.

Database name:

```text
ProjectTaskManagementDb
```

## Apply Migrations

```bash
dotnet ef database update -p ProjectTaskManagement.Infrastructure -s ProjectTaskManagement.API
```

## How to Run

1. Clone the repository.

```bash
git clone https://github.com/MoEbrahim001/ProjectTaskManagementAPI.git
```

2. Navigate to the project folder.

```bash
cd BackendTask
```

3. Update the connection string in:

```text
ProjectTaskManagement.API/appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ProjectTaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

4. Apply database migrations.

```bash
dotnet ef database update -p ProjectTaskManagement.Infrastructure -s ProjectTaskManagement.API
```

5. Run the API.

```bash
dotnet run --project ProjectTaskManagement.API
```

6. Open Swagger.

```text
https://localhost:7296/swagger
```

## Authentication Flow

1. Register a new user.
2. Login using email and password.
3. Copy the JWT token from the login response.
4. Click Authorize in Swagger.
5. Paste the token only, without the word Bearer.
6. Access protected endpoints.

## API Endpoints

### Auth

```http
POST /api/Auth/register
POST /api/Auth/login
```

### Projects

```http
POST /api/Projects
GET /api/Projects
GET /api/Projects/{id}
PUT /api/Projects/{id}
DELETE /api/Projects/{id}
```

### Tasks

```http
POST /api/projects/{projectId}/tasks
GET /api/projects/{projectId}/tasks
PUT /api/tasks/{id}
PATCH /api/tasks/{id}/status
DELETE /api/tasks/{id}
```

## Notes

- Each user can only access their own projects and tasks.
- Project and task endpoints are protected using JWT authentication.
- Database migration files are included.
- The solution focuses on clean structure, maintainability, and scalability.