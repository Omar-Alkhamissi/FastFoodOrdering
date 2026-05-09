# FastFoodOrdering

FastFoodOrdering is a full-stack ordering application with a Quasar/Vue frontend and an ASP.NET Core API. It supports browsing categories and products, locating stores, managing a tray/cart, and viewing past orders.

## Features

- Category and product browsing
- Tray/cart management
- Store lookup and mapping utilities
- User registration, login, and logout screens
- Past order history view
- ASP.NET Core backend with Entity Framework and JWT package support

## Tech Stack

- Vue 3 and Quasar
- ASP.NET Core 8
- Entity Framework Core with SQL Server provider
- Swagger/OpenAPI

## Getting Started

Frontend:

```bash
cd Front-End-Vue
npm install
npm run dev
```

Backend:

```bash
cd Back-End
dotnet restore FastFoodOrdering.sln
dotnet run --project FastFoodAPI/FastFoodOrdering.csproj
```

Set `MenuData:Url` in `Back-End/FastFoodAPI/appsettings.json`, user secrets, or environment variables before loading external menu data.

## Project Structure

- `Front-End-Vue/`: Quasar frontend
- `Back-End/FastFoodAPI/`: ASP.NET Core API
- `Back-End/FastFoodOrdering.sln`: backend solution
