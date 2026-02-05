# Gaya Project – Software Development Exercise

## Overview
This project implements an extensible calculation platform built with
ASP.NET Core MVC + Web API.

The platform allows executing different types of operations
(arithmetic, string operations, etc.) on two input fields (A, B),
without requiring additional development for new operations.

> The system supports both:
> - End-user UI (MVC)
> - External systems integration (REST API)

---

## Technologies
- .NET 8
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- OpenID Connect Authentication
- Swagger / OpenAPI

---

## Database Contexts
- **Authentication DB**: `ApplicationDbContext`
  - Connection String: `DefaultConnection`
- **Business DB**: `GayaDbContext`
  - Connection String: `DataConnection`

---

## Features
### Mandatory (Chapter A)
✔ Dynamic operations  
✔ MVC User Interface  
✔ REST API  
✔ Extensible architecture  

### Bonus (Chapter B)
✔ Operations history  
✔ Last 3 operations of same type  
✔ Monthly execution counter  

---

## Example Operations
- Add: `{A} + {B}`
- Subtract: `{A} - {B}`
- Multiply: `{A} * {B}`
- Divide: `{A} / {B}`
- Concatenate: `{A} + {B}` (for strings)
- Uppercase: `UPPER({A})`
- Lowercase: `LOWER({A})`
- Reverse: `REVERSE({A})`
- Concat: `CONCAT({A},{B})`
- String Length Sum: `LEN({A}) + LEN({B})`

## Compute functionality explanation
"7 + 3" results in "10"
"Hello " + "World" results in "Hello World"

## Swagger / OpenAPI Integration

Added builder.Services.AddEndpointsApiExplorer() and builder.Services.AddSwaggerGen(...) to register Swagger/OpenAPI services.
Added app.UseSwagger() and app.UseSwaggerUI(...) inside the development branch so the Swagger UI is available when running locally.
Added using Microsoft.OpenApi.Models; for the OpenApiInfo type.
---

## Author
Rotem Meron