<!-- ARCHITECTURE NOTE: This system manages REMOTE Windows DHCP Servers via API/PowerShell -->

Bu proje, birden fazla uzak Windows DHCP sunucusunu PowerShell/WMI ile yönetmek için merkezi bir web uygulaması olarak tasarlanmıştır.

# ⚠️ CLAUDE'S PRIMARY DIRECTIVE
Before ANY code generation in this project:
1. Read project-rules.txt → CODE GENERATION PROTOCOL
2. Verify ALL checkpoints
3. If verification fails → Ask user for clarification
4. Only then → Generate code

**This is not optional. This is the foundation of code quality in this project.**

# Ideation Document — Claude + ASP.NET Core Setup

> We will work on a project called "**Ideation Document**".

## Before You Start
Read all files in `.instructions`:
- `README.md` (this file — Claude + ASP.NET Core setup & guidelines)
- `ideation.md` (problem, audience, JTBD, scope)
- `features.md` (modules, user flows, acceptance)
- `tech-plan.md` (architecture, data model, conventions)
- `tasks.md` (roadmap & issues; start at **Task 1.1**)

## Platform: Claude (AI pair programmer)
- Follow the **Clean/Layered Architecture**: `Presentation (Web API)`, `Application`, `Domain`, `Infrastructure`, `Common`.
- Keep **business rules in Domain**, orchestration in **Application**, data/external in **Infrastructure**, UI/API in **Presentation**.

## Architecture Context: Remote DHCP Management
**IMPORTANT**: This application is designed to manage **remote Windows DHCP Servers**, not local ones.

- **Multi-Server Support**: Manage multiple remote DHCP servers from a single web interface
- **Local Database Replica**: Database serves as a synchronized cache of remote server data
- **Remote Integration**: PowerShell/WMI/API for remote server communication
- **Centralized Control**: Unified view and management across all remote DHCP servers

The database schema mirrors the data structure returned from Windows DHCP PowerShell commands (Get-DhcpServerv4Scope, Get-DhcpServerv4Reservation, etc.).

## Tech Stack (Locked for MVP)
- **Backend**: .NET 8 / ASP.NET Core Web API
- **Auth**: ASP.NET Identity + **JWT** (stateless)
- **Data**: SQL Server, **EF Core** (code-first migrations)
- **UI**: (MVP) API-first; UI later (MVC/Blazor or separate frontend)

## Solution Layout (to scaffold in Task 1.1)
```
DHCPManagementSolution/
├─ Presentation.API/           # ASP.NET Core Web API (entry point)
├─ Application/                # Use cases, DTOs, service interfaces
├─ Domain/                     # Entities, value objects, business rules
├─ Infrastructure/             # EF Core, repositories, DHCP integration
├─ Common/                     # Helpers, exceptions, constants
```

## Dependency Rules (CRITICAL - Prevents Circular References)
```
Presentation.API → Application only
Application → Domain only
Infrastructure → Application (interfaces) + Domain
Domain → Common only (if needed)
Common → No dependencies
```

**Key Points:**
- Infrastructure implements interfaces defined in Application
- Application defines repository/service contracts
- Domain remains pure with no external dependencies
- **All EF Core and Identity packages go to Infrastructure**
- Use Dependency Injection in Presentation.API to wire everything up

## Claude Prompting Rules
- Always restate **entities & fields** to avoid name drift.
- Ask Claude to put **validation in Domain** using ValueObjects; **do not** validate in controllers.
- Request **ValueObject pattern** for IP addresses and MAC addresses with built-in validation.
- **Include required using statements** when generating ValueObjects (System.Text.RegularExpressions etc.)
- For Windows DHCP: start with a **MockDhcpService** in Infrastructure, replace later.

## Local Dev Prereqs
- .NET 8 SDK
- SQL Server (Express/localdb ok)
- `dotnet-ef` tool
- Visual Studio 2022 or VS Code

## Environment
Create `appsettings.Development.json` in `Presentation.API`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DhcpMgmt;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Jwt": {
    "Issuer": "DhcpMgmt",
    "Audience": "DhcpMgmt",
    "Key": "change-this-in-user-secrets",
    "ExpiresMinutes": 15
  }
}
```
> Store secrets via **User Secrets** or env vars; never commit real secrets.

## Build Steps (expected outcome of Task 1.1—1.3)
```bash
# Create solution and projects
dotnet new sln -n DHCPManagementSolution
dotnet new webapi -n Presentation.API
dotnet new classlib -n Application
dotnet new classlib -n Domain
dotnet new classlib -n Infrastructure
dotnet new classlib -n Common
```
# Add all to solution
dotnet sln add Presentation.API Application Domain Infrastructure Common

# Add project references (following dependency rules)
cd Presentation.API && dotnet add reference ../Application
cd ../Application && dotnet add reference ../Domain
cd ../Infrastructure && dotnet add reference ../Application && dotnet add reference ../Domain
cd ../Domain && dotnet add reference ../Common

# EF Core packages (ALL go to Infrastructure)
cd ../Infrastructure
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore

# JWT packages (go to Presentation.API)
cd ../Presentation.API
dotnet add package System.IdentityModel.Tokens.Jwt
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer

## Visual Studio 2022 Compatibility
- Solution will open cleanly in VS 2022
- All projects target .NET 8.0
- EF Core migrations can be run via Package Manager Console
- Use Tools → NuGet Package Manager → Package Manager Console for EF commands

## Start Here
- If everything is clear, **start Task 1.1** in `tasks.md` and follow `tech-plan.md` rules.
- Pay special attention to **dependency flow** and **ValueObject implementation**.
- **Include all required using statements** in ValueObjects.
- If requirements are unclear, **ask the user** before coding.