# 🍽️ Restaurant Management System

A comprehensive restaurant management system built with .NET 8, supporting employee, customer, order, menu, and statistics management.

## 📋 Table of Contents

- [Overview](#-overview)
- [Features](#-features)
- [Architecture](#️-architecture)
- [Technologies Used](#️-technologies-used)
- [Installation](#️-installation)
- [Configuration](#-configuration)
- [Usage](#️-usage)
- [Project Structure](#-project-structure)
- [Database](#️-database)
- [Workflow](#-workflow)
- [Deployment](#-deployment)
- [Features Roadmap](#-features-roadmap)

## 🎯 Overview

Restaurant Management System is a console application designed to manage daily restaurant operations. The system supports both Entity Framework (SQL Server) and In-Memory repositories, providing flexibility in deployment and testing.

**Author:** anhnvv
**Platform:** .NET 8.0

## ✨ Features

### 👥 Employee Management
- Add, edit, delete employees
- Support for 2 employee types:
  - **Hourly Employee**: Hourly wage workers (salary = hours × hourly rate)
  - **Salaried Employee**: Fixed salary employees
- Complete validation (SSN, Email, Phone, etc.)
- Automatic salary calculation

### 🍽️ Menu Management
- Manage food categories
- Manage menu items
- Price and description management

### 👤 Customer Management
- Complete customer information
- Contact information management
- Track birth date and age

### 🛒 Order Management
- Create and manage orders
- Detailed items per order
- Order status (Pending, Confirmed, Preparing, Ready, Delivered, Cancelled)
- Automatic total calculation

### 🪑 Table Management
- Manage table numbers and capacity
- Table status (Available, Occupied, Reserved, OutOfOrder)
- Advance table reservations

### 💰 Bill Management
- Generate bills from orders
- Payment method management
- Tax and total calculation

### 📈 Reports and Statistics
- Revenue by day/month/year
- Order statistics
- Employee reports
- Best-selling menu analysis

## 🏗️ Architecture

The system is designed following **Clean Architecture** with clear layer separation:

```
├── 🎨 Presentation Layer
│   ├── Console (UI handlers)
│   └── Controllers
├── 💼 Business Layer
│   ├── Services
│   ├── Validators
│   └── Factories
├── 💾 Data Layer
│   ├── Entity Framework
│   ├── In-Memory Repositories
│   └── Contracts (Interfaces)
└── 📦 Models
```

### Design Patterns Used
- 🏭 **Factory Pattern**: Employee creation
- 📋 **Repository Pattern**: Data access abstraction
- 💉 **Dependency Injection**: Custom DI container and manual DI

## 🛠️ Technologies Used

- **Platform**: .NET 8.0
- **Language**: C#
- **Database**: 
  - SQL Server (Entity Framework Core 9.0.8)
  - In-Memory (Fallback option)
- **ORM**: Entity Framework Core
- **Architecture**: Clean Architecture
- **Patterns**: Repository, Factory, DI
- **Validation**: Custom validators
- **Configuration**: appsettings.json

### NuGet Packages
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.8" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.8" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.8" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.8" />
<PackageReference Include="Microsoft.Extensions.Configuration" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Configuration.Json" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Configuration.EnvironmentVariables" Version="8.0.0" />
```

## ⚙️ Installation

### System Requirements
- 🖥️ .NET 8.0 SDK or higher
- 🗄️ SQL Server (optional, can use In-Memory)
- 💻 Visual Studio 2022 or VS Code

### Installation Steps

1. **Clone repository**
```bash
git clone <repository-url>
cd RestaurantManagement
```

2. **Restore packages**
```bash
dotnet restore
```

3. **Configure database** (optional)
   - Edit connection string in `appsettings.json`
   - Or leave empty to use In-Memory database

4. **Run migrations** (if using SQL Server)
```bash
dotnet ef database update --project RestaurantManagement.ConsoleApp
```

5. **Build and run**
```bash
dotnet build
dotnet run --project RestaurantManagement.ConsoleApp
```

## 🔧 Configuration

### Database Configuration

Edit the `appsettings.json` file:

```json
{
  "ConnectionStrings": {
    "RestaurantDb": "Server=.\\SQLEXPRESS;Database=RestaurantDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**Note:** 
- ✅ If connection string is valid → Use SQL Server
- ❌ If connection fails → Automatically switch to In-Memory database

## 🖱️ Usage

### Starting the Application
```bash
dotnet run --project RestaurantManagement.ConsoleApp
```

### Main Menu
After startup, you will see the menu with options:

```
🍽️ Restaurant Management System
=================================
1. 👥 Employee Management
2. 👤 Customer Management  
3. 🍽️ Menu Management
4. 🛒 Order Management
5. 🪑 Table Management
6. 📅 Reservation Management
7. 💰 Bill Management
8. 📈 Statistics & Reports
9. ❌ Exit
```

### Usage Examples

#### Adding a New Employee
1. Select "Employee Management"
2. Select "Add Employee"
3. Choose employee type (Hourly/Salaried)
4. Enter detailed information
5. System will validate and save

#### Creating an Order
1. Select "Order Management"
2. Select "Create Order"
3. Choose customer and table
4. Add items to order
5. Confirm order

## 📁 Project Structure

```
RestaurantManagement.ConsoleApp/
├── 📄 Program.cs                    # Entry point
├── ⚙️ appsettings.json             # Configuration
├── 💼 Business/
│   ├── 🏭 Factories/
│   │   ├── EmployeeFactory.cs
│   │   └── IEmployeeFactory.cs
│   ├── 🔧 Services/
│   │   ├── EmployeeService.cs
│   │   ├── CustomerService.cs
│   │   ├── OrderService.cs
│   │   ├── MenuService.cs
│   │   ├── TableService.cs
│   │   ├── ReservationService.cs
│   │   ├── BillService.cs
│   │   ├── StatisticsService.cs
│   │   └── Contracts/
│   └── ✅ Validators/
│       ├── EmployeeValidator.cs
│       ├── IEmployeeValidator.cs
│       └── ValidationHelper.cs
├── 💾 Data/
│   ├── 🗄️ Ef/
│   │   ├── RestaurantDbContext.cs
│   │   └── DesignTimeDbContextFactory.cs
│   └── 📋 Repositories/
│       ├── Contracts/
│       ├── Ef/                     # Entity Framework repos
│       └── InMemory/               # In-memory repos
├── 🏗️ DependencyInjection/
│   ├── ServiceContainer.cs
│   └── ServiceRegistration.cs
├── 📦 Model/
│   ├── Employee.cs                 # Base employee class
│   ├── HourlyEmployee.cs          # Hourly employee
│   ├── SalariedEmployee.cs        # Salaried employee
│   └── Restaurant/
│       ├── Customer.cs
│       ├── Order.cs
│       ├── OrderItem.cs
│       ├── MenuItem.cs
│       ├── MenuCategory.cs
│       ├── Table.cs
│       ├── Reservation.cs
│       ├── Bill.cs
│       └── ...
├── 🎨 Presentation/
│   ├── 🖥️ Console/
│   │   ├── ConsoleInputHandler.cs
│   │   ├── ConsoleOutputHandler.cs
│   │   └── ConsoleDisplayHandler.cs
│   └── 🎮 Controllers/
│       ├── EmployeeController.cs
│       ├── CustomerController.cs
│       ├── OrderController.cs
│       ├── MenuController.cs
│       ├── TableController.cs
│       ├── ReservationController.cs
│       ├── BillController.cs
│       ├── StatisticsController.cs
│       └── RestaurantController.cs
└── 🗄️ Migrations/
```

## 🗄️ Database

### Main Schema

#### Employees (Table Per Type - TPT)
```sql
-- Base Employee table
Employees: Id, SSN, FirstName, LastName, BirthDate, Phone, Email

-- HourlyEmployees table  
HourlyEmployees: Id (FK), HourlyRate, HoursWorked

-- SalariedEmployees table
SalariedEmployees: Id (FK), MonthlySalary
```

#### Restaurant Tables
```sql
Customers: Id, Name, Email, Phone, Address, BirthDate
MenuCategories: Id, Name, Description
MenuItems: Id, Name, Description, Price, CategoryId (FK)
Tables: Id, Number, Capacity, Status
Orders: Id, CustomerId (FK), TableId (FK), OrderDate, Status, TotalAmount
OrderItems: Id, OrderId (FK), MenuItemId (FK), Quantity, UnitPrice
Reservations: Id, CustomerId (FK), TableId (FK), ReservationDate, PartySize, Status
Bills: Id, OrderId (FK), BillDate, SubTotal, Tax, TotalAmount, PaymentMethod
```

## 🔄 Workflow

### 1. Application Startup
```mermaid
graph TD
    A[Start] --> B[Set Culture en-US]
    B --> C[Try Connect SQL Server]
    C --> D{Connection OK?}
    D -->|Yes| E[Use EF Repositories]
    D -->|No| F[Use In-Memory Repositories]
    E --> G[Apply Migrations]
    F --> H[Seed Sample Data]
    G --> I[Build DI Container]
    H --> I
    I --> J[Start Main Controller]
```

### 2. Employee Management Flow
```mermaid
graph TD
    A[Employee Menu] --> B{Choose Action}
    B --> C[Add Employee]
    B --> D[View Employees]
    B --> E[Update Employee]
    B --> F[Delete Employee]
    C --> G[Choose Type: Hourly/Salaried]
    G --> H[Input Data]
    H --> I[Validate Data]
    I --> J{Valid?}
    J -->|Yes| K[Save Employee]
    J -->|No| L[Show Errors]
    L --> H
```

## 🚀 Deployment

### Development
```bash
dotnet run --project RestaurantManagement.ConsoleApp
```

## 🎉 Features Roadmap

### ✅ Completed
- [x] Employee Management (Hourly/Salaried)
- [x] Customer Management
- [x] Menu & Category Management
- [x] Order Management with status tracking
- [x] Table Management
- [x] Reservation System
- [x] Bill Generation
- [x] Basic Statistics
- [x] Entity Framework Integration
- [x] In-Memory Mock
- [x] Data Validation

### 🔄 In Development
- [ ] Advanced reporting with charts
- [ ] Export data to CSV/Excel/PDF
- [ ] Email notifications
- [ ] Custom DI Container

### 📋 Future Plans
- [ ] Web API version
- [ ] Real-time order tracking
- [ ] Inventory management
- [ ] Staff scheduling
- [ ] Customer loyalty program
- [ ] Payment gateway integration

---

*Created by anhnvv - Restaurant Management System v1.0*
