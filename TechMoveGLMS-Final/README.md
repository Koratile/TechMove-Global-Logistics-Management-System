# TechMove GLMS — Final Assignment (PROG7311)
**Student:** Khumo Machoga | **Course:** Programming 3A | **Term 1 2026**

## Solution Structure

```
TechMoveGLMS-Final/
├── TechMoveGLMS.Shared/              # DTOs shared between API and Web
│   └── Models/                       # ContractDto, ClientDto, ServiceRequestDto, AuthDtos
│
├── TechMoveGLMS.API/                 # ASP.NET Core Web API (Backend)
│   ├── Controllers/                  # Thin REST controllers
│   ├── Repositories/                 # Business logic + DB access
│   ├── Interfaces/                   # IContractRepository, IClientRepository, etc.
│   ├── Models/                       # EF Core domain entities
│   ├── Data/                         # ApplicationDbContext (same as Part 2)
│   ├── Patterns/
│   │   ├── Decorator/                # ContractValidator chain (from Part 2)
│   │   ├── Factory/                  # ServiceRequestFactory (from Part 2)
│   │   └── Observer/                 # ContractSubject + Notifiers (from Part 2)
│   ├── Services/                     # CurrencyService (live USD/ZAR, from Part 2)
│   └── Dockerfile
│
├── TechMoveGLMS.Web/                 # ASP.NET Core MVC (Frontend - ZERO DB)
│   ├── Controllers/                  # Presentation layer — calls ApiService only
│   ├── Services/ApiService.cs        # HttpClient service layer (replaces DB access)
│   ├── Models/ViewModels.cs          # ContractCreateViewModel (FullName fix from Part 2)
│   ├── Views/                        # All Razor views (from Part 2)
│   └── Dockerfile
│
├── TechMoveGLMS.Tests.Integration/  # Integration test suite
│   ├── IntegrationTestFactory.cs     # WebApplicationFactory + in-memory DB
│   ├── TestAuthHelper.cs             # JWT auth helper
│   ├── ContractsApiIntegrationTests.cs
│   ├── ServiceRequestsApiIntegrationTests.cs
│   └── ClientsApiIntegrationTests.cs
│
├── docker-compose.yml                # 3-container orchestration
├── TechMoveGLMS.sln
├── TechnicalReflectionReport.md
└── README.md
```

## Running with Docker (Recommended)

```bash
# Clone your GitHub repository
git clone <your-repo-url>
cd TechMoveGLMS-Final

# Build and start all 3 containers
docker compose up --build

# Access points:
#   MVC Frontend (your app):  http://localhost:8000
#   Web API + Swagger UI:      http://localhost:5000
#   SQL Server:                localhost:1433
```

**Login:** username `admin` / password `TechMove2025!`

## Running Integration Tests (No Docker needed)

```bash
cd TechMoveGLMS.Tests.Integration
dotnet test --logger "console;verbosity=detailed"
```

Tests use an in-memory database — all 15+ tests should pass with no external dependencies.

## API Endpoints

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/login` | No | Get JWT token |
| GET | `/api/contracts` | JWT | List + filter contracts |
| GET | `/api/contracts/{id}` | JWT | Get by ID |
| POST | `/api/contracts` | JWT | Create (Decorator validates) |
| PATCH | `/api/contracts/{id}/status` | JWT | Update status (Observer fires) |
| DELETE | `/api/contracts/{id}` | JWT | Delete |
| GET | `/api/contracts/stats` | JWT | Dashboard counts |
| POST | `/api/servicerequests` | JWT | Create (Factory + Decorator + CurrencyService) |
| PATCH | `/api/servicerequests/{id}/status` | JWT | Update status |
| GET | `/api/clients` | JWT | List clients |
| POST | `/api/clients` | JWT | Create client |

## Design Patterns (from Part 2 — now in API layer)

| Pattern | Class | Location |
|---------|-------|----------|
| Decorator | `ValidatorChainBuilder` → `BasicContractValidator` → `StatusValidatorDecorator` → `DateValidatorDecorator` → `SLAValidatorDecorator` | `API/Patterns/Decorator/` |
| Observer | `ContractSubject` + `EmailNotifier`, `AuditLogger`, `BillingHandler` | `API/Patterns/Observer/` |
| Factory | `StandardRequestFactory`, `ExpressRequestFactory`, `ServiceRequestFactoryProvider` | `API/Patterns/Factory/` |
| Repository | `ContractRepository`, `ClientRepository`, `ServiceRequestRepository` | `API/Repositories/` |
