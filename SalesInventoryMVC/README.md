# Sales and Inventory Management System Migration to ASP.NET Core MVC

## Overview
The VB.NET Windows Forms application has been migrated to ASP.NET Core MVC with Entity Framework and SQL Server. Key features ported include user authentication, product management, and basic structure for other modules.

## Project Structure
- **Models**: Entity classes for User, Product, Customer, Supplier, Sale, Purchase, etc.
- **Controllers**: Home, Account, Products controllers.
- **Views**: Responsive UI using Bootstrap.
- **Database**: SQL Server with Entity Framework Core.

## Setup Instructions

### Prerequisites
- .NET 6.0 SDK
- SQL Server
- Visual Studio or VS Code

### Steps
1. Open the project in Visual Studio.
2. Update the connection string in `appsettings.json` to point to your SQL Server instance.
3. Run the following commands in Package Manager Console:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
4. Run the application.

## Features Implemented
- User login/logout
- Product CRUD operations
- Basic responsive UI

## Additional Features to Implement
- Customer/Supplier management
- Sales/Purchase billing
- Stock management
- Reports (using Excel export)
- Notifications (SMS integration)
- Dashboard with charts

## Deployment

### Local Hosting
- Use IIS: Publish the project and host on IIS.
- Use Kestrel: Run `dotnet run` for development.

### Azure Hosting
1. Create an Azure App Service.
2. Publish the project to Azure.
3. Configure SQL Server on Azure or use Azure SQL Database.
4. Update connection string in Azure App Settings.

For detailed deployment guide, refer to Microsoft's documentation on deploying ASP.NET Core apps.