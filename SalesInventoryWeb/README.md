# Sales and Inventory Management System - Web Version

## Quick Start (Easiest)

### Option 1: Using Visual Studio (Recommended)
1. Open `SalesInventoryWeb.sln` in Visual Studio 2022
2. Press `F5` to run
3. Browser opens automatically to https://localhost:5001

### Option 2: Using Command Line
1. Open PowerShell in this folder
2. Run: `dotnet restore`
3. Run: `dotnet ef migrations add Initial`
4. Run: `dotnet ef database update`
5. Run: `dotnet run`
6. Open browser: http://localhost:5000

## Features
- Dashboard with charts (Chart.js)
- Product management (CRUD)
- Customer management
- Sales tracking
- Responsive design (Bootstrap)

## Database
- Uses SQLite (file: salesinventory.db)
- Auto-creates on first run
- Sample data included

## Troubleshooting
- If `dotnet` not found: Install .NET 8 SDK from https://dotnet.microsoft.com/download
- If migration fails: Delete `salesinventory.db` and repeat steps 3-4
- If chart not showing: Check browser console, ensure internet for CDN

## Deploy to Cloud
- Railway.app: Connect GitHub repo, deploy automatically
- Heroku: `heroku create`, push to heroku
- Azure App Service: Deploy from GitHub

---
Made with ASP.NET Core MVC 10.0