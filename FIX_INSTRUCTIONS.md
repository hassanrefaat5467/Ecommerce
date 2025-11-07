# ?? Fix Instructions - Product Ownership Database Update

## ? **Problem:**
The database doesn't have the new columns `CreatedByUserId` and `CreatedDate` in the Products table, causing the error:
```
Invalid column name 'CreatedByUserId'.
Invalid column name 'CreatedDate'.
```

---

## ? **Solution - Choose ONE of the following methods:**

### **Method 1: Using Package Manager Console (Recommended)**

1. **Stop the application** (Press Shift+F5 in Visual Studio)

2. **Open Package Manager Console:**
   - Tools ? NuGet Package Manager ? Package Manager Console

3. **Set Default Project:**
   - In the console dropdown, select: **DataAccessLayer**

4. **Run these commands:**
   ```powershell
   # Update the database
   Update-Database
   ```

5. **If it fails, try removing and re-adding migration:**
   ```powershell
   # Remove the migration
   Remove-Migration
   
   # Add it again
   Add-Migration AddProductOwnership
   
   # Apply to database
   Update-Database
   ```

---

### **Method 2: Using Command Line**

1. **Stop the application**

2. **Open PowerShell/Terminal** in the solution directory

3. **Run:**
   ```powershell
   cd "D:\ITI\MVC_Project\Ecommerce\PresentationLayer"
   dotnet ef database update --project "../DataAccessLayer/DataAccessLayer.csproj"
   ```

---

### **Method 3: Manual SQL Script (If EF fails)**

I've created a SQL script for you at:
`DataAccessLayer/Migrations/ApplyProductOwnership.sql`

**Steps:**
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your database server
3. Open the SQL file: `ApplyProductOwnership.sql`
4. **IMPORTANT:** Change line 6 to your actual database name:
   ```sql
   USE [YourDatabaseName]  -- Change this!
   ```
5. Execute the script (F5)
6. Verify the columns were added

---

## ?? **Verify the Fix:**

After applying the migration, verify in SSMS:

```sql
-- Check if columns exist
SELECT 
    COLUMN_NAME, 
    DATA_TYPE, 
    IS_NULLABLE 
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Products'
    AND COLUMN_NAME IN ('CreatedByUserId', 'CreatedDate')
```

**Expected Result:**
```
CreatedByUserId    nvarchar    YES
CreatedDate        datetime2   NO
```

---

## ?? **After Migration - Assign Ownership to Existing Products (Optional)**

If you want to assign existing products to the admin user:

```sql
-- Find admin user ID
SELECT Id, Email, FullName FROM AspNetUsers WHERE Email = 'admin@shop.com'

-- Assign products to admin
DECLARE @AdminUserId NVARCHAR(450)
SELECT @AdminUserId = Id FROM AspNetUsers WHERE Email = 'admin@shop.com'

UPDATE Products
SET CreatedByUserId = @AdminUserId
WHERE CreatedByUserId IS NULL

-- Verify
SELECT Id, Name, CreatedByUserId, CreatedDate FROM Products
```

---

## ?? **Testing After Fix:**

1. **Restart the application** (F5)

2. **Test as Buyer:**
   - Login with buyer account
   - Navigate to `/Buyer/Dashboard` - Should work ?
   - Go to Products page - Should work ?
   - Add product to cart - Should work ?
   - Create a new product - Should work ?

3. **Verify Product Creation:**
   - Create a new product
   - Check in database:
     ```sql
     SELECT TOP 1 * FROM Products ORDER BY Id DESC
     ```
   - `CreatedByUserId` should have your user ID
   - `CreatedDate` should have current date

4. **Test Buyer Restrictions:**
   - Create product with Buyer A
   - Login as Buyer B
   - Try to edit Buyer A's product
   - Should see: "You don't have permission" ?

---

## ?? **Common Issues & Solutions:**

### **Issue 1: "Migration already applied"**
```powershell
# Reset and reapply
dotnet ef database update 0
dotnet ef database update
```

### **Issue 2: "Build failed"**
- Close Visual Studio
- Delete `bin` and `obj` folders in all projects
- Reopen and rebuild

### **Issue 3: "Process locked"**
```powershell
# Kill all dotnet processes
taskkill /F /IM dotnet.exe /T
Start-Sleep -Seconds 5
# Then try migration again
```

### **Issue 4: Cart not working**
The cart should work fine for buyers. The authorization is:
```csharp
[Authorize(Roles = "Admin, User ,Buyer")]
```

This includes Buyer role, so cart operations should work.

---

## ?? **Quick Fix Summary:**

1. ? Stop application
2. ? Run: `Update-Database` in Package Manager Console
3. ? Restart application
4. ? Test buyer dashboard
5. ? Test product creation
6. ? Test cart functionality

---

## ?? **Troubleshooting Buyer Dashboard:**

If buyer dashboard still doesn't load after migration:

1. **Check User Roles:**
   ```sql
   SELECT u.Email, u.FullName, r.Name as Role
   FROM AspNetUsers u
   JOIN AspNetUserRoles ur ON u.Id = ur.UserId
   JOIN AspNetRoles r ON ur.RoleId = r.Id
   WHERE u.Email = 'your-buyer-email@example.com'
   ```

2. **Verify Buyer Role Exists:**
   ```sql
   SELECT * FROM AspNetRoles WHERE Name = 'Buyer'
   ```

3. **If role doesn't exist:**
   ```sql
   INSERT INTO AspNetRoles (Id, Name, NormalizedName)
   VALUES (NEWID(), 'Buyer', 'BUYER')
   ```

---

## ? **Final Checklist:**

- [ ] Migration applied successfully
- [ ] Products table has CreatedByUserId column
- [ ] Products table has CreatedDate column
- [ ] Application runs without errors
- [ ] Buyer can access dashboard
- [ ] Buyer can view products
- [ ] Buyer can add to cart
- [ ] Buyer can create products
- [ ] Buyer can only edit own products
- [ ] Admin can edit any product

---

**Need Help?** Check the error logs in the console after trying each method.
