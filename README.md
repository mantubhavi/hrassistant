┌───────────────────────────────────────────────────────────────────┐
│ Presentation (WebAPI) │
│ Controllers · Middleware · OpenAPI · JWT Auth │
│ ┌───────────────────────────────────────────────────────────┐ │
│ │ Infrastructure Layer │ │
│ │ EF Core · Identity · JWT Service · Repositories │ │
│ │ ┌───────────────────────────────────────────────────┐ │ │
│ │ │ Application Layer │ │ │
│ │ │ CQRS · DTOs · Usecases · Interfaces │ │ │
│ │ │ ┌───────────────────────────────────────────┐ │ │ │
│ │ │ │ Domain Layer │ │ │ │
│ │ │ │ Entities · Enums │ │ │ │
│ │ │ │ (Zero external dependencies) │ │ │ │
│ │ │ └───────────────────────────────────────────┘ │ │ │
│ │ └───────────────────────────────────────────────────┘ │ │
│ └───────────────────────────────────────────────────────────┘ │
└───────────────────────────────────────────────────────────────────┘
← Dependencies flow inward

### Layer Responsibilities

| Layer              | Dependencies                | Responsibility                                             |
| ------------------ | --------------------------- | ---------------------------------------------------------- |
| **Domain**         | None                        | Core business entities, enums.                             |
| **Application**    | Domain, EF Core             | CQRS, DTOs, interfaces.                                    |
| **Infrastructure** | Application                 | EF Core DbContext, Identity, JWT, service implementations. |
| **WebAPI**         | Application, Infrastructure | Controllers, middleware, Swagger, configuration.           |

### Entity framework commands

In **development mode**, the database is automatically created on startup with all tables (including Identity tables like `AspNetUsers`, `AspNetRoles`).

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
