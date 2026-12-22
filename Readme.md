# Esqui3 — Inicialización del proyecto (.NET)

Este documento resume los comandos iniciales para crear la solución y el backend API, pensado para alguien que viene de **Django** y está dando sus primeros pasos en **C# / .NET**.

## Comandos ejecutados

```bash
dotnet new sln -n Esqui3
dotnet new webapi -n Esqui3.Api
dotnet sln add Esqui3.Api
cd Esqui3.Api
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

## Estructura de carpetas (`Esqui3.Api/`)

```text
Esqui3.Api/
├── Controllers/
├── Data/
├── Dtos/
└── Models/
```
