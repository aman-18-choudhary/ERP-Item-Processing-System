# 🏭 Item Processing System

A production-quality ERP-style web application built with **ASP.NET MVC** and **SQL Server** that demonstrates item hierarchy management, recursive processing with weight-based validation, and clean architectural patterns.

---

## 📋 Table of Contents

- [Project Overview](#project-overview)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Database Design](#database-design)
- [How to Run](#how-to-run)
- [Key Highlights](#key-highlights)
- [Screenshots](#screenshots)
- [Test Cases](#test-cases)

---

## Project Overview

In manufacturing and inventory systems, raw materials are split into smaller components — each inheriting a portion of the parent's weight. This project models that process:

1. **Create** items (raw materials) with a name and weight
2. **Process** an item by splitting it into child items
3. **Validate** that children's total weight never exceeds the parent's weight
4. **Visualize** the complete hierarchy as an interactive tree

The system supports unlimited levels of nesting — a child item can be processed into grandchildren, which can be processed further, creating deep hierarchical structures.

---

## Features

### Authentication
- Session-based login and registration
- Custom authorization filter protects all item operations
- Anti-forgery token validation on all forms (CSRF protection)

### Item CRUD
- Create, Read, Update, Delete operations with full validation
- Search and filter items by name
- Conditional UI — processed items cannot be edited
- Safe deletion — items with children cannot be deleted

### Process Item (Core Feature)
- Select a parent item and split it into multiple children
- **Weight validation**: total child weight must not exceed parent weight
- Dynamic form with Add/Remove child rows (JavaScript)
- Real-time remaining weight calculation with color-coded feedback
- Duplicate child name detection
- MVC list model binding with sequential index management

### Recursive Tree View
- Displays complete parent-child hierarchy
- Self-calling Razor partial view handles unlimited nesting depth
- Single database query loads entire tree (N+1 problem solved)
- Visual tree connectors via CSS pseudo-elements

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Framework** | ASP.NET MVC 5 (.NET Framework 4.7.2+) |
| **Language** | C# |
| **Database** | SQL Server (LocalDB) |
| **ORM** | Entity Framework 6 (Code First) |
| **Frontend** | Razor Views, Bootstrap 4, jQuery |
| **Icons** | Font Awesome 5 |
| **Font** | Inter (Google Fonts) |

---

## Architecture

```
Browser → Controller → Service Layer → DbContext → SQL Server
              ↑              ↑
          Thin layer     Business logic,
         (HTTP only)     validation, and
                         data access
```

### Folder Structure
```
ItemProcessingSystem/
├── Models/              Entity classes + DbContext
├── ViewModels/          UI-specific data shapes
├── Services/            Business logic (interfaces + implementations)
├── Filters/             Custom authorization attribute
├── Controllers/         Thin controllers (HTTP handling only)
├── Views/
│   ├── Shared/          Layout + recursive tree partial
│   ├── Account/         Login, Register
│   └── Item/            Index, Create, Edit, Delete, Details, Process, Tree
├── Content/             CSS stylesheets
└── App_Start/           Route configuration
```

### Design Decisions

| Decision | Rationale |
|----------|-----------|
| **Service Layer** | Separates business logic from controllers; enables unit testing |
| **ViewModels** | Prevents over-posting attacks; decouples DB schema from UI |
| **Self-referencing FK** | Adjacency list pattern enables unlimited hierarchy depth |
| **No cascade delete** | Prevents accidental recursive data loss |
| **Single query tree loading** | All items loaded in one query; EF wires navigation properties in memory |

---

## Database Design

### Users Table

| Column | Type | Constraint |
|--------|------|-----------|
| Id | int | PK, Identity |
| Email | nvarchar(256) | Unique, Not Null |
| Password | nvarchar(256) | Not Null |

### Items Table

| Column | Type | Constraint |
|--------|------|-----------|
| Id | int | PK, Identity |
| Name | nvarchar(200) | Not Null |
| Weight | decimal(10,2) | Not Null, > 0 |
| ParentId | int | FK → Items.Id, Nullable |
| IsProcessed | bit | Default: false |
| CreatedAt | datetime | Default: GETDATE() |

**Key relationship**: `ParentId` is a self-referencing foreign key. Root items have `ParentId = NULL`. Child items reference their parent's `Id`. This creates a tree structure within a single table.

```
Items Table:
┌────┬────────────┬────────┬──────────┐
│ Id │ Name       │ Weight │ ParentId │
├────┼────────────┼────────┼──────────┤
│  1 │ Steel Bar  │ 100.00 │ NULL     │  ← root
│  2 │ Bolt       │  30.00 │ 1        │  ← child of Steel Bar
│  3 │ Plate      │  40.00 │ 1        │  ← child of Steel Bar
│  4 │ Small Part │  20.00 │ 3        │  ← grandchild (child of Plate)
└────┴────────────┴────────┴──────────┘
```

---

## How to Run

### Prerequisites
- Visual Studio 2019/2022 (with ASP.NET and web development workload)
- .NET Framework 4.7.2 or higher
- SQL Server (LocalDB is included with Visual Studio)

### Steps

1. **Clone/Download** the project
   ```
   git clone <repository-url>
   ```

2. **Open** `ItemProcessingSystem.sln` in Visual Studio

3. **Restore NuGet Packages**
   ```
   Right-click Solution → Restore NuGet Packages
   ```

4. **Update Connection String** in `Web.config` (if needed)
   ```xml
   <connectionStrings>
     <add name="DefaultConnection"
          connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ItemProcessingDB;Integrated Security=True"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

5. **Run Migrations** (Package Manager Console)
   ```
   Enable-Migrations
   Add-Migration InitialCreate
   Update-Database
   ```

6. **Seed Test User** — add to `Migrations/Configuration.cs`:
   ```csharp
   protected override void Seed(AppDbContext context)
   {
       if (!context.Users.Any())
       {
           context.Users.Add(new User
           {
               Email = "admin@test.com",
               Password = "admin123"
           });
           context.SaveChanges();
       }
   }
   ```
   Then run `Update-Database` again.

7. **Run** the application (F5)

8. **Login** with `admin@test.com` / `admin123`

---

## Key Highlights

### What Makes This Project Stand Out

1. **Clean Architecture** — Service Layer isolates business logic from controllers. Controllers are thin and focused on HTTP concerns only.

2. **Real-World Business Logic** — Weight validation mirrors actual manufacturing constraints. Items can't generate more material than they contain.

3. **Recursive Data & Display** — Self-referencing table stores the tree. Recursive Razor partial view renders it. Demonstrates understanding of both database design and UI patterns.

4. **Defense in Depth** — Validation at three layers: client-side (JavaScript), annotation-based (ViewModel), and business-rule (Service). Each layer catches what others miss.

5. **N+1 Problem Solved** — Tree view loads all items in a single query. EF wires navigation properties in memory. Mentioned with explanation during interview.

6. **Production-Grade Error Handling** — Meaningful error messages, TempData notifications, safe delete prevention, and re-population of display properties after POST failures.

7. **Dynamic Forms** — JavaScript handles add/remove child rows with proper MVC index management for list model binding.

8. **Security Basics** — Anti-forgery tokens, custom auth filter, session management, input validation.

---

## Screenshots

> Add screenshots of each page after running the project.

| Page | Description |
|------|------------|
| Login Page | Clean login form with validation |
| Item List | Table with search, status badges, action buttons |
| Create Item | Form with weight input and tips panel |
| Process Item | Dynamic child rows with real-time weight calculation |
| Item Details | Parent info + children table with weight summary |
| Tree View | Hierarchical tree with visual connectors and badges |

---

## Test Cases

See [TestCases.md](TestCases.md) for the complete test case documentation covering:
- 10 Authentication test cases
- 14 CRUD operation test cases
- 17 Process Item test cases (including edge cases)
- 5 Tree View test cases

**Total: 46 structured test cases**

---

## Future Enhancements

- [ ] Password hashing with BCrypt
- [ ] Dependency Injection using Unity/Ninject
- [ ] Optimistic concurrency with RowVersion
- [ ] Pagination on item list
- [ ] AJAX-based processing (no page reload)
- [ ] Export tree to PDF/Excel
- [ ] Role-based authorization (Admin/Operator)
- [ ] Logging with NLog/log4net

---

## Author

Built as a demonstration of ASP.NET MVC architecture, database design, and real-world problem-solving skills.

---

*Built with ASP.NET MVC 5 • Entity Framework 6 • SQL Server*
