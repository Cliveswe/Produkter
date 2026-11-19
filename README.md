# Webshop – Entity Framework Core

## Overview

This project is a C# console application built with .NET 10, Entity Framework Core, and PostgreSQL.

The application connects to an existing webshop database and demonstrates how to use an ORM to retrieve and modify data. It also demonstrates database transactions, SQL logging, and different strategies for loading related data.

## Technologies

- C#
- .NET 10
- Entity Framework Core
- Npgsql – PostgreSQL provider for EF Core
- PostgreSQL
- Dependency Injection
- DotNetEnv – environment variable configuration

## Features

### 1. Database mapping

The application maps the following database tables to C# entity classes:

- `Kund` – customers
- `Bestallning` – orders
- `Bestallningsrad` – order lines
- `Produkt` – products
- Additional entities for categories and reviews

Entity configurations define table names, column names, primary keys, foreign keys, data types, default values, and constraints.

### 2. Display customer orders

The application retrieves all orders belonging to a customer and displays:

- Order ID
- Order date
- Order status
- Total order amount

The total is calculated by multiplying the quantity of each product by its unit price and summing the order lines.

### 3. Create an order using a transaction

Creating an order involves three database operations:

1. Insert a new row into `bestallning`.
2. Insert one row into `bestallningsrad` for each product.
3. Decrease the stock quantity in `produkt`.

These operations are performed inside a database transaction. If an operation fails, the transaction is rolled back so that partial changes are not saved.

The application also checks that requested quantities are positive and that sufficient stock is available.

An additional test sets a product's stock quantity to zero and attempts to create an order. The operation is expected to fail, and the transaction rollback ensures that no partial order or stock changes are persisted.

### 4. SQL logging

Entity Framework Core `LogTo` logging displays SQL commands sent to PostgreSQL and transaction events, making it possible to inspect generated SQL and verify that transactions are committed or rolled back. The host logger filters these EF Core categories to avoid printing the same events a second time.

### 5. Lazy loading vs. eager loading

The application compares two approaches to retrieving orders and their order lines.

**Lazy loading (manual N+1 approach)**

- First retrieves the customer's orders.
- Then executes a separate query for each order to retrieve its order lines.
- Uses EF Core's `Entry()` and `Collection().LoadAsync()` methods to load the related data explicitly.
- The number of SQL queries increases with the number of orders.

**Eager loading**

- Uses EF Core's `Include()` method to retrieve orders and their order lines together.
- Uses a SQL `LEFT JOIN` in the generated query.
- Reduces the number of database round trips.

Both approaches are measured using:

- Number of SQL commands
- Execution time in milliseconds

The application uses a query counter interceptor to count executed database commands and a stopwatch to measure execution time.

After comparing the two strategies, eager loading is selected and tested again as the final loading strategy.

## Project structure

The project is organized into separate folders for data access, models, DTOs, services, and configuration.

```text
Produkter/
├── Data/
│   ├── AppDbContext.cs
│   ├── Configurations/
│   └── QueryCounterInterceptor.cs
├── Models/
│   ├── Kund.cs
│   ├── Bestallning.cs
│   ├── Bestallningsrad.cs
│   ├── Produkt.cs
│   └── ...
├── DTOs/
│   ├── BestallningSummaryDto.cs
│   └── NewBestallningDto.cs
├── Services/
│   ├── ProduktService.cs
│   ├── BestallningService.cs
│   └── TestService.cs
├── Extensions/
├── .env
├── .gitignore
└── Program.cs
```

## Configuration

The application reads database connection settings from a `.env` file.

An example file named `.env.example` is included in the project. It shows the required environment variables and the expected structure of the configuration file.

To configure the application:

1. Copy `.env.example` and rename the copy to `.env`.
2. Open `.env` and replace the example values with your PostgreSQL connection details.

The `.env.example` file contains the following structure:

```env
DB_HOST=localhost
DB_PORT=5432
DB_NAME=your_database_name
DB_USER=your_database_user
DB_PASSWORD=your_database_password
```

**Important:** Never commit the `.env` file or expose database credentials in source code. The `.env` file should be included in `.gitignore`. The `.env.example` file can be committed because it contains only placeholder values, not actual credentials.

## Database

The application expects an existing PostgreSQL webshop database with the required tables and relationships.

No database migrations are required because the database schema already exists.

Make sure the database is running and that the configured database user has the necessary permissions.

## How to run

1. Clone or download the repository.
2. Open the solution in Visual Studio.
3. Make sure the required NuGet packages are restored.
4. Create and configure the `.env` file.
5. Make sure the PostgreSQL database is running.
6. Run the project.

The application executes the tests through `TestService` and prints the results and generated SQL commands in the console.

## Example measurements

The following measurements were obtained during one test run with 8 orders for the same customer:

| Measurement | Lazy loading | Eager loading |
|---|---:|---:|
| SQL commands | 9 | 1 |
| Execution time | 119.04 ms | 55.18 ms |

In this test, eager loading used approximately 89% fewer SQL commands and had a lower execution time.

Execution times can vary depending on database load, caching, and other factors. The number of SQL commands provides a more consistent comparison of the two approaches.

## Conclusion

The project demonstrates how Entity Framework Core can be used to map an existing relational database, retrieve and modify data, and manage transactions.

The transaction tests demonstrate how database consistency is maintained when an order succeeds or fails.

The comparison between lazy and eager loading demonstrates how loading strategies affect the number of SQL commands and application performance. Based on the measurements, eager loading was selected for retrieving orders and their order lines.