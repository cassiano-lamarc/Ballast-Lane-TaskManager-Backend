# Backend PRD — Task Manager API

# Goal

Create a simple and clean REST API for authentication and task management.

Focus on:

- Clean architecture
- JWT authentication
- Swagger
- Global error handling
- Middleware
- TDD
- ADO.NET only
- Simple structure
- Fast delivery

---

# Tech Stack

- .NET 8
- ASP.NET Core Web API
- PostgreSQL
- ADO.NET ONLY
- JWT Authentication
- Swagger
- xUnit
- FluentAssertions

---

# IMPORTANT RULES

## Database Access

DO NOT use:

- Entity Framework
- Dapper
- NHibernate
- Any ORM
- Any Micro ORM

Use ONLY:

- NpgsqlConnection
- NpgsqlCommand
- NpgsqlDataReader

Pure ADO.NET.

---

# Architecture

Use simple clean separation.

-- The structure already exists:

```txt
src/
 ├── TaskManager.Api/
 ├── TaskManager.Application/
 ├── TaskManager.Domain/
 ├── TaskManager.Infrastructure/

tests/
```

---

# Features

## Authentication

### Register

```http
POST /api/auth/register
```

Request:

```json
{
  "name": "John",
  "email": "john@test.com",
  "password": "123456"
}
```

Rules:

- Email unique
- Password hash using BCrypt
- Return JWT token

---

### Login

```http
POST /api/auth/login
```

Request:

```json
{
  "email": "john@test.com",
  "password": "123456"
}
```

Rules:

- Validate credentials
- Return JWT token

---

# Middleware

Implement:

- Global exception handling middleware
- JWT authentication middleware
- Request logging middleware

---

# Swagger

Swagger must support JWT authentication.

Add:

- Bearer token support
- Authorize button

---

# Validation

Implement request validations.

Examples:

- Required fields
- Invalid email
- Password minimum length

---

# Error Handling

Create standardized API responses.

Success:

```json
{
  "success": true,
  "data": {}
}
```

Error:

```json
{
  "success": false,
  "message": "Error message"
}
```

---

# Database

## users

```sql
CREATE TABLE users (
    id UUID PRIMARY KEY,
    name VARCHAR(120) NOT NULL,
    email VARCHAR(120) NOT NULL UNIQUE,
    password_hash TEXT NOT NULL
);
```

---

## tasks

```sql
CREATE TABLE tasks (
    id UUID PRIMARY KEY,
    user_id UUID NOT NULL,
    title VARCHAR(120) NOT NULL,
    is_completed BOOLEAN NOT NULL DEFAULT FALSE
);
```

---

# TDD

Development must follow TDD.

Flow:

1. Create failing test
2. Implement minimal code
3. Make test pass
4. Refactor

---

# Required Tests

## Auth

- should_register_user
- should_login_user
- should_not_login_invalid_password

---

## Tasks

- should_create_task
- should_list_tasks
- should_update_task
- should_delete_task

---

# Deliverables

- REST API
- JWT authentication
- Swagger configured
- Global error handling
- Middleware structure
- ADO.NET repositories
- Unit tests
- Docker support