# 🌽 Bob’s Corn: Frontend and Backend project

Bob's Corn is a full-stack demo project built with clean architecture principles.
It simulates a fair corn-selling system where clients can buy **only one corn per minute**. 
The solution includes a rate-limited API, a React frontend, and a layered backend using MediatR, and EF Core, FluentApi and SQLite as Database with Code First. 


## 📦 Project Structure
#### BobCorn.Domain
- Entities
- Interfaces

#### BobCorn.Handles
- Commands
- Handlers
- Validations

#### BobCorn.Infrastructure
- Extensions
    - Extension where interfaces and services are registered as scoped dependencies, including the DbContext connection
- Mapping
    - Entity mapping configuration using Fluent API.
- Migrations
    - Project migrations.
- Repositories
    - **ClientRepository.cs**: Repository responsible for client registration and retrieval of client profiles, including purchase history.
    - **Repository.cs**: Base repository with common data access methods: Add, GetAll, GetById, Update.
    
#### BobCorn.Presentation

- React, TypeScript, TailwindCSS, Vite.

#### BobCorn.Shared
- Dto: shared dtos

#### BobCorn.Tests
- Project Tests

#### BobCorn.WebApi
- Controllers
    - **BuyCornController.cs**: This controller is rate-limited using the [EnableRateLimiting] attribute, allowing only one request per minute.
    - **ItemController.cs**: This controller return all the items.
    - **ClientController.cs**: This controller allow to SignUp and get the client profile.
- appSettings
- dbSqlLite


## 🧰 Technologies Used

- **Backend**: ASP.NET Core 8, MediatR, FluentValidation, SQLite, FluentApi and Code First.
- **Frontend**: React, TypeScript, TailwindCSS, Vite.
- **Architecture**: Clean Architecture, MediatR.
- **Database**: SQLite with EF Core Migrations.
- **Testing**: nUnit, FakeItEasy.

## 🚀 Getting Started

### 1. Clone the repository
```bash 
git clone https://gitlab.com/tom07/bobs_corn.git
cd bobs_corn
```

### 2. Make sure you are usig **Node 22** (LTS) and **Net Core 8** (LTS)
If you're using NVM, you can follow these commands or download node installer here [https://nodejs.org/es/download](https://nodejs.org/es/download)

```
    nvm install 22 
    nvm use 22
```
Make sure you have install Net Core SDK 8, if not, you can download it here. [https://dotnet.microsoft.com/en-us/download/dotnet/8.0](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
```
    dotnet --list-sdks
```

### 3. Run
Just open the `BobCorn.sln` file and hit play! The frontend will be available at [https://localhost:63108/]


### If the project doesn't start for some reason, please make sure that `BobCorn.WebApi` is set as the Startup Project.
![instructions](instructions.PNG)