# Esqui3 — Inicialización del proyecto (.NET)

Este documento resume la configuración inicial de la solución y el backend API, pensado para alguien que viene de **Django** y está dando sus primeros pasos en **C# / .NET**.

## Comandos ejecutados

```bash
dotnet new sln -n Esqui3
dotnet new webapi -n Esqui3.Api
dotnet sln add Esqui3.Api
cd Esqui3.Api
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
```

| Comando / Paquete                                   | Qué hace                                                                       | Equivalente / idea en Django                                      |
| :-------------------------------------------------- | :----------------------------------------------------------------------------- | :---------------------------------------------------------------- |
| `dotnet new sln -n Esqui3`                          | Crea la **solución** (`.sln`), un contenedor para agrupar uno o más proyectos. | Carpeta raíz donde conviven tu proyecto Django y otros servicios. |
| `dotnet new webapi -n Esqui3.Api`                   | Crea el proyecto de API REST con configuración base.                           | `django-admin startproject` + una app base de API.                |
| `dotnet sln add Esqui3.Api`                         | Registra el proyecto dentro de la solución para compilarlos y abrirlos juntos. | Vincular una app/módulo al proyecto principal.                    |
| `Microsoft.EntityFrameworkCore.Design`              | Habilita herramientas de consola para migraciones.                             | `makemigrations` / `migrate`.                                     |
| `Pomelo.EntityFrameworkCore.MySql`                  | Proveedor de EF Core para **MySQL / MariaDB**.                                 | Driver MySQL en `DATABASES` (`mysqlclient` / `PyMySQL`).          |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Tablas y utilidades para usuarios, roles y contraseñas.                        | `django.contrib.auth`.                                            |
| `Microsoft.AspNetCore.Authentication.JwtBearer`     | Valida tokens **JWT** en peticiones entrantes.                                 | `djangorestframework-simplejwt`.                                  |

> **Nota sobre la base de datos:** Actualmente se usa **SQLite** temporalmente en desarrollo (por compatibilidad de `Pomelo` con la versión de .NET instalada). La estructura de `AppDbContext` está lista para migrar a MySQL cuando salga la versión compatible.

## Estructura de carpetas (`Esqui3.Api/`)

```text
Esqui3.Api/
├── Controllers/
├── Data/
├── Dtos/
└── Models/
```

| Carpeta            | Qué va acá                                                                                                     | Equivalente / idea en Django          |
| :----------------- | :------------------------------------------------------------------------------------------------------------- | :------------------------------------ |
| **`Models/`**      | Clases que representan las tablas de la base de datos.                                                         | `models.py`                           |
| **`Data/`**        | Configuración de EF Core (`AppDbContext`) y migraciones.                                                       | Configuración del ORM + `migrations/` |
| **`Dtos/`**        | **Data Transfer Objects**: clases para recibir o devolver datos por la API sin exponer las entidades de la BD. | `serializers.py` (DRF)                |
| **`Controllers/`** | Endpoints HTTP (`GET`, `POST`, `PUT`, `DELETE`).                                                               | `views.py` + `urls.py`                |

## Modelos y Contexto de Base de Datos (`Models/` y `Data/`)

| Archivo                    | Qué hace                                                                                                      | Equivalente / idea en Django                     |
| :------------------------- | :------------------------------------------------------------------------------------------------------------ | :----------------------------------------------- |
| **`Models/TipoCancha.cs`** | Representa los tipos de cancha (ej. Fútbol 5, Pádel, Tenis).                                                  | `class TipoCancha(models.Model)` en `models.py`. |
| **`Models/Cancha.cs`**     | Representa las canchas y se relaciona con `TipoCancha` mediante `TipoId`.                                     | Modelo con `models.ForeignKey(TipoCancha, ...)`. |
| **`Data/AppDbContext.cs`** | Hereda de `DbContext`. Registra los `DbSet<T>` (`TiposCancha`, `Canchas`) que actúan como puente hacia la BD. | Parte de `settings.py` + el manager `objects`.   |

### `OnModelCreating` en `AppDbContext.cs` (esquema, no validación de API)

Configura cómo **Entity Framework Core** traduce las entidades a tablas al generar migraciones (no reemplaza la validación de los **DTOs**):

- **Columnas y restricciones:** `HasMaxLength`, `IsRequired`, `HasIndex(...).IsUnique()`.
- **Conversión de enums:** `HasConversion(...)` guarda `EstadoCancha` en minúsculas (`disponible` / `mantenimiento`), similar a `TextChoices`.
- **Relaciones y borrado:** `OnDelete(DeleteBehavior.Restrict)` equivale a `on_delete=models.PROTECT`.

> **Nota SQLite:** SQLite no aplica `HasMaxLength` como límite estricto en disco (lo guarda como texto). Para garantizar límites de longitud en desarrollo con SQLite, apoyate también en la validación de los **DTOs**.

## DTOs y Controladores (`Dtos/` y `Controllers/`)

| Archivo / bloque                       | Qué hace                                                                                                                                                               | Equivalente / idea en Django                    |
| :------------------------------------- | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :---------------------------------------------- |
| **`Dtos/CanchaDto.cs`**                | Define qué campos exactos se envían o reciben en la API para no exponer la entidad completa de la BD.                                                                  | `serializers.py` (DRF).                         |
| **`Controllers/CanchasController.cs`** | Expone `GET /api/v1/canchas` y `GET /api/v1/canchas/{id}`. Recibe `AppDbContext` por inyección en el constructor y proyecta directo a `CanchaDto` con `Select(ToDto)`. | `views.py` + `urls.py` (`APIView` / `ViewSet`). |
| **`AsNoTracking()`**                   | Indica que la consulta es de solo lectura (no rastrea cambios en memoria, más liviano en `GET`).                                                                       | Similar a usar `.values()` / `.values_list()`.  |

> **Flujo de una petición:** Cliente (Angular) → **Controller** → **`AppDbContext`** (consulta/guarda el **Model** en la BD) → **Controller** (devuelve el **DTO** en JSON).

## Configuración y arranque (`appsettings.json` y `Program.cs`)

| Archivo / bloque                                       | Qué hace                                                                                                       | Equivalente / idea en Django              |
| :----------------------------------------------------- | :------------------------------------------------------------------------------------------------------------- | :---------------------------------------- |
| **`appsettings.json` (`ConnectionStrings:Default`)**   | Guarda la cadena de conexión a SQLite (`Data Source=esquiu3.db`).                                              | `DATABASES` en `settings.py`.             |
| **`Program.cs` (`AddDbContext` + `UseSqlite`)**        | Registra `AppDbContext` en el contenedor de dependencias usando SQLite.                                        | Configuración interna del ORM al iniciar. |
| **`Program.cs` (`AddControllers` + `AddJsonOptions`)** | Activa los controladores y configura JSON en `snake_case` (`SnakeCaseLower`) y enums como texto en minúsculas. | Configuración JSON / renderers en DRF.    |
| **`Program.cs` (`app.MapControllers()`)**              | Conecta las rutas definidas con atributos (`[Route]`, `[HttpGet]`) al pipeline HTTP.                           | Incluir las rutas en `urls.py`.           |

## Datos iniciales / Seed (`Data/DbSeeder.cs`)

Al iniciar la aplicación, `DbSeeder` se encarga de preparar la base de datos y cargar los primeros datos de prueba/configuración de forma **idempotente** (si lo corrés dos veces, no duplica registros).

| Bloque                           | Qué hace                                                                                                                                           | Equivalente / idea en Django                                                                              |
| :------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------- | :-------------------------------------------------------------------------------------------------------- |
| **`db.Database.MigrateAsync()`** | Crea la base de datos si no existe y aplica las migraciones pendientes al arrancar.                                                                | Correr `python manage.py migrate` antes de levantar el servidor.                                          |
| **`SeedCanchasAsync` (Tipos)**   | Busca `"Futbol 8"` y `"Futbol 11"`; si no existen, los crea.                                                                                       | `TipoCancha.objects.get_or_create(...)` en un comando personalizado (`management/commands`) o `loaddata`. |
| **`SeedCanchasAsync` (Canchas)** | Crea las canchas `Cancha 1` a `Cancha 13` (1–10 Fútbol 11 césped natural, 11 Fútbol 11 sintético, 12–13 Fútbol 8 sintético) si todavía no existen. | Mismo patrón `get_or_create` dentro de un loop o una fixture JSON.                                        |

## Usuarios, Roles e Identity (`Models/` y `Data/AppDbContext.cs`)

Se incorporó la gestión de usuarios y roles usando **ASP.NET Core Identity**, y se adaptó `AppDbContext` para heredar de **`IdentityDbContext`**.

| Cambio / Archivo                            | Qué hace                                                                                                                                                                                                                                 | Equivalente / idea en Django                                                                                  |
| :------------------------------------------ | :--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------ |
| **Modelos `Usuario` y `Rol`**               | Representan a los usuarios y roles del sistema heredando de `IdentityUser` e `IdentityRole` (o con su tipo de clave, ej. `int` / `string`), lo que ya incluye campos como email, password hash, username y permisos.                     | Extender `AbstractUser` (para `Usuario`) y usar `Group` / `Permission` de `django.contrib.auth` (para `Rol`). |
| **`AppDbContext : IdentityDbContext<...>`** | Al cambiar la herencia de `DbContext` a `IdentityDbContext`, EF Core agrega automáticamente las tablas de Identity (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, etc.) junto con tus `DbSet` del negocio (`TiposCancha`, `Canchas`). | Tener `django.contrib.auth` activo en `INSTALLED_APPS` y correr sus migraciones junto a las de tus apps.      |

## Configuración y arranque (`Program.cs`)

| Bloque                                  | Qué hace                                                                                                                                                                                                                                                                                                                      | Equivalente / idea en Django                                                                                                       |
| :-------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | :--------------------------------------------------------------------------------------------------------------------------------- |
| **`AddIdentity<Usuario, Rol>`**         | Registra el sistema de identidad con tus modelos `Usuario` y `Rol`. Configura email único, longitud mínima de contraseña (`8`) sin exigir mayúsculas/símbolos, y conecta Identity a `AppDbContext` (`AddEntityFrameworkStores`). `AddDefaultTokenProviders()` habilita tokens internos (ej. reseteo de clave o confirmación). | `AUTH_USER_MODEL` + `AUTH_PASSWORD_VALIDATORS` + `django.contrib.auth` en `settings.py`.                                           |
| **`ConfigureApplicationCookie`**        | Ajusta la cookie de sesión que usa Identity: `HttpOnly` (no accesible desde JS en Angular), `SameSite=Lax`, duración de 14 días, y reemplaza los redirects HTML por `401` / `403` (clave para una API REST).                                                                                                                  | `SESSION_COOKIE_HTTPONLY`, `SESSION_COOKIE_SAMESITE`, `SESSION_COOKIE_AGE` y comportamiento de `LoginRequiredMixin` / DRF en APIs. |
| **`AddControllers` + `AddJsonOptions`** | Activa los controladores y serializa JSON en `snake_case` (`SnakeCaseLower`) y enums como texto en minúsculas.                                                                                                                                                                                                                | `DEFAULT_RENDERER_CLASSES` / configuración de JSON en DRF.                                                                         |
| **`Configure<ApiBehaviorOptions>`**     | Personaliza la respuesta cuando falla la validación automática del modelo/DTO: devuelve un `400 Bad Request` con un diccionario `{ campo_en_snake_case: [errores] }`.                                                                                                                                                         | El formato de errores de validación por campo que devuelve DRF (`serializers.errors`).                                             |
| **`if (args.Contains("--seed"))`**      | Solo ejecuta `DbSeeder.SeedAsync` si levantás la app con `--seed` (no en cada `dotnet run` normal).                                                                                                                                                                                                                           | Correr un `management/commands` o script de carga inicial a demanda.                                                               |
| **`app.MapControllers()`**              | Conecta las rutas de los controladores (`[Route]`, `[HttpGet]`, etc.) al pipeline HTTP.                                                                                                                                                                                                                                       | Incluir las rutas en `urls.py`.                                                                                                    |
