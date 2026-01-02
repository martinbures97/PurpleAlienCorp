# PurpleAlienCorp

A modular, enterprise-grade RESTful API for Product Catalog Management built with ASP.NET Core 10.0 using Clean Architecture and CQRS patterns.

## About

PurpleAlienCorp is a product catalog service that provides versioned API endpoints (v1, v2) for managing and retrieving product information. The application follows Domain-Driven Design principles with a modular architecture.

### Key Features

- RESTful API with OpenAPI/Swagger documentation
- API versioning (v1, v2)
- CQRS pattern with MediatR
- Entity Framework Core with SQL Server
- Global exception handling with ProblemDetails
- Health check endpoints
- Docker containerization support
- Comprehensive unit and E2E tests

## Technology Stack

| Component | Technology |
|-----------|------------|
| Framework | ASP.NET Core 10.0 |
| Language | C# |
| Database | Microsoft SQL Server 2022 |
| ORM | Entity Framework Core 10.0.1 |
| CQRS | MediatR 14.0.0 |
| Mapping | AutoMapper 16.0.0 |
| API Docs | Swashbuckle/Swagger |
| Testing | xUnit, Moq, FluentAssertions |
| Containerization | Docker & Docker Compose |

## Prerequisites

Before running the application, ensure you have the following installed:

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) or later
- [Docker](https://www.docker.com/get-started) & Docker Compose (for containerized development)
- SQL Server 2022 (if running without Docker)

## Project Structure

```
PurpleAlienCorp/
├── src/
│   ├── PurpleAlienCorp.Api/           # Main API entry point
│   ├── PurpleAlienCorp.ApiClient/     # Auto-generated API client
│   ├── modules/
│   │   └── catalog/                   # Catalog bounded context
│   │       ├── Domain/                # Business entities & rules
│   │       ├── Application/           # CQRS commands & queries
│   │       ├── Contracts/             # DTOs
│   │       └── Infrastructure/        # EF Core, repositories
│   └── shared/                        # Cross-module shared code
├── tests/
│   ├── PurpleAlienCorp.Api.E2ETests/              # End-to-end tests
│   ├── PurpleAlienCorp.Catalog.Domain.UnitTests/  # Domain unit tests
│   └── PurpleAlienCorp.Catalog.Application.UnitTests/  # Application unit tests
├── docker/                            # Docker initialization scripts
├── docker-compose.yml
└── PurpleAlienCorp.sln
```

## How to Run the Application

### Option 1: Using Docker Compose (Recommended)

This is the easiest way to run the application with all dependencies:

```bash
# Start all services (SQL Server + API)
docker-compose up

# Or run in detached mode
docker-compose up -d

# To rebuild containers
docker-compose up --build
```

The services will be available at:
- **Development API**: http://localhost:5001
- **Development Swagger UI**: http://localhost:5001/swagger
- **Test API**: http://localhost:5002
- **Test Swagger UI**: http://localhost:5002/swagger
- **SQL Server**: localhost:1433

To stop the services:
```bash
docker-compose down
```

### Option 2: Running Locally (Without Docker)

1. **Start SQL Server** on localhost:1433 with the following credentials:
   - User: `sa`
   - Password: `YourStrong@Passw0rd`

2. **Restore dependencies and build**:
   ```bash
   dotnet restore
   dotnet build
   ```

3. **Apply database migrations**:
   ```bash
   dotnet ef database update \
     --project src/modules/catalog/PurpleAlienCorp.Catalog.Infrastructure/ \
     --startup-project src/PurpleAlienCorp.Api/
   ```

4. **Run the API**:
   ```bash
   dotnet run --project src/PurpleAlienCorp.Api/
   ```

The API will be available at:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger UI**: http://localhost:5000/swagger

## How to Run Unit Tests

### Run All Tests

```bash
dotnet test
```

### Run Tests with Verbose Output

```bash
dotnet test --verbosity detailed
```

### Run Tests with Code Coverage

```bash
dotnet test /p:CollectCoverage=true
```

### Run Specific Test Projects

```bash
# Domain unit tests
dotnet test tests/PurpleAlienCorp.Catalog.Domain.UnitTests/

# Application unit tests
dotnet test tests/PurpleAlienCorp.Catalog.Application.UnitTests/

# E2E tests (requires running API)
dotnet test tests/PurpleAlienCorp.Api.E2ETests/
```

### Running E2E Tests

E2E tests require the API to be running. The easiest way is to use Docker Compose:

```bash
# Start services
docker-compose up -d

# Wait for the API to be healthy, then run E2E tests
dotnet test tests/PurpleAlienCorp.Api.E2ETests/

# Clean up
docker-compose down
```

## API Endpoints

The API supports versioning via URL path. Available versions: v1, v2

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/v1/products` | GET | Get all products |
| `/api/v1/products/{id}` | GET | Get product by ID |
| `/api/v1/products/{id}` | PUT | Update product |
| `/api/v2/products` | GET | Get paginated products |
| `/health` | GET | Health check endpoint |

## Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | Development, Test |
| `ASPNETCORE_URLS` | API binding URLs | http://+:8080 (Docker) |

### Database Connection

Connection strings are configured in `appsettings.{Environment}.json`:
- Development: `purple-alien-corp-catalog-dev-db`
- Test: `purple-alien-corp-catalog-test-db`

## License

This project is proprietary software.
