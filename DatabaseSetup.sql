-- ═══════════════════════════════════════════════════════════════
-- ITEM PROCESSING SYSTEM — Database Setup Script
-- Run this in SQL Server Management Studio (SSMS)
-- ═══════════════════════════════════════════════════════════════

-- Step 1: Create the database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ItemProcessingDB')
BEGIN
    CREATE DATABASE ItemProcessingDB;
    PRINT 'Database ItemProcessingDB created successfully.';
END
ELSE
    PRINT 'Database ItemProcessingDB already exists.';
GO

USE ItemProcessingDB;
GO

-- Step 2: Create Users table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Email       NVARCHAR(256) NOT NULL,
        Password    NVARCHAR(256) NOT NULL,

        CONSTRAINT UQ_Users_Email UNIQUE (Email)
    );
    PRINT 'Table Users created.';
END
GO

-- Step 3: Create Items table with self-referencing foreign key
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Items')
BEGIN
    CREATE TABLE Items (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(200) NOT NULL,
        Weight      DECIMAL(10,2) NOT NULL,
        ParentId    INT NULL,
        IsProcessed BIT NOT NULL DEFAULT 0,
        CreatedAt   DATETIME NOT NULL DEFAULT GETDATE(),

        -- Self-referencing foreign key: ParentId points back to Items.Id
        CONSTRAINT FK_Items_ParentItem FOREIGN KEY (ParentId)
            REFERENCES Items(Id)
            -- NO CASCADE DELETE: prevents accidental recursive deletion
    );
    PRINT 'Table Items created.';
END
GO

-- Step 4: Add index on ParentId for faster tree queries
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Items_ParentId')
BEGIN
    CREATE INDEX IX_Items_ParentId ON Items(ParentId);
    PRINT 'Index on ParentId created.';
END
GO

-- Step 5: Seed a test user
IF NOT EXISTS (SELECT * FROM Users WHERE Email = 'admin@test.com')
BEGIN
    INSERT INTO Users (Email, Password)
    VALUES ('admin@test.com', 'admin123');
    PRINT 'Test user created: admin@test.com / admin123';
END
GO

-- Step 6: Seed sample data (optional — for testing)
IF NOT EXISTS (SELECT * FROM Items WHERE Name = 'Steel Bar')
BEGIN
    -- Root items
    INSERT INTO Items (Name, Weight, ParentId, IsProcessed)
    VALUES ('Steel Bar', 100.00, NULL, 1);        -- Id = 1
    
    INSERT INTO Items (Name, Weight, ParentId, IsProcessed)
    VALUES ('Copper Wire', 50.00, NULL, 0);       -- Id = 2

    -- Children of Steel Bar (Id = 1)
    INSERT INTO Items (Name, Weight, ParentId, IsProcessed)
    VALUES ('Bolt', 30.00, 1, 0);                 -- Id = 3
    
    INSERT INTO Items (Name, Weight, ParentId, IsProcessed)
    VALUES ('Plate', 40.00, 1, 1);                -- Id = 4
    
    INSERT INTO Items (Name, Weight, ParentId, IsProcessed)
    VALUES ('Scrap', 20.00, 1, 0);                -- Id = 5

    -- Grandchildren of Plate (Id = 4)
    INSERT INTO Items (Name, Weight, ParentId, IsProcessed)
    VALUES ('Small Plate', 20.00, 4, 0);          -- Id = 6
    
    INSERT INTO Items (Name, Weight, ParentId, IsProcessed)
    VALUES ('Bracket', 15.00, 4, 0);              -- Id = 7

    PRINT 'Sample data seeded successfully.';
END
GO

-- ═══════════════════════════════════════════════════════════════
-- VERIFICATION: Run these queries to confirm everything is set up
-- ═══════════════════════════════════════════════════════════════

PRINT '';
PRINT '═══ VERIFICATION ═══';
PRINT '';

-- Check Users
SELECT 'Users' AS TableName, COUNT(*) AS RowCount FROM Users;

-- Check Items
SELECT 'Items' AS TableName, COUNT(*) AS RowCount FROM Items;

-- Show item hierarchy
SELECT 
    i.Id,
    i.Name,
    i.Weight,
    i.ParentId,
    p.Name AS ParentName,
    i.IsProcessed,
    i.CreatedAt
FROM Items i
LEFT JOIN Items p ON i.ParentId = p.Id
ORDER BY COALESCE(i.ParentId, i.Id), i.Id;

PRINT 'Setup complete! You can now run the application.';
GO
