# Expense Tracker API

A RESTful backend API for personal expense and budget category tracking, built with **ASP.NET Core (.NET 10)** following **Clean Architecture** and **CQRS** principles.

## Tech Stack

- **.NET 10 / ASP.NET Core Web API**
- **Entity Framework Core** & **SQL Server**
- **MediatR** (CQRS Command/Query separation & pipeline behaviors)
- **FluentValidation** (Automated request validation & centralized exception handling)
- **Result Pattern** (`Result<T>` mapped to consistent HTTP status codes via `BaseApiController`)

## Features

- **Category Management:** Full CRUD operations with duplicate-name validation, calculated total spending per category (`TotalAmount`), and deletion protection when expenses are still linked.
- **Expense Management:** Full CRUD operations with optional notes, automatic UTC date fallback, and server-side filtering by `categoryId` (`GET /api/expense?categoryId=...`).
- **Database Auto-Migration & Seeding:** Automatically applies pending EF Core migrations and seeds sample categories and expenses on startup.

## Project Structure

- `Domain` — Core entities (`Category`, `Expense`) and domain relationships.
- `Application` — CQRS Commands, Queries, DTOs, FluentValidation validators, and `Result<T>` pipeline behavior.
- `Persistence` — `AppDbContext`, EF Core migrations, and `DbInitializer` seed data.
- `API` — REST controllers (`CategoryController`, `ExpenseController`), global `ValidationExceptionHandler`, and CORS configuration.

## Getting Started

1. **Configure the database connection** in `API/appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=ExpenseTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
2. **Run the API** (migrations and seed data run automatically):

Bash
dotnet run --project API