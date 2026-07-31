## 🏗 Architecture

This project follows **Robert C. Martin's Clean Architecture** (also known as Hexagonal / Onion Architecture). The dependency rule is strictly enforced: **source code dependencies only point inward**.

```
┌───────────────────────────────────────────────────────────────────┐
│                    Presentation (WebAPI)                          │
│   Controllers · Middleware · OpenAPI · JWT Auth                   │
│  ┌───────────────────────────────────────────────────────────┐    │
│  │               Infrastructure Layer                        │    │
│  │  EF Core · Identity · JWT Service · Repositories          │    │
│  │  ┌───────────────────────────────────────────────────┐    │    │
│  │  │              Application Layer                    │    │    │
│  │  │  CQRS · Interfaces · Mappings · UseCases          │    │    │
│  │  │  ┌───────────────────────────────────────────┐    │    │    │
│  │  │  │              Domain Layer                 │    │    │    │
│  │  │  │  Entities  · Enums                        │    │    │    │
│  │  │  │  (Zero external dependencies)             │    │    │    │
│  │  │  └───────────────────────────────────────────┘    │    │    │
│  │  └───────────────────────────────────────────────────┘    │    │
│  └───────────────────────────────────────────────────────────┘    │
└───────────────────────────────────────────────────────────────────┘
              ← Dependencies flow inward
```

### Layer Responsibilities

| Layer              | Dependencies                | Responsibility                                             |
| ------------------ | --------------------------- | ---------------------------------------------------------- |
| **Domain**         | None                        | Core business entities, enums.                             |
| **Application**    | Domain, EF Core             | CQRS, Mappings, Use cases, interfaces.                     |
| **Infrastructure** | Application                 | EF Core DbContext, Identity, JWT, service implementations. |
| **WebAPI**         | Application, Infrastructure | Controllers, middleware, OpenAPI, configuration.           |

### Entity framework commands

**Use the following commands for Entityframework**.

To switch to **persistent data with migrations**:

```bash
# 1. Install EF Core CLI tools
dotnet tool install --global dotnet-ef

# 2. Create an initial migration
dotnet ef migrations add Initial -p Infrastructure -s API

# 3. Update to the database
dotnet ef database update -p Infrastructure -s API
```

---
