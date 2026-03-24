# 🚀 How to Run This Project — Complete Setup Guide

A beginner-friendly, step-by-step guide to run the Item Processing System on your local machine.

---

## Prerequisites Checklist

Before starting, make sure you have these installed:

| Software | Download Link | How to Check |
|----------|:------------:|:------------:|
| **Visual Studio 2019 or 2022** | [visualstudio.microsoft.com](https://visualstudio.microsoft.com/) | Open Visual Studio |
| **ASP.NET and web development** workload | Installed via Visual Studio Installer | VS Installer → Modify |
| **SQL Server** (LocalDB or full) | Included with Visual Studio | `sqllocaldb info` in CMD |
| **SQL Server Management Studio (SSMS)** | [Download SSMS](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms) | Open SSMS |

> **Tip**: If you installed Visual Studio with the "ASP.NET and web development" workload, LocalDB is already installed. You don't need a separate SQL Server download.

---

## Step 1: Create the Project in Visual Studio

Since the code files are ready, you need to create the Visual Studio solution:

### 1.1 — Create a New MVC Project

1. Open **Visual Studio**
2. Click **Create a new project**
3. Search for **ASP.NET Web Application (.NET Framework)**
   > ⚠️ Make sure it says ".NET Framework", NOT ".NET Core" or ".NET 5+"
4. Click **Next**
5. Configure:
   - Project name: `ItemProcessingSystem`
   - Location: Choose your preferred folder
   - Framework: **.NET Framework 4.7.2** (or 4.8)
6. Click **Create**
7. In the template dialog, select **MVC**
8. Click **Create**

### 1.2 — Copy the Code Files

Visual Studio has now created a default project. Replace and add files:

1. **Delete** any auto-generated files you'll replace (like default `HomeController.cs`, `Home/Index.cshtml`)
2. **Copy** the code files into the matching folders:

```
Copy these INTO your Visual Studio project folders:

Models/
  ├── User.cs              → copy to Models/
  ├── Item.cs              → copy to Models/
  └── AppDbContext.cs       → copy to Models/

ViewModels/
  ├── LoginViewModel.cs     → create ViewModels folder, copy into it
  ├── ItemViewModel.cs
  └── ProcessItemViewModel.cs

Services/
  ├── IAuthService.cs       → create Services folder, copy into it
  ├── AuthService.cs
  ├── IItemService.cs
  └── ItemService.cs

Filters/
  └── AuthorizeUserAttribute.cs → create Filters folder, copy into it

Controllers/
  ├── AccountController.cs  → copy to Controllers/ (replace default if exists)
  └── ItemController.cs     → copy to Controllers/

Views/Shared/
  ├── _Layout.cshtml        → replace existing _Layout.cshtml
  └── _TreeNode.cshtml      → copy to Views/Shared/

Views/Account/
  ├── Login.cshtml           → create Account folder, copy into it
  └── Register.cshtml

Views/Item/
  ├── Index.cshtml           → create Item folder, copy into it
  ├── Create.cshtml
  ├── Edit.cshtml
  ├── Details.cshtml
  ├── Delete.cshtml
  ├── Process.cshtml
  └── Tree.cshtml

Views/
  └── _ViewStart.cshtml      → replace existing one

Content/
  └── Site.css                → replace existing Site.css

App_Start/
  └── RouteConfig.cs          → replace existing RouteConfig.cs
```

### 1.3 — Include Files in the Project

After copying, some files might not appear in Solution Explorer:

1. Click **Show All Files** button at top of Solution Explorer (toggle icon)
2. Right-click any unloaded file/folder → **Include In Project**
3. Repeat for all new folders (ViewModels, Services, Filters)

---

## Step 2: Install Entity Framework

### 2.1 — Open Package Manager Console

1. Go to **Tools** → **NuGet Package Manager** → **Package Manager Console**
2. A console appears at the bottom of Visual Studio

### 2.2 — Install EF

Type and press Enter:
```
Install-Package EntityFramework -Version 6.4.4
```

Wait for it to finish. You should see "Successfully installed."

### 2.3 — Verify Installation

In Solution Explorer, expand **References**. You should see:
- `EntityFramework`
- `EntityFramework.SqlServer`

---

## Step 3: Set Up the Database

### Option A: Using the SQL Script (Recommended)

1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your server:
   - Server name: `(localdb)\MSSQLLocalDB` (for LocalDB)
   - Or your SQL Server instance name
   - Authentication: **Windows Authentication**
3. Click **New Query**
4. Open the file `DatabaseSetup.sql` from the project folder
5. Click **Execute** (or press F5)
6. You should see:
   ```
   Database ItemProcessingDB created successfully.
   Table Users created.
   Table Items created.
   Test user created: admin@test.com / admin123
   Sample data seeded successfully.
   ```

### Option B: Using EF Migrations

1. In Package Manager Console, run:
   ```
   Enable-Migrations
   Add-Migration InitialCreate
   Update-Database
   ```
2. Then manually seed test data (see seed instructions in README.md)

### Verify Database

In SSMS:
1. In **Object Explorer**, expand **Databases**
2. You should see `ItemProcessingDB`
3. Expand → **Tables** → you should see `dbo.Users` and `dbo.Items`
4. Right-click `dbo.Users` → **Select Top 1000 Rows** → you should see the admin user
5. Right-click `dbo.Items` → **Select Top 1000 Rows** → you should see the sample items

---

## Step 4: Configure Connection String

### 4.1 — Open Web.config

In Visual Studio, open `Web.config` (in project root).

### 4.2 — Find or Add the connectionStrings Section

Look for `<connectionStrings>`. Add or update it:

**For LocalDB** (most common for development):
```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ItemProcessingDB;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

**For SQL Server Express**:
```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=ItemProcessingDB;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

**For SQL Server with credentials**:
```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=ItemProcessingDB;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

> ⚠️ The `name="DefaultConnection"` must match what's in `AppDbContext.cs` — `base("DefaultConnection")`.

### 4.3 — Find Your Server Name

Not sure what your server name is? In SSMS, look at the top of Object Explorer — it shows the server name you connected to. Use that exact value in `Data Source`.

---

## Step 5: Build the Project

### 5.1 — Restore NuGet Packages

1. Right-click the **Solution** in Solution Explorer
2. Click **Restore NuGet Packages**
3. Wait for packages to download

### 5.2 — Build

1. Go to **Build** → **Build Solution** (or press `Ctrl + Shift + B`)
2. Check the **Output** window at the bottom
3. You should see: `Build succeeded`

### Common Build Errors & Fixes

| Error | Fix |
|-------|-----|
| `The type or namespace 'Entity' could not be found` | Install EntityFramework NuGet package (Step 2) |
| `The name 'Url' does not exist` | Add `@using System.Web.Mvc` at top of View, or check web.config in Views folder |
| `Missing assembly reference` | Right-click References → Add Reference → search for the missing assembly |
| `Namespace does not match` | Ensure the namespace in your files matches your project name: `ItemProcessingSystem` |
| `Multiple types found for Controller` | Delete the default HomeController if it conflicts |

> **Important namespace check**: If Visual Studio created the project with a different namespace (e.g., `ItemProcessingSystem1`), you'll need to update all `namespace` declarations in the code files to match. Do **Find and Replace** across the solution: `Ctrl + Shift + H`.

---

## Step 6: Run the Project

### 6.1 — Start the Application

1. Press **F5** (or click the green **IIS Express** play button)
2. Visual Studio will compile and open your browser
3. The URL will be something like: `https://localhost:44300/`

### 6.2 — First Page: Login

The default route is set to `Account/Login`, so you should see the login page.

Login with:
- **Email**: `admin@test.com`
- **Password**: `admin123`

### 6.3 — If the Port is Busy

If you get a port error:
1. Right-click the project → **Properties**
2. Go to **Web** tab
3. Under **Servers**, change the port number
4. Click **Save**

---

## Step 7: Troubleshooting

### "Cannot connect to database"

```
Error: A network-related or instance-specific error occurred
```

**Fixes:**
1. Open CMD and run: `sqllocaldb info MSSQLLocalDB`
   - If it says "State: Stopped", run: `sqllocaldb start MSSQLLocalDB`
2. Verify the database exists in SSMS
3. Check `Data Source` in Web.config matches your SSMS connection
4. Make sure `Initial Catalog=ItemProcessingDB` is correct

### "Invalid object name 'dbo.Items'"

The tables don't exist. Run the `DatabaseSetup.sql` script in SSMS.

### "Login failed for user"

If using SQL Authentication (not Windows):
- Verify username and password in the connection string
- Ensure the SQL user has access to `ItemProcessingDB`

### "The model backing the context has changed"

EF detected a mismatch between your model and database schema.

**Fix Option 1** (if using migrations):
```
Add-Migration SyncSchema
Update-Database
```

**Fix Option 2** (if using SQL script):
Add this line temporarily to `AppDbContext` constructor:
```csharp
Database.SetInitializer<AppDbContext>(null);
```
This tells EF: "Trust me, the database is correct. Don't check."

### "Multiple object sets found"

Delete any duplicate controllers or models that Visual Studio auto-generated.

### "The view was not found"

- Make sure view files are in the correct folders
- Check spelling: `Views/Item/Index.cshtml` (capital I in Item)
- Ensure files are included in the project (not just in the folder)

### Browser shows blank or default page

- Check the URL — it should go to `/Account/Login`
- In `RouteConfig.cs`, verify the default route points to `Account/Login`

---

## Step 8: Verification Checklist

After the app is running, test each feature:

| # | Test | How | Expected |
|---|------|-----|----------|
| 1 | **Login** | Enter `admin@test.com` / `admin123` | Redirected to Item list |
| 2 | **View Items** | Check the Items table | Sample items visible |
| 3 | **Search** | Type "Steel" in search | Only Steel items shown |
| 4 | **Create Item** | Click "New Item" → fill form → submit | Item appears in list |
| 5 | **Edit Item** | Click edit on an unprocessed item → change name → save | Name updated |
| 6 | **Delete Item** | Click delete on a leaf item (no children) → confirm | Item removed |
| 7 | **Process Item** | Click "Process" on Copper Wire → add children → submit | Children created, parent marked processed |
| 8 | **Weight Validation** | During process, add children exceeding weight | Error shown, submit blocked |
| 9 | **Tree View** | Click "Tree View" in navbar | Hierarchical tree displayed |
| 10 | **Logout** | Click Logout | Returned to login page |

> **Take screenshots** at each step for your README and submission!

---

## Quick Reference Card

| Action | Shortcut / Command |
|--------|-------------------|
| Build project | `Ctrl + Shift + B` |
| Run project | `F5` |
| Run without debugging | `Ctrl + F5` |
| Package Manager Console | Tools → NuGet → Package Manager Console |
| Stop running | `Shift + F5` or close browser |
| Rebuild | Build → Rebuild Solution |

---

*If you run into any error not listed here, copy the exact error message and search it — or ask for help!*
