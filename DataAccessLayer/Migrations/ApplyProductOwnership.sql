-- =====================================================
-- Add Product Ownership Columns
-- Run this in SQL Server Management Studio
-- =====================================================

USE [YourDatabaseName]  -- Change this to your actual database name
GO

-- Step 1: Add CreatedByUserId column (nullable)
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = 'CreatedByUserId')
BEGIN
    ALTER TABLE [dbo].[Products]
    ADD [CreatedByUserId] NVARCHAR(MAX) NULL
    PRINT 'CreatedByUserId column added successfully'
END
ELSE
BEGIN
    PRINT 'CreatedByUserId column already exists'
END
GO

-- Step 2: Add CreatedDate column with default value
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = 'CreatedDate')
BEGIN
    ALTER TABLE [dbo].[Products]
    ADD [CreatedDate] DATETIME2 NOT NULL DEFAULT GETDATE()
    PRINT 'CreatedDate column added successfully'
END
ELSE
BEGIN
    PRINT 'CreatedDate column already exists'
END
GO

-- Step 3: Update existing products with current date if they have default date
UPDATE [dbo].[Products]
SET [CreatedDate] = GETDATE()
WHERE [CreatedDate] = '0001-01-01 00:00:00.0000000'
GO

-- Step 4: (Optional) Assign existing products to admin user
-- Uncomment and modify the admin email if you want to assign ownership

/*
DECLARE @AdminUserId NVARCHAR(450)
SELECT TOP 1 @AdminUserId = Id FROM AspNetUsers WHERE Email = 'admin@shop.com'

UPDATE [dbo].[Products]
SET [CreatedByUserId] = @AdminUserId
WHERE [CreatedByUserId] IS NULL

PRINT 'Existing products assigned to admin'
*/
GO

-- Step 5: Verify the changes
SELECT TOP 10 
    Id, 
    Name, 
    CreatedByUserId, 
    CreatedDate 
FROM [dbo].[Products]
ORDER BY Id DESC
GO

PRINT 'Migration completed successfully!'
GO
