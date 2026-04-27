@echo off
echo Setting up database...
cd /d "C:\Users\Avinash Tech\Downloads\sales_and_inventory_management_system_0 (1)\SalesInventoryWeb"

echo Step 1: Installing EF tool if needed...
dotnet tool install --global dotnet-ef --ignore-failed

echo Step 2: Creating migration...
dotnet ef migrations add Initial

echo Step 3: Applying migration to database...
dotnet ef database update

echo Step 4: Starting the application...
dotnet run

pause