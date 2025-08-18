# Research Content Management System (RCMS)

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-green.svg)](https://docs.microsoft.com/en-us/aspnet/core/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)


## Overview

The **Research Content Management System (RCMS)** is an `ASP.NET Core Web API` designed for managing research papers, tags, comments, users, and associated metadata in an academic environment.

It leverages:
- **Entity Framework Core** (`SQL Server`) for database management
- **AutoMapper** for DTO mapping
- **JWT** for authentication/authorization
- **Swagger** for API exploration
- **xUnit** for automated testing


## Features

- **Research Module:** Create, read, update, and delete research records with metadata, authors, and file paths
- **Tag Module:** Manage research classification tags with full CRUD operations
- **ResearchTags Module:** Assign, remove, and bulk-update tags for specific research records
- **Comments Module:** Add and manage comments linked to research and users
- **User & Auth Module:** Secure authentication using JWT with role-based access
- **Swagger UI:** Built-in API documentation and interactive testing
- **Unit Testing:** xUnit tests with EF Core InMemory database


## Prerequisites

Before you begin, ensure you have the following installed:

- `.NET 8.0 SDK` or higher
- `SQL Server` (LocalDB or full instance)
- `EF Core CLI tools`
- An IDE with C# support (**Visual Studio**, **JetBrains Rider**, or **VS Code**)


## Installation

### 1. Clone the repository

```bash
git clone <repository-url>
cd rcms
```

### 2. Configure settings in `appsettings.json`

**Set the database connection string:**

```json
{
  "ConnectionStrings": {
    "RCMSDatabase": "Server=<server>;Database=RCMS;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**Configure JWT authentication settings:**

```json
{
  "Authentication": {
    "Issuer": "your-issuer",
    "Audience": "your-audience",
    "Key": "your-secret-key"
  }
}
```

### 3. Apply EF Core migrations

```bash
dotnet ef database update
```

### 4. Build and Run the Application

```bash
dotnet run --project RCMBackend
```

> **Success!** Your application should now be running at `https://localhost:<port>`


## Usage

### API Documentation & Testing

Navigate to the **Swagger UI** at:
```
https://localhost:<port>/swagger
```

### Authentication

1. **Login:** Send credentials to `/api/Auth/login` to receive a `JWT token`
2. **Authorization:** Add the token to the `Authorization` header for protected endpoints:
   ```
   Authorization: Bearer <your-jwt-token>
   ```

### Example Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/Tags` | Create a new tag |
| `POST` | `/api/ResearchTags` | Associate a research record with one or more tags |
| `GET` | `/api/Research` | Retrieve all research records with associated tags and comments |
| `PUT` | `/api/ResearchTags/{researchId}` | Update tags linked to a research record |
| `DELETE` | `/api/ResearchTags/{researchId}/{tagId}` | Remove a tag from a research record |

#### Sample Request Examples

**Create a new tag:**
```bash
curl -X POST "https://localhost:5001/api/Tags" \
     -H "Content-Type: application/json" \
     -H "Authorization: Bearer <token>" \
     -d '{"name": "Machine Learning", "description": "AI and ML research"}'
```

**Get all research:**
```bash
curl -X GET "https://localhost:5001/api/Research" \
     -H "Authorization: Bearer <token>"
```


## Project Structure

```
RCMS/
├── Controllers/           # API controllers
├── Models/               # Entity models
├── DTOs/                 # Data Transfer Objects
├── Services/             # Business logic services
├── Data/                 # Database context and configurations
├── Migrations/           # EF Core migrations
├── Tests/                # Unit tests
├── appsettings.json      # Configuration file
├── Program.cs            # Application entry point
└── README.md             # Project documentation
```


## Technologies Used

**Backend Framework** 
- **ASP.NET Core 8.0** - Web API framework

**Database**
- **Entity Framework Core** - ORM for SQL Server
- **SQL Server** - Database management system

**Authentication & Security**
- **JWT (JSON Web Tokens)** - Authentication and authorization

**Documentation & Testing**
- **Swagger/OpenAPI** - API documentation
- **xUnit** - Unit testing framework

**Additional Libraries**
- **AutoMapper** - Object-to-object mapping


## Testing

Run the unit tests using:

```bash
dotnet test
```

The project includes:
- Unit Tests with xUnit
- Integration Tests for API endpoints
- EF Core InMemory Database for testing


## Getting Started Checklist

- [ ] Clone the repository
- [ ] Configure `appsettings.json`
- [ ] Run `dotnet ef database update`
- [ ] Start the application with `dotnet run`
- [ ] Navigate to Swagger UI
- [ ] Test authentication endpoints
- [ ] Explore API documentation


## Support

Need help? We're here for you!

- **Email:** Contact the development team

---

**Happy Coding!**