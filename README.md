# Ilanga Modernisation Assessment

This repository contains the **Ilanga Information System Web API**, built on **.NET 8** and designed using **Clean Architecture** principles.  
The API is containerized using **Docker** and can be run locally using **PowerShell**.

---

## System Architecture – Technical Overview

The system follows **Clean Architecture** to enforce separation of concerns, improve testability, and ensure long-term maintainability.  
Core business logic is intentionally isolated from infrastructure and delivery mechanisms.

---

## 1. Architectural Style – Clean Architecture

The solution is structured into distinct layers with strict dependency rules.

### Layers

#### Domain
- Contains core business entities, value objects, and domain rules
- Has no external dependencies
- Represents the most stable and framework-agnostic layer

#### Application
- Implements use cases and business workflows
- Defines interfaces for persistence, identity, and external services
- Orchestrates domain logic without infrastructure knowledge

#### Infrastructure
- Provides concrete implementations of application interfaces
- Handles data persistence (EF Core), Identity, and external integrations
- Can be replaced without impacting domain or application logic

#### API (Presentation)
- Exposes functionality via RESTful HTTP endpoints
- Handles authentication, authorization, and request validation
- Delegates all business logic to the Application layer

---

## 2. Tenancy Model

The system implements a **logical multi-tenancy** approach.

### Implementation Details
- All tenants share a single application and database
- Tenant context is resolved from the authenticated user (via claims)
- Global query filters enforce tenant-level data isolation
- Tenant filters are applied only after authentication to avoid bootstrap and seeding conflicts

### Benefits
- Simplified infrastructure and deployment
- Cost-effective scaling
- Centralized schema management
- Consistent and enforced data isolation

---

## 3. Authentication & Authorization

Security is implemented using **ASP.NET Identity** with **Role-Based Access Control (RBAC)**.

### Authentication
- Identity manages user lifecycle and credentials
- Token-based authentication is used for API access
- All protected endpoints require authentication

### Authorization
- Roles define access boundaries (e.g. Admin, Manager, User)
- Authorization policies are enforced at the API layer
- Fine-grained access control is applied consistently across endpoints

---

## 4. Data Ingestion Strategy

Data ingestion is handled through **explicit POST endpoints** per aggregate or resource.

### Characteristics
- Each aggregate root has a dedicated endpoint
- Input validation occurs at the API boundary
- Business rules are enforced in application use cases
- Persistence is abstracted behind repositories

### Rationale
- Predictable and traceable request flows
- Clear ownership of data mutations
- Easier debugging and auditing
- Alignment with RESTful principles

---

## 5. Dependency Management

- Dependencies flow inward: `API → Application → Infrastructure → Domain`
- The Domain layer has no outward dependencies
- Infrastructure depends on Application, never the reverse
- Dependency Injection is used to resolve implementations at runtime

This ensures infrastructure changes do not affect core business logic.

---

## 6. Error Handling & Validation

- Request validation occurs at the API boundary
- Domain invariants are enforced within entities and value objects
- Application layer returns explicit result models
- Exceptions are reserved for exceptional or unexpected failures

---

## 7. Key Technical Decisions

| Decision | Technical Justification |
|--------|--------------------------|
| Clean Architecture | Enforces separation of concerns and testability |
| Logical multi-tenancy | Reduces operational complexity and cost |
| ASP.NET Identity + RBAC | Mature, secure, and extensible authentication model |
| Explicit ingestion endpoints | Predictable and auditable state changes |
| Repository abstraction | Decouples business logic from persistence |

---

## 8. Non-Goals

The following were intentionally avoided:
- Database-per-tenant architecture
- Implicit or background data mutation
- Business logic inside controllers

---

## 9. Summary

This architecture:
- Keeps business logic framework-agnostic
- Supports secure, multi-tenant operation
- Encourages predictable and testable behavior
- Remains flexible as system requirements evolve

The system is designed to scale in complexity without sacrificing maintainability.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- PowerShell 7+ (Windows, macOS, or Linux)
- Ensure ports **8080** (HTTP) and **8081** (HTTPS) are available

---

## Folder Structure

```text
├─ certs/                          # HTTPS certificates (dev.pfx)
├─ Scripts/                        # PowerShell scripts (run.ps1)
├─ Ilanga.InformationSystem.Api
├─ Ilanga.InformationSystem.Application
├─ Ilanga.InformationSystem.Infrastructure
├─ Ilanga.InformationSystem.Domain
└─ Dockerfile
```

## Running the API

Open PowerShell

Navigate to the Scripts folder:
```powershell
cd Scripts
```
Run the API:
```powershell 
.\run.ps1
```