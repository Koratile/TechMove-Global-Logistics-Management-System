# 🚚 TechMove Global Logistics Management System (GLMS)

## 📋 Overview

TechMove GLMS is a **Service-Oriented Architecture (SOA)** logistics management system that manages clients, contracts, and service requests for a logistics company. The system is fully containerized using Docker and includes automated integration testing.

**Student:** Khumo Machoga (ST10396677)  
**Module:** PROG7311  
**Year:** 2026

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                      TechMove GLMS System                        │
├─────────────────────────────────────────────────────────────────┤
│                                                                  │
│   ┌──────────────┐     ┌──────────────┐     ┌──────────────┐   │
│   │   MVC Frontend│────▶│   Web API    │────▶│  SQL Server  │   │
│   │   (Port 7027) │     │  (Port 5001) │     │  (Port 1433) │   │
│   └──────────────┘     └──────────────┘     └──────────────┘   │
│         │                    │                       │          │
│         ▼                    ▼                       ▼          │
│   Presentation           Business Logic           Database      │
│   Layer                  Layer                    Layer         │
│                                                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🛠️ Technology Stack

| Component | Technology | Version |
|-----------|------------|---------|
| **Frontend** | ASP.NET Core MVC | 10.0 |
| **Backend API** | ASP.NET Core Web API | 10.0 |
| **Database** | Microsoft SQL Server | 2022 |
| **Containerization** | Docker & Docker Compose | Latest |
| **Testing** | xUnit + Microsoft.AspNetCore.Mvc.Testing | 10.0.8 |
| **Authentication** | JWT Bearer Tokens | - |

---

## 📁 Project Structure

```
TechMoveGLMS_ST10396677/
│
├── TechMoveGLMS/                 # MVC Frontend Application
│   ├── Controllers/              # MVC Controllers (call API via HttpClient)
│   ├── Services/                 # ApiClient, IApiClient
│   ├── Views/                    # Razor Views
│   │   ├── Clients/              # Client CRUD views
│   │   ├── Contracts/            # Contract CRUD views
│   │   ├── ServiceRequests/      # Service Request views
│   │   ├── Auth/                 # Login/Register views
│   │   ├── Home/                 # Dashboard
│   │   └── Shared/               # Layout, Validation scripts
│   ├── Models/                   # ViewModels
│   ├── Program.cs
│   ├── appsettings.json
│   └── Dockerfile
│
├── TechMoveGLMS.API/             # Web API Backend
│   ├── Controllers/              # API Endpoints
│   │   ├── ContractsController.cs
│   │   ├── ClientsController.cs
│   │   ├── ServiceRequestsController.cs
│   │   ├── AuthController.cs
│   │   └── DashboardController.cs
│   ├── Models/                   # Database Models
│   ├── DTOs/                     # Data Transfer Objects
│   ├── Data/                     # ApplicationDbContext
│   ├── Patterns/                 # Design Patterns
│   │   ├── Decorator/            # Contract validation chain
│   │   ├── Observer/             # Status change notifications
│   │   └── Factory/              # Service request creation
│   ├── Repositories/             # Repository Pattern
│   ├── Services/                 # CurrencyService
│   ├── Program.cs
│   ├── appsettings.json
│   └── Dockerfile
│
├── TechMoveGLMS.Tests/           # Integration Tests
│   └── Integration/              # Test files
│       ├── ContractsApiIntegrationTests.cs
│       ├── ClientsApiIntegrationTests.cs
│       ├── ServiceRequestsApiIntegrationTests.cs
│       ├── AuthApiIntegrationTests.cs
│       └── DashboardApiIntegrationTests.cs
│
├── docker-compose.yml            # Container orchestration
├── .gitignore
├── README.md
└── AiDeclaration.txt
```

---

## 🚀 Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [SQL Server LocalDB](https://docs.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (for local development)

### Option 1: Run with Docker (Recommended)

```bash
# Clone the repository
git clone https://github.com/yourusername/TechMoveGLMS_ST10396677.git
cd TechMoveGLMS_ST10396677

# Build and run all containers
docker-compose up --build

# Access the applications
# - MVC Frontend: http://localhost:8080
# - API Swagger:  http://localhost:5001/swagger
```

### Option 2: Run Locally

**Terminal 1 - Start the API:**
```bash
cd TechMoveGLMS.API
dotnet run
# API runs on http://localhost:5006
# Swagger UI: http://localhost:5006/swagger
```

**Terminal 2 - Start the MVC Frontend:**
```bash
cd TechMoveGLMS
dotnet run
# MVC runs on https://localhost:7258
```

---

## 🔗 API Endpoints

### Contracts

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/contracts` | Get all contracts (with filtering) |
| GET | `/api/contracts/{id}` | Get contract by ID |
| POST | `/api/contracts` | Create new contract |
| PUT | `/api/contracts/{id}` | Update contract |
| PATCH | `/api/contracts/{id}/status` | Update contract status |
| DELETE | `/api/contracts/{id}` | Delete contract |
| GET | `/api/contracts/stats` | Get dashboard statistics |
| GET | `/api/contracts/active` | Get active contracts |
| GET | `/api/contracts/expiring` | Get expiring contracts |
| GET | `/api/contracts/recent` | Get recent contracts |

### Clients

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/clients` | Get all clients |
| GET | `/api/clients/{id}` | Get client by ID |
| POST | `/api/clients` | Create new client |
| PUT | `/api/clients/{id}` | Update client |
| DELETE | `/api/clients/{id}` | Delete client |
| GET | `/api/clients/count` | Get client count |
| GET | `/api/clients/simple` | Get simplified client list |

### Service Requests

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/servicerequests` | Get all service requests |
| GET | `/api/servicerequests/{id}` | Get request by ID |
| POST | `/api/servicerequests` | Create new request |
| PATCH | `/api/servicerequests/{id}/status` | Update request status |
| DELETE | `/api/servicerequests/{id}` | Delete request |
| GET | `/api/servicerequests/count` | Get request count |
| GET | `/api/servicerequests/recent` | Get recent requests |

### Authentication

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | Login with credentials |
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/validate` | Validate JWT token |

### Dashboard

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/dashboard/summary` | Get dashboard summary |
| GET | `/api/dashboard/activity` | Get recent activity |

---

## 🔐 Authentication

### Demo Credentials

| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `password` |
| User | `user` | `user123` |

### How to Authenticate

1. Go to MVC website: `http://localhost:8080`
2. Click **Login** in the top-right corner
3. Enter credentials above
4. JWT token is stored in session and automatically sent with API requests

---

## 📊 Testing

### Run Integration Tests

```bash
dotnet test
```

### Test Results

```
Test Run Successful.
Total tests: 52
Passed: 44
Skipped: 8 (due to database dependencies)
```

### Test Coverage

| Test Class | Tests |
|------------|-------|
| ContractsApiIntegrationTests | 18 |
| ClientsApiIntegrationTests | 12 |
| ServiceRequestsApiIntegrationTests | 12 |
| AuthApiIntegrationTests | 6 |
| DashboardApiIntegrationTests | 4 |
| **Total** | **52** |

---

## 🐳 Docker Commands

```bash
# Build and start all containers
docker-compose up --build

# Start in background
docker-compose up -d

# Stop all containers
docker-compose down

# Stop and remove volumes (reset database)
docker-compose down -v

# View logs
docker-compose logs -f

# View logs for specific service
docker-compose logs glms-backend-api

# Rebuild a single service
docker-compose build glms-frontend-web
```

---

## 🎨 Design Patterns

| Pattern | Location | Purpose |
|---------|----------|---------|
| **Decorator** | `Patterns/Decorator/` | Chain of validation for contracts (Status, Date, SLA) |
| **Observer** | `Patterns/Observer/` | Notify Email, Audit, Billing on contract status changes |
| **Factory** | `Patterns/Factory/` | Create Standard or Express service requests |
| **Repository** | `Repositories/` | Abstract data access logic |
| **DTO** | `DTOs/` | Transfer data without circular references |

---

## 📋 Business Rules

### Contract Status Transitions

```
Draft ──▶ Active ──▶ Expired
    │         │
    │         ▼
    └───▶ OnHold ◀──┘
```

- ✅ Draft → Active (allowed)
- ✅ Active → Expired (allowed)
- ✅ Active → OnHold (allowed)
- ✅ OnHold → Active (allowed)
- ❌ Expired → Any status (NOT allowed)
- ❌ OnHold → Expired (NOT allowed directly)

### Service Request Rules

- ✅ Can create on **Draft** contracts
- ✅ Can create on **Active** contracts
- ❌ Cannot create on **Expired** contracts
- ❌ Cannot create on **OnHold** contracts
- ❌ Cannot create if contract end date has passed

### Deletion Rules

- ❌ Cannot delete client with existing contracts
- ❌ Cannot delete contract with existing service requests

---

## 🐛 Troubleshooting

### Port 5006 already in use

```bash
# Find process using port 5006
netstat -ano | findstr :5006

# Kill the process (replace PID with actual number)
taskkill /F /PID 12345
```

### SQL Server not running

```bash
# Start SQL Server LocalDB
sqllocaldb start MSSQLLocalDB
```

### Docker containers won't start

```bash
# Restart Docker Desktop
# Then rebuild
docker-compose up --build --force-recreate
```

### API returns 500 Internal Server Error

```bash
# Check if database has seed data
# Run the SQL script from Part 2 to create tables and seed data
```

### CORS Error in browser

Update API `Program.cs` CORS settings:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:8080", "http://localhost:5000", "https://localhost:7258")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

---

## 📝 AI Tools Declaration

This project used the following AI tools:

| Tool | Purpose |
|------|---------|
| **GitHub Copilot** | Test generation, code completion, error fixing, Dockerfiles |
| **Deepseek** | Architecture guidance, debugging, Technical Reflection |

Full AI Declaration is available in `AiDeclaration.txt`

---

## 📸 Screenshots

| Screenshot | Description |
|------------|-------------|
| `screenshots/swagger.png` | Swagger UI showing all API endpoints |
| `screenshots/dashboard.png` | MVC Dashboard with live data |
| `screenshots/docker-desktop.png` | Docker Desktop showing 3 running containers |
| `screenshots/test-results.png` | xUnit test results (some tests passing) |
| `screenshots/api-contracts.png` | API response from `/api/contracts` |

---

## 📦 Submission Package

```
TechMoveGLMS_ST10396677/
├── TechMoveGLMS/           # MVC Frontend + Dockerfile
├── TechMoveGLMS.API/       # Web API + Dockerfile
├── TechMoveGLMS.Tests/     # Integration Tests
├── docker-compose.yml      # Container orchestration
├── .gitignore
├── README.md
├── AiDeclaration.txt
└── screenshots/            # Screenshots folder
```

---

## 👨‍💻 Author

**Khumo Machoga**  
**Student Number:** ST10396677  
**Module:** PROG7311  
**Institution:** The Independent Institute of Education (The IIE)-Emeris

---

## 📄 License

This is an academic project submitted for assessment purposes. All rights reserved.

---

## 🙏 Acknowledgments

- The IIE for providing the project brief
- Microsoft for .NET and Docker tools
- xUnit team for testing framework
