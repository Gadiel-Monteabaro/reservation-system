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

## Modelos y Contexto de Base de Datos (`Models/` y `Data/`)

En este paso se definieron las primeras entidades del negocio y el puente hacia MySQL con **Entity Framework Core**.

| Archivo | Qué hace | Equivalente / idea en Django |
| :--- | :--- | :--- |
| **`Models/TipoCancha.cs`** | Representa la tabla de tipos de cancha (por ejemplo: Fútbol 5, Pádel, Tenis). Define sus columnas como propiedades C#. | Una clase en `models.py` (ej. `class TipoCancha(models.Model)`). |
| **`Models/Cancha.cs`** | Representa la tabla de canchas. Se relaciona con `TipoCancha` (normalmente con una clave foránea `TipoCanchaId` y su propiedad de navegación). | Un modelo en `models.py` con un `models.ForeignKey(TipoCancha, ...)`. |
| **`Data/AppDbContext.cs`** | Hereda de `DbContext` (o `IdentityDbContext` si ya incluye usuarios). Registra los `DbSet<T>` (`TiposCancha`, `Canchas`) que le indican a EF Core qué tablas mapear y consultar en la BD. | No hay un único archivo igual: combina parte de `settings.py` (conexión/gestión del ORM) y el `objects` manager que usás para hacer consultas (`Cancha.objects.all()`). |

## DTOs y Controladores (`Dtos/` y `Controllers/`)

Con los modelos y el `AppDbContext` listos, se agregó la capa que expone y recibe los datos por HTTP para **Cancha**.

| Archivo | Qué hace | Equivalente / idea en Django |
| :--- | :--- | :--- |
| **`Dtos/CanchaDto.cs`** *(o los DTOs de lectura/creación)* | Define qué campos exactos se envían o se reciben en la API (por ejemplo, sin exponer la entidad completa de la BD ni propiedades innecesarias). | `serializers.py` en Django REST Framework (`ModelSerializer`). |
| **`Controllers/CanchasController.cs`** | Expone los endpoints REST (`GET`, `POST`, `PUT`, `DELETE`). Recibe la petición, trabaja con los DTOs, consulta/guarda a través de `AppDbContext` y devuelve el código HTTP correspondiente (`200`, `201`, `400`, `404`). | `views.py` + `urls.py` (en .NET las rutas suelen definirse directo arriba de la clase/método con atributos como `[Route("api/[controller]")]`, `[HttpGet]`, `[HttpPost]`). |