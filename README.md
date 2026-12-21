# MyStor Web API

A REST API for an online store: users, categories, products and orders.
Built with .NET 10, with a small HTML/JavaScript frontend.

## Tech stack

| Area | Technology |
|---|---|
| Server | ASP.NET Core Web API (.NET 10) |
| Database | SQL Server |
| ORM | Entity Framework Core (Database First) |
| Object mapping | AutoMapper |
| API documentation | OpenAPI + Swagger UI |
| Logging | NLog |
| Testing | xUnit + Moq |

## Architecture

The solution is divided into layers, each in its own project:

| Project | Responsibility |
|---|---|
| `web-api` | Application layer: controllers, middleware and static files (`wwwroot`) |
| `Services` | Business logic |
| `Repositories` | Database access |
| `Entities` | Classes that represent the database tables |
| `DTO` | Objects the API receives from and returns to the client |
| `web-api.Tests` | Unit and integration tests |

Calls flow in one direction:

```
Controller -> Service -> Repository -> SQL Server
```

The layers communicate through interfaces using **dependency injection**, so each layer can be replaced or tested on its own.

## Database schema

```mermaid
erDiagram
    Users |o--o{ Orders : places
    Orders ||--|{ OrderItems : contains
    Products ||--o{ OrderItems : "appears in"
    Categories ||--o{ Products : groups

    Users {
        int Id PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Email
        nvarchar Password
    }
    Categories {
        int ID PK
        nvarchar CategoryName
    }
    Products {
        int ID PK
        nvarchar ProductName
        int CategoryId FK
        money Price
        nvarchar Description
        nvarchar ImageName
    }
    Orders {
        int Id PK
        money TotalSum
        datetime Date
        int User_Id FK
    }
    OrderItems {
        int Id PK
        int Order_Id FK
        int Product_Id FK
        int Quantity
    }
    RATING {
        int RATING_ID PK
        nvarchar HOST
        nchar METHOD
        nvarchar PATH
        nvarchar REFERER
        nvarchar USER_AGENT
        datetime Record_Date
    }
```

`RATING` holds the request log and is not linked to the store tables.

## Key design decisions

- **REST principles:** resource-based URLs, HTTP verbs that match the action, and meaningful status codes.
- **Async/await:** all database access is asynchronous. Threads are released while waiting for the database, so the server can handle more requests at the same time (scalability).
- **DTOs:** they prevent circular references between entities (an order has items, and each item points back to its order) and hide properties the client should not see, such as passwords. They are implemented as C# `record` types, and AutoMapper converts between them and the entities.
- **Database First:** the database was designed first, and the store entities were generated from it with EF Core Power Tools.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server running on `localhost`, with Windows authentication

### Run the project

1. Clone the repository:

   ```bash
   git clone https://github.com/gettop-git/web-API-StarterProject-Template.git
   cd web-API-StarterProject-Template
   ```

2. Create the database by running [`Database/MyStorDB.sql`](Database/MyStorDB.sql) in SQL Server Management Studio, or from the command line:

   ```bash
   sqlcmd -S localhost -E -C -i Database/MyStorDB.sql
   ```

   The script creates the tables and adds a few sample categories and products. It never changes existing data.

3. Start the API:

   ```bash
   dotnet run --project web-api -- --environment home
   ```

4. Open <http://localhost:5215/swagger> to explore and try every endpoint, or <http://localhost:5215/Home.html> for the frontend.

### Run from Visual Studio

Create the database as described above, open `web-api.slnx`, choose the **IIS Express** profile and press F5. This profile already uses the `home` environment and opens the frontend. The `http` and `https` profiles use `Development`, which has no database connection.

## API endpoints

| Method | URL | Description |
|---|---|---|
| GET | `/api/categories` | Get all categories |
| GET | `/api/products` | Get products, filtered by name, description, price range or category |
| GET | `/api/products/{id}` | Get a product by id |
| GET | `/api/orders/{id}` | Get an order by id |
| POST | `/api/orders` | Create an order |
| GET | `/api/users/{id}` | Get a user by id |
| POST | `/api/users` | Register a user |
| POST | `/api/users/login` | Log in |
| PUT | `/api/users/{id}` | Update a user |
| POST | `/api/passwords/password` | Check the strength of a password |

### Status codes

| Code | When |
|---|---|
| `200 OK` | Successful read, update or login |
| `201 Created` | A user or an order was created |
| `204 No Content` | The requested user or order does not exist, or the login details are wrong |
| `400 Bad Request` | Invalid input, a weak password, or an invalid order: no items, a quantity below 1, an unknown user or product, or a `totalSum` that does not match the product prices |
| `404 Not Found` | The requested product does not exist |
| `500 Internal Server Error` | Unexpected error; the details are written to the log |

Returning `204` instead of `404` or `401` for users, orders and login is a deliberate choice in this project.

### Example: creating an order

The user and the products must already exist, so register a user first. The server calculates the total from the prices in the database and rejects the order if `totalSum` is different, with the message `The order total does not match the product prices`.

```http
POST /api/orders
Content-Type: application/json

{
  "userId": 1,
  "date": "2026-12-21T10:00:00",
  "totalSum": 25.80,
  "orderItems": [
    { "productId": 1, "quantity": 2 }
  ]
}
```

The response is `201 Created`, with the new order:

```json
{
  "id": 1,
  "userId": 1,
  "date": "2026-12-21T10:00:00",
  "totalSum": 25.80,
  "orderItems": [
    { "productName": "Notebook", "quantity": 2 }
  ]
}
```

## Configuration

Settings are kept in `appsettings` files, one for each environment:

| File | Purpose |
|---|---|
| `appsettings.json` | Shared settings, such as the minimum password strength |
| `appsettings.home.json` | Connection string for a local SQL Server |
| `appsettings.school.json` | Connection string for the school server |

The `Development` environment has no connection string, so run the API with `home` or `school`.
Logging is configured separately, in `web-api/nlog.config`. The password for sending error emails is not stored in the project: it is read from the `LOGGER_MAIL_PASSWORD` environment variable. Without it, the API runs normally and errors are written only to the log file.

## Logging, monitoring and security

- **Logging:** NLog writes a daily JSON log file to `c:\tmp` and emails errors.
- **Error handling:** `ErrorHandlingMiddleware` catches every unhandled exception, writes it to the log and returns `500 Internal Server Error` without exposing internal details.
- **Request tracking:** `RatingMiddleware` records every API request in the `RATING` table.
- **HTTPS:** `UseHttpsRedirection` redirects HTTP requests to HTTPS when an HTTPS port is configured.
- **Password strength:** passwords are scored with zxcvbn on registration and update, and weak ones are rejected.

## Running the tests

```bash
# Unit tests, no database needed
dotnet test web-api.slnx --filter "FullyQualifiedName~web_api.Tests.Unit"

# Integration tests, need SQL Server running on localhost
dotnet test web-api.slnx --filter "FullyQualifiedName~web_api.Tests.Integration"
```

## Known limitations

- Passwords are stored as plain text and should be hashed before any real use.
- Paging is not implemented yet: `GET /api/products` accepts `position` and `skip` but ignores them and returns every matching product.

## Contributing

Feedback and suggestions are welcome, and so are pull requests!
