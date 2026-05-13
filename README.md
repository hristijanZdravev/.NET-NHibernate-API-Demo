# Library NHibernate API

Example ASP.NET Core Web API project showing how to use NHibernate with PostgreSQL. The project is intended primarily for Visual Studio users and includes Docker support so the API and database can be started together.

## What this project demonstrates

- ASP.NET Core Web API on .NET 10.
- NHibernate session factory and per-request sessions registered through dependency injection.
- Fluent NHibernate mappings in `LibraryNHibernateAPI/Mappings/Fluent`.
- XML `.hbm.xml` mapping example in `LibraryNHibernateAPI/Mappings/xml/library-mappings.hbm.xml`.
- NHibernate schema generation with `SchemaExport`.
- PostgreSQL as the database backend.
- Docker Compose setup for PostgreSQL and the API container.
- Swagger UI for trying the API endpoints.

> Note: the XML mapping file is included as an example, but the current `NHibernateSessionFactory` enables Fluent mappings by default. To also use XML mappings, uncomment the `HbmMappings` block in `LibraryNHibernateAPI/Data/NHibernateSessionFactory.cs`.

## Requirements

- Visual Studio 2026 or another Visual Studio version with .NET 10 support.
- .NET 10 SDK.
- Docker Desktop.
- PostgreSQL client tools are optional, but useful if you want to inspect the database manually.

## Project structure

```text
LibraryNHibernateAPI/
  Controllers/        API controllers for authors, books, members, and loans
  Data/               NHibernate setup and generic repository
  Domain/             Entity models and DTOs
  Mappings/Fluent/    Fluent NHibernate mappings
  Mappings/xml/       XML NHibernate mapping example
  Dockerfile          API container build
  init.sql            PostgreSQL container initialization script
docker-compose.yml    PostgreSQL + API services
```

## Database

Docker Compose starts a PostgreSQL 16 container with these development credentials:

```text
Host: localhost
Port: 5432
Database: librarydb
Username: admin
Password: admin
```

When running inside Docker, the API connects to PostgreSQL through the Compose service name `postgres`.

## Running with Visual Studio

1. Open `LibraryNHibernateAPI.slnx` in Visual Studio.
2. Make sure Docker Desktop is running.
3. Choose the Docker Compose startup profile.
4. Start debugging.
5. Open Swagger UI at `http://localhost:8080/swagger`.

Visual Studio will use the Docker Compose files to start both services:

- `library_nhibernate_api`
- `library_postgres`

## Running from the command line

From the repository root:

```powershell
docker compose up --build
```

Then open:

```text
http://localhost:8080/swagger
```

To stop the containers:

```powershell
docker compose down
```

To also remove the PostgreSQL Docker volume and reset the database:

```powershell
docker compose down -v
```

## Running the API without Docker

Start PostgreSQL first. The default local connection string is in `LibraryNHibernateAPI/appsettings.json`:

```json
"LibraryDb": "Host=localhost;Port=5432;Database=librarydb;Username=admin;Password=admin"
```

Then run the API:

```powershell
dotnet run --project LibraryNHibernateAPI/LibraryNHibernateAPI.csproj
```

Swagger UI should be available at:

```text
http://localhost:8080/swagger
```

## NHibernate notes

The session factory is created in `LibraryNHibernateAPI/Data/NHibernateSessionFactory.cs`.

Current behavior:

- Connects to PostgreSQL using `NpgsqlDriver`.
- Adds Fluent mappings from the assembly.
- Runs `SchemaExport.Drop()` and `SchemaExport.Create()` when the session factory is built.

Because schema export drops and recreates tables, this project is best treated as a learning/demo project. Do not use this behavior unchanged for production data.

## API areas

The API includes controllers for:

- Authors
- Books
- Members
- Loans

Use Swagger UI to inspect and test the available endpoints.
