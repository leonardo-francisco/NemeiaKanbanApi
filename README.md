# Nemeia.Kanban — API

> Organize your work. Master your time.

Nemeia.Kanban API is a RESTful backend designed to support task management, activity organization, and progress tracking through a visual Kanban board.

Built with .NET 10, the application follows Clean Architecture and Domain-Driven Design principles, focusing on maintainability, separation of concerns, security, and extensibility.

## Features

- User registration and authentication.
- JWT Bearer Authentication.
- Secure password hashing.
- User profile management.
- Kanban board management.
- Column creation, editing, deletion, and reordering.
- Task creation, editing, and deletion.
- Task movement between columns.
- Task priorities and due dates.
- Board progress tracking.
- User resource isolation.
- Centralized exception handling.
- Request validation.
- Rate limiting.
- Interactive API documentation with Scalar.

## Technologies

- .NET 10
- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- MediatR
- AutoMapper
- FluentValidation
- JWT Bearer Authentication
- OpenAPI
- Scalar

## Architecture and Design Patterns

- Clean Architecture
- Domain-Driven Design (DDD)
- Command Query Responsibility Segregation (CQRS)
- Repository Pattern
- Unit of Work
- Result Pattern
- Aggregate Root
- Dependency Injection
- Pipeline Behaviors

## Project Structure

```text
Nemeia.Kanban/
└── src/
    ├── Nemeia.Kanban.Domain/
    │   ├── Shared/
    │   ├── Users/
    │   ├── Boards/
    │   ├── Columns/
    │   └── Cards/
    │
    ├── Nemeia.Kanban.Application/
    │   ├── Common/
    │   ├── Auth/
    │   ├── Users/
    │   ├── Boards/
    │   ├── Columns/
    │   ├── Cards/
    │   └── DependencyInjection.cs
    │
    ├── Nemeia.Kanban.Infrastructure/
    │   ├── Context/
    │   ├── Persistence/
    │   ├── Repositories/
    │   ├── Security/
    │   └── DependencyInjection.cs
    │
    └── Nemeia.Kanban.Api/
        ├── Contracts/
        ├── Controllers/
        ├── ExceptionHandlers/
        ├── Extensions/
        ├── Services/
        ├── Program.cs
        └── appsettings.json
```

## Application Layers

### Domain

Contains the core business entities, aggregate roots, business rules, enumerations, and repository interfaces. This layer is independent of external frameworks and infrastructure.

### Application

Contains application use cases, commands, queries, handlers, DTOs, validators, mappings, and service interfaces. Uses MediatR to implement the CQRS pattern.

### Infrastructure

Responsible for database persistence, Entity Framework Core configurations, repositories, migrations, JWT generation, and password hashing.

### API

Exposes RESTful endpoints and manages authentication, authorization, dependency injection, HTTP requests, exception handling, and API documentation.

## Database

The application uses SQL Server with Entity Framework Core and the Code First approach.

The main domain entities are:

- User
- Board
- KanbanColumn
- KanbanCard

Each board is managed as an aggregate root, ensuring consistency when creating, updating, moving, and removing tasks.

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Authenticate a user |

### Users

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/users/me` | Get authenticated user |
| PUT | `/api/users/me` | Update user profile |
| PUT | `/api/users/password` | Change password |

### Boards

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/boards` | Get user boards |
| GET | `/api/boards/{id}` | Get board by ID |
| POST | `/api/boards` | Create a board |
| PUT | `/api/boards/{id}` | Update a board |
| DELETE | `/api/boards/{id}` | Delete a board |

### Columns

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/columns/board/{boardId}` | Get board columns |
| GET | `/api/columns/{id}` | Get column by ID |
| POST | `/api/columns` | Create a column |
| PUT | `/api/columns/{id}` | Update a column |
| DELETE | `/api/columns/{id}` | Delete a column |
| PATCH | `/api/columns/reorder` | Reorder columns |

### Cards

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/cards/column/{columnId}` | Get column cards |
| GET | `/api/cards/{id}` | Get card by ID |
| POST | `/api/cards` | Create a card |
| PUT | `/api/cards/{id}` | Update a card |
| DELETE | `/api/cards/{id}` | Delete a card |
| PATCH | `/api/cards/{id}/move` | Move a card |

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Visual Studio or Visual Studio Code
- Entity Framework Core CLI

### Restore Dependencies

```bash
dotnet restore
```

### Database Configuration

Configure the SQL Server connection string in `appsettings.Development.json`.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=NemeiaKanban;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Adjust the connection string according to your SQL Server instance.

### JWT Configuration

Configure the JWT settings in `appsettings.json`.

```json
{
  "Jwt": {
    "Issuer": "Nemeia.Kanban.Api",
    "Audience": "Nemeia.Kanban.Client",
    "ExpirationInMinutes": 60
  }
}
```

Store the JWT secret using .NET User Secrets for local development.

```bash
dotnet user-secrets init --project src/Nemeia.Kanban.Api
```

```bash
dotnet user-secrets set "Jwt:SecretKey" "YOUR_SECURE_RANDOM_KEY" --project src/Nemeia.Kanban.Api
```

Replace the placeholder with a cryptographically secure random key of at least 32 bytes. Never commit secrets to source control.

### Database Migrations

Install the Entity Framework Core CLI if necessary.

```bash
dotnet tool install --global dotnet-ef --version "10.0.*"
```

Apply the database migrations.

```bash
dotnet ef database update --project src/Nemeia.Kanban.Infrastructure --startup-project src/Nemeia.Kanban.Api -- --environment Development
```

### Running the Application

```bash
dotnet run --project src/Nemeia.Kanban.Api --launch-profile https
```

Alternatively, run the API using Visual Studio with IIS Express.

## API Documentation

The application provides interactive REST API documentation through Scalar and OpenAPI.

### Scalar

```text
https://localhost:44306/scalar/v1
```

### OpenAPI

```text
https://localhost:44306/openapi/v1.json
```

The URLs above correspond to the IIS Express development profile. Adjust the port according to your launch settings.

## Frontend Integration

The API was developed to support the Nemeia.Kanban frontend, built with:

- Angular 19
- Standalone Components
- Angular Signals
- Angular CDK Drag and Drop
- Reactive Forms
- TypeScript
- SCSS

The communication between frontend and backend is performed through RESTful endpoints secured by JWT Bearer Authentication.

## Author

**Leonardo da Silva Francisco**

Software Developer | .NET & Angular

---

Developed with passion for software engineering, clean architecture, and modern application development.

**Nemeia.Kanban — Keep it simple. Keep it organized.**
