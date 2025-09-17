# Blazor Web App Template — EF Core + Liquibase

## Setup
create a `.env` file at the project root with the following content using your own values:
```
DB_PASS=Str0ng!Passw0rd!
DB_NAME=master
DB_USER=SA
```

## Run
```
docker compose up
```
- Swagger: http://localhost:8080/swagger
- Products: http://localhost:8080/api/products

## Blazor Client
```
cd src/Client
dotnet restore
dotnet run
```
- UI: http://localhost:5000

The client uses `Microsoft.AspNetCore.Components.WebAssembly` and includes `_Imports.razor` so Router/RouteView work.