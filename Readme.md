# Esquiú 3 — Sistema de reservas de canchas de fútbol (versión .NET)

Sistema web para reservar canchas de fútbol 8 y fútbol 11 del complejo Esquiú 3 (Córdoba). Los clientes consultan los horarios ocupados, reservan y cancelan turnos. Los administradores confirman las reservas pendientes.

Este repositorio es una **migración a ASP.NET Core** del proyecto académico original (Django + Angular), hecha con fines de práctica. El frontend en Angular se reutilizó con pocos cambios; el backend se reescribió por completo.

---

## Índice

1. [Tecnologías y librerías](#1-tecnologías-y-librerías)
2. [Requisitos previos](#2-requisitos-previos)
3. [Estructura del proyecto](#3-estructura-del-proyecto)
4. [Preparar el proyecto sin tocar el original](#4-preparar-el-proyecto-sin-tocar-el-original)
5. [Backend paso a paso](#5-backend-paso-a-paso)
6. [Frontend paso a paso](#6-frontend-paso-a-paso)
7. [Cómo ejecutarlo](#7-cómo-ejecutarlo)
8. [Usuarios de prueba](#8-usuarios-de-prueba)
9. [Endpoints](#9-endpoints)
10. [Reglas de negocio](#10-reglas-de-negocio)
11. [Pruebas con Postman](#11-pruebas-con-postman)
12. [Git y commits](#12-git-y-commits)
13. [Problemas comunes](#13-problemas-comunes)
14. [Equivalencias Django → .NET](#14-equivalencias-django--net)
15. [Créditos](#15-créditos)

---

## 1. Tecnologías y librerías

### Backend

| Tecnología | Uso |
|---|---|
| .NET 11 / ASP.NET Core (controllers) | API REST |
| Entity Framework Core 11 | ORM y migraciones |
| SQLite | Base de datos (un archivo `esquiu3.db`, sin servidor) |
| ASP.NET Core Identity | Usuarios, roles y sesión con cookie |

Paquetes NuGet instalados:

| Paquete | Para qué sirve |
|---|---|
| `Microsoft.EntityFrameworkCore.Design` | Herramientas de migraciones |
| `Microsoft.EntityFrameworkCore.Sqlite` | Proveedor de SQLite |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | Identity sobre EF Core |
| `Microsoft.AspNetCore.OpenApi` | Viene con la plantilla `webapi` |

Todos los paquetes `Microsoft.*` tienen que estar en la **misma versión mayor** (11.0.x). Si no, aparecen warnings de compatibilidad.

Paquetes que se probaron y se descartaron:

| Paquete | Motivo |
|---|---|
| `Pomelo.EntityFrameworkCore.MySql` | Su última versión (9.0.0) solo soporta EF Core 9, y el proyecto usa EF Core 11. Se cambió MySQL por SQLite |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | No se usa: el proyecto original usaba sesión con cookie, no JWT |

### Frontend

| Tecnología | Uso |
|---|---|
| Angular 22 y TypeScript | Aplicación de una sola página |
| Bootstrap 5.3 | Estilos |

### Herramientas

| Herramienta | Uso |
|---|---|
| `dotnet-ef` (herramienta global) | Crear y aplicar migraciones |
| Angular CLI | `ng serve` |
| Postman | Probar la API (maneja cookies) |
| DB Browser for SQLite | Ver y editar `esquiu3.db` (opcional) |

---

## 2. Requisitos previos

- **.NET SDK 11**
- **Node.js** (versión LTS) y **Angular CLI**
- **Git**

Verificar la instalación:

```bash
dotnet --version
node --version
ng version
git --version
```

Instalar las herramientas globales:

```bash
dotnet tool install --global dotnet-ef
dotnet ef --version

npm install -g @angular/cli
```

Si `dotnet-ef` ya estaba instalado y hay que actualizarlo:

```bash
dotnet tool update --global dotnet-ef
```

---

## 3. Estructura del proyecto

```
ReservatiosSystem/
├── Esquiu3.sln
├── README.md
├── .gitignore
├── Esquiu3.Api/
│   ├── Controllers/
│   │   ├── CanchasController.cs
│   │   ├── UsuariosController.cs
│   │   └── ReservasController.cs
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   ├── DbSeeder.cs
│   │   └── MinusculasConverter.cs
│   ├── Dtos/
│   │   ├── CanchaDto.cs
│   │   ├── UsuarioDtos.cs
│   │   └── ReservaDtos.cs
│   ├── Migrations/
│   ├── Models/
│   │   ├── TipoCancha.cs
│   │   ├── Cancha.cs
│   │   ├── Rol.cs
│   │   ├── Usuario.cs
│   │   └── Reserva.cs
│   ├── Services/
│   │   ├── FinalizarReservasService.cs
│   │   └── HoraArgentina.cs
│   ├── appsettings.json
│   └── Program.cs
└── Esquiu3.Web/          (copia del frontend Angular)
```

---

## 4. Preparar el proyecto sin tocar el original

El frontend viene del repositorio del equipo. Para **no modificar el original**, se trabaja sobre una copia que queda desconectada de su repositorio.

> Los comandos están pensados para **Git Bash** en Windows. `robocopy` no funciona bien en Git Bash; por eso se usa `cp`.

**1. Clonar el repositorio original (solo para consultarlo):**

```bash
git clone https://github.com/Hacknet-ISPC/SharedSpaceManager.git
```

**2. Averiguar la ruta real del repositorio clonado:**

```bash
cd SharedSpaceManager
pwd
```

**3. Copiar solo la carpeta `frontend` al proyecto propio:**

```bash
cp -r "RUTA_DEL_REPO_CLONADO/frontend" /c/Users/TU_USUARIO/ruta/ReservatiosSystem/Esquiu3.Web
```

Reemplazar `RUTA_DEL_REPO_CLONADO` por lo que devolvió `pwd`. Alternativa sin terminal: copiar y pegar la carpeta `frontend` con el Explorador de Windows y renombrarla a `Esquiu3.Web`.

**4. Limpiar la copia:**

```bash
cd /c/Users/TU_USUARIO/ruta/ReservatiosSystem/Esquiu3.Web
rm -rf node_modules .angular
ls -a
```

Si en el `ls -a` aparece una carpeta `.git`, borrarla **solo en la copia**:

```bash
rm -rf .git
```

**5. Verificar que el repositorio original quedó intacto.** Si en algún momento se corrió `npm install` o `npm audit fix` dentro del repo clonado:

```bash
cd RUTA_DEL_REPO_CLONADO
git status
git restore package.json package-lock.json
```

El resultado esperado es `nothing to commit, working tree clean`. **No hacer `git push` a ese repositorio.**

---

## 5. Backend paso a paso

### Etapa 0 — Proyecto base y paquetes

```bash
mkdir ReservatiosSystem && cd ReservatiosSystem
git init
dotnet new sln -n Esquiu3
dotnet new webapi -n Esquiu3.Api --use-controllers
dotnet sln add Esquiu3.Api
cd Esquiu3.Api

dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
```

Verificar versiones y vulnerabilidades:

```bash
dotnet build
dotnet list package
dotnet list package --vulnerable --include-transitive
```

Si aparece un warning `NU1903` sobre `Microsoft.Bcl.Cryptography` (paquete indirecto), ver qué lo trae y probar fijarlo como dependencia directa:

```bash
dotnet nuget why Esquiu3.Api.csproj Microsoft.Bcl.Cryptography
dotnet add package Microsoft.Bcl.Cryptography
```

Si persiste, no bloquea la compilación.

Borrar los archivos de ejemplo de la plantilla (`WeatherForecast`) y preparar el `.gitignore`:

```bash
cd ..
dotnet new gitignore
echo "*.db" >> .gitignore
echo "node_modules/" >> .gitignore
echo ".angular/" >> .gitignore
echo "dist/" >> .gitignore
git add .
git commit -m "Initial project setup"
```

### Etapa 1 — Canchas y base de datos

Crear las carpetas `Models`, `Data`, `Dtos` y `Controllers`, y estas clases:

- `Models/TipoCancha.cs` y `Models/Cancha.cs` (con el enum `EstadoCancha`: `Disponible`, `Mantenimiento`).
- `Data/AppDbContext.cs`, con `HasMaxLength`, índice único en `TipoCancha.Nombre`, conversión del enum a texto en minúscula y `OnDelete(DeleteBehavior.Restrict)` (equivale a `on_delete=PROTECT`).
- `Dtos/CanchaDto.cs`, con los campos `tipo_nombre` y `cantidad_jugadores` que usa el frontend.
- `Controllers/CanchasController.cs` con `GET` de listado y de detalle.

Cadena de conexión, en `appsettings.json`:

```json
"ConnectionStrings": {
  "Default": "Data Source=esquiu3.db"
}
```

Primera migración:

```bash
cd Esquiu3.Api
dotnet ef migrations add InicialCanchas
dotnet ef database update
dotnet run
```

Probar `GET http://localhost:PUERTO/api/v1/canchas`: debe devolver `[]`.

### Etapa 2 — Seeder de canchas

`Data/DbSeeder.cs` crea los tipos y las 13 canchas. Es idempotente: se puede ejecutar varias veces sin duplicar datos.

```bash
dotnet run -- --seed
dotnet run
```

El `--` separa los argumentos de `dotnet` de los del programa. Tiene que devolver 13 canchas.

### Etapa 3 — Usuarios con Identity (sesión con cookie)

- `Models/Rol.cs`: `public class Rol : IdentityRole<int>` con la propiedad `Descripcion`.
- `Models/Usuario.cs`: `public class Usuario : IdentityUser<int>` con `FirstName`, `LastName`, `IsActive` y `DateJoined`.
- `AppDbContext` pasa a heredar de `IdentityDbContext<Usuario, Rol, int>` y `OnModelCreating` empieza con `base.OnModelCreating(b);`.
- `Dtos/UsuarioDtos.cs` y `Controllers/UsuariosController.cs` (registro, login, logout y `me`).

En los `record`, los atributos de validación van sobre el parámetro, **sin** `property:`:

```csharp
public record RegistroDto(
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password,
    string? Username = null, string? FirstName = null, string? LastName = null);
```

Migración:

```bash
dotnet build
dotnet ef migrations add AgregarIdentity
dotnet run -- --seed
```

El seeder ya aplica las migraciones pendientes con `MigrateAsync()`.

### Etapa 4 — Reservas

- `Models/Reserva.cs` con el enum `EstadoReserva`: `Pendiente`, `Confirmada`, `Cancelada`, `Finalizada`. Usa `DateOnly` y `TimeOnly`.
- `Data/MinusculasConverter.cs`: guarda los estados en minúscula (`"pendiente"`).
- `Dtos/ReservaDtos.cs` y `Controllers/ReservasController.cs`.

```bash
dotnet build
dotnet ef migrations add AgregarReservas
dotnet run -- --seed
```

### Etapa 5 — Seeder completo y finalización automática

- El seeder carga roles, usuarios, tipos, canchas y reservas de ejemplo con **fechas relativas a hoy** (así los datos de prueba no quedan viejos).
- `Services/FinalizarReservasService.cs` es un `BackgroundService` que cada 5 minutos pasa a `finalizada` las reservas confirmadas cuyo horario ya terminó.

Para empezar con datos limpios (solo en desarrollo):

```bash
# cortar la API con Ctrl+C
rm esquiu3.db
dotnet run -- --seed
dotnet run
```

### Etapa 6 — CORS y conexión con Angular

Ver el `Program.cs` completo más abajo. Puntos clave:

- El origen permitido es exactamente `http://localhost:4200` (sin barra final).
- `AllowCredentials()` es obligatorio para que el navegador acepte la cookie.
- `UseCors()` va **antes** de `UseAuthentication()`.

### Etapa 7 — Extras

**Endpoint de disponibilidad.** `GET /api/v1/canchas/{id}/disponibilidad?fecha=AAAA-MM-DD` devuelve los tramos ocupados de un día. No incluye datos de quién reservó, y las reservas canceladas no cuentan.

**Rechazo de fechas pasadas.** La API no acepta reservas cuyo inicio ya pasó. Usa la hora de Argentina (`Services/HoraArgentina.cs`) y no la del servidor, que normalmente está en UTC: a las 22:00 de Córdoba ya son las 01:00 UTC del día siguiente, y una comparación con la hora del servidor rechazaría los turnos de la noche.

### `Program.cs` completo

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Esquiu3.Api.Data;
using Esquiu3.Api.Models;
using Esquiu3.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddIdentity<Usuario, Rol>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = false;
    o.Password.RequireUppercase = false;
    o.Password.RequireLowercase = false;
    o.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Para una API: devolver 401/403 en vez de redirigir a una página de login
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromDays(14);
    o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
});

// JSON en snake_case y estados en minúscula, como devolvía Django REST Framework
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    o.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower));
});

// Errores de validación con la forma { "campo": ["mensaje"] }
builder.Services.Configure<ApiBehaviorOptions>(o =>
    o.InvalidModelStateResponseFactory = ctx => new BadRequestObjectResult(
        ctx.ModelState.Where(e => e.Value!.Errors.Count > 0).ToDictionary(
            e => JsonNamingPolicy.SnakeCaseLower.ConvertName(e.Key.TrimStart('$', '.')),
            e => e.Value!.Errors.Select(x => x.ErrorMessage).ToArray())));

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:4200")
     .AllowAnyHeader()
     .AllowAnyMethod()
     .AllowCredentials()));

builder.Services.AddHostedService<FinalizarReservasService>();

var app = builder.Build();

// En desarrollo se ve el error completo; en producción, un mensaje genérico
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(a => a.Run(async ctx =>
    {
        ctx.Response.StatusCode = 500;
        await ctx.Response.WriteAsJsonAsync(new { error = "Error interno del servidor" });
    }));
}

// dotnet run -- --seed
if (args.Contains("--seed"))
{
    await DbSeeder.SeedAsync(app.Services);
    Console.WriteLine("Datos de prueba cargados correctamente.");
    return;
}

app.UseCors();              // antes de la autenticación
app.UseAuthentication();    // antes de la autorización
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### Migraciones: regla de oro

Cada vez que se cambia una entidad o el `DbContext`, hay que generar una migración:

```bash
dotnet ef migrations add NombreDelCambio
```

Comandos útiles:

```bash
dotnet ef migrations list                        # ver las migraciones
dotnet ef migrations has-pending-model-changes   # ¿falta generar alguna?
dotnet ef database update                        # aplicarlas sin usar el seeder
```

Reiniciar la base en desarrollo (solo con datos de prueba):

```bash
rm esquiu3.db
dotnet run -- --seed
```

---

## 6. Frontend paso a paso

Desde la carpeta `Esquiu3.Web` (la **copia**, no el repo original):

```bash
npm install
ng serve
```

La app queda en `http://localhost:4200`.

### Avisos de `npm install`

- **Scripts bloqueados** (`esbuild`, `lmdb`, `@parcel/watcher`, `msgpackr-extract`): son avisos. Si `ng serve` levanta, se ignoran. Si falla y nombra un paquete, aprobarlo:

  ```bash
  npm install-scripts ls
  npm install-scripts approve NOMBRE_DEL_PAQUETE
  ```

- **Vulnerabilidades**: el número total incluye herramientas de desarrollo que no llegan al navegador. Para ver las que afectan a lo que corre de verdad:

  ```bash
  npm audit --omit=dev
  ```

  Para arreglar lo que se pueda sin cambios mayores (nunca con `--force`, que puede subir versiones de Angular y romper el proyecto):

  ```bash
  npm audit fix
  npm audit --omit=dev
  ng serve
  ```

  Si algo se rompe, deshacer con:

  ```bash
  git checkout package.json package-lock.json
  npm install
  ```

### Cambios hechos en el frontend

**1. URL de la API**, en `src/environments/environment.ts`. Usar `localhost` y **no** `127.0.0.1`:

```typescript
backendUrl: 'http://localhost:5247/api/v1'
```

Confirmar el puerto en `Esquiu3.Api/Properties/launchSettings.json`.

**2. Interceptor sin CSRF.** Django exigía un header `X-CSRFToken`; esta API no lo usa. Buscar los restos:

```bash
grep -rniE "csrf|xsrf|django|8000" src
```

El interceptor quedó así. Conserva `withCredentials: true`, que es lo que hace que el navegador mande la cookie de sesión:

```typescript
import { HttpInterceptorFn } from '@angular/common/http';

export const credencialesInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req.clone({ withCredentials: true }));
};
```

**3. Mensaje de sesión expirada.** Django devolvía 403 cuando faltaba la sesión; .NET devuelve 401. En `formulario-reserva.ts`:

```typescript
if (e.status === 401 || e.status === 403) return 'Tenés que iniciar sesión para reservar.';
```

**4. Horarios ocupados en el formulario de reserva.**

- `models/cancha.ts`: interfaces `BloqueOcupado` y `Disponibilidad`.
- `services/cancha.ts`: método `disponibilidad(id, fecha)` que llama a `GET .../canchas/{id}/disponibilidad/?fecha=...`.
- `formulario-reserva.ts`: una señal `disponibilidad` que consulta el endpoint cuando cambian la cancha o la fecha (con `distinctUntilChanged`, `switchMap` y `catchError`).
- `formulario-reserva.html`: un bloque que lista los horarios ocupados del día.

---

## 7. Cómo ejecutarlo

Se necesitan dos terminales.

**Terminal 1 — API:**

```bash
cd Esquiu3.Api
dotnet run -- --seed     # solo la primera vez, o después de borrar la base
dotnet run
```

**Terminal 2 — Frontend:**

```bash
cd Esquiu3.Web
ng serve
```

Abrir `http://localhost:4200`.

> **Importante:** usar siempre `localhost`, nunca `127.0.0.1`. La sesión funciona con una cookie y el navegador trata a cada host como un sitio distinto. Si se mezclan, el login funciona pero el resto de las llamadas devuelve 401.

---

## 8. Usuarios de prueba

Contraseña de todos: `prueba1234`. El login es por email.

| Email | Rol |
|---|---|
| victor@gmail.com | Administrador |
| gadiel@gmail.com | Cliente |
| maribel@gmail.com | Cliente |
| agustin@gmail.com | Cliente |
| fabricio@gmail.com | Cliente |
| marcos@gmail.com | Cliente |

Los registros nuevos desde la aplicación entran siempre como **Cliente**.

---

## 9. Endpoints

Todos cuelgan de `/api/v1`.

| Método | Ruta | Acceso | Descripción |
|---|---|---|---|
| GET | `/canchas` | Público | Listado de canchas |
| GET | `/canchas/{id}` | Público | Detalle de una cancha |
| GET | `/canchas/{id}/disponibilidad?fecha=AAAA-MM-DD` | Público | Horarios ocupados de un día |
| POST | `/usuarios/registro` | Público | Alta de cliente |
| POST | `/usuarios/login` | Público | Inicio de sesión |
| POST | `/usuarios/logout` | Autenticado | Cierre de sesión |
| GET | `/usuarios/me` | Autenticado | Datos del usuario actual |
| GET | `/reservas` | Autenticado | Reservas propias (el administrador ve todas) |
| POST | `/reservas` | Autenticado | Crear una reserva |
| PATCH | `/reservas/{id}/cancelar` | Dueño o administrador | Cancelar una reserva |
| GET | `/reservas/pendientes` | Administrador | Reservas pendientes |
| PATCH | `/reservas/{id}/confirmar` | Administrador | Confirmar una reserva |

Ejemplo de cuerpo para `POST /reservas`:

```json
{
  "id_cancha": 1,
  "fecha": "2027-01-15",
  "hora_inicio": "20:00:00",
  "hora_fin": "21:00:00"
}
```

---

## 10. Reglas de negocio

- No se permiten reservas que se solapen en la misma cancha y fecha. Las reservas canceladas liberan el horario, y un turno que empieza justo cuando termina otro no se considera solapado.
- La hora de fin debe ser posterior a la de inicio.
- No se puede reservar en una fecha u horario que ya pasó (hora de Argentina).
- No se puede reservar ni confirmar en una cancha en mantenimiento.
- Las reservas nuevas quedan **pendientes** hasta que un administrador las confirma.
- Un cliente solo ve y cancela sus propias reservas. Las canceladas o finalizadas no se pueden cancelar de nuevo.
- Un servicio en segundo plano pasa a **finalizada** las reservas confirmadas cuyo horario ya terminó (se revisa cada 5 minutos).

---

## 11. Pruebas con Postman

Postman guarda las cookies por dominio. Configuración:

1. Crear una colección `Esquiu3` con la variable `host` = `http://localhost:5247` (tu puerto).
2. Usar siempre `{{host}}` y `http`, sin mezclar `localhost` con `127.0.0.1`.
3. Para los `POST` con cuerpo: pestaña **Body** → **raw** → **JSON**.
4. Las horas se escriben con segundos (`"20:00:00"`).

Ante un 401 inesperado, abrir la *Postman Console* y confirmar que el request lleva un header `Cookie: .AspNetCore.Identity.Application=...`.

**Autenticación (en orden):**

| # | Request | Esperado |
|---|---|---|
| 1 | `POST /usuarios/registro` | 201, rol Cliente |
| 2 | El mismo registro de nuevo | 400 con `email` |
| 3 | `POST /usuarios/login` con clave incorrecta | 400 con `non_field_errors` |
| 4 | `GET /usuarios/me` sin sesión | 401 |
| 5 | `POST /usuarios/login` correcto | 200 y cookie guardada |
| 6 | `GET /usuarios/me` | 200 con los datos |
| 7 | `POST /usuarios/logout` | 204 |
| 8 | `GET /usuarios/me` | 401 |

**Reservas (como cliente y como administrador):**

| Prueba | Esperado |
|---|---|
| Crear una reserva válida | 201, estado `pendiente` |
| Repetir la misma | 400, ya reservada |
| Horario que se pisa parcialmente | 400 |
| Horario justo a continuación | 201 |
| Fin anterior al inicio | 400 |
| Cancha inexistente | 400 con `id_cancha` |
| Cuerpo vacío | 400, un error por campo |
| Fecha pasada | 400, "ya pasó" |
| Cliente en `/reservas/pendientes` | 403 |
| Cancelar la reserva de otro usuario | 403 |
| Cancelar la propia, y de nuevo | 200 y después 400 |
| Reservar el mismo horario tras cancelar | 201 |
| Admin en `/reservas/pendientes` y `/confirmar` | 200 |
| Confirmar dos veces | 400 |

Cada endpoint con permisos se prueba con **tres perfiles**: sin sesión, cliente y administrador. Un error de permisos no rompe nada a la vista: el endpoint responde 200, pero con datos de más.

**Disponibilidad:**

| Prueba | Esperado |
|---|---|
| Fecha con reservas | 200, lista ordenada por hora |
| Fecha sin reservas | 200, `"ocupados": []` |
| Sin el parámetro `fecha` | 400 |
| Cancha inexistente | 404 |

Para poner una cancha en mantenimiento (no hay endpoint, se cambia en la base):

```sql
UPDATE Canchas SET Estado = 'mantenimiento' WHERE Id = 2;
UPDATE Canchas SET Estado = 'disponible' WHERE Id = 2;
```

---

## 12. Git y commits

Un solo repositorio en `ReservatiosSystem` (monorepo) con la API y el frontend en carpetas hermanas. El `.gitignore` de la raíz tiene que cubrir los dos stacks:

```gitignore
# .NET
bin/
obj/
*.db

# Angular
node_modules/
.angular/
dist/
```

Antes de cada commit, revisar que no se haya colado nada que no corresponde:

```bash
git status
git log --oneline
```

Tampoco debe haber una carpeta `.git` dentro de `Esquiu3.Web`: Git la trataría como un repositorio anidado y no versionaría su contenido.

Mensajes de commit sugeridos, uno por etapa:

```bash
git commit -m "Initial project setup"
git commit -m "Add courts module and database"
git commit -m "Add courts seeder"
git commit -m "Add users module with Identity"
git commit -m "Add reservations module"
git commit -m "Add full seeder and automatic reservation finalization"
git commit -m "Integrate Angular frontend with the C# backend"
git commit -m "Remove Django CSRF header logic from the HTTP interceptor"
git commit -m "Add court availability endpoint"
git commit -m "Show occupied time slots in the reservation form"
git commit -m "Add project README with setup instructions"
git commit -m "Reject reservations in the past using Argentina time"
```

Al escribir `C#` en un mensaje, entrecomillarlo: sin comillas, algunas terminales interpretan el `#` como el inicio de un comentario y cortan el mensaje.

---

## 13. Problemas comunes

| Síntoma | Causa | Solución |
|---|---|---|
| `NU1608`: Pomelo requiere EF Core 9 | Pomelo no tiene versión para EF Core 11 | Usar SQLite, o bajar todo el proyecto a .NET 9 |
| `PendingModelChangesWarning` | Se cambió el modelo sin generar migración | `dotnet ef migrations add NombreDelCambio` |
| `'Usuario' cannot be used as type parameter 'TUser'` | `Usuario` no hereda de `IdentityUser<int>` (o `Rol` de `IdentityRole<int>`) | Revisar las declaraciones de las clases y el `using Microsoft.AspNetCore.Identity;` |
| `Record type ... has validation metadata defined on property` | Se usó `[property: Required]` en un `record` | Poner el atributo sobre el parámetro: `[Required] string Email` |
| Login 200 pero todo lo demás da 401 | El cliente no manda la cookie: host mezclado (`localhost` / `127.0.0.1`), o falta `withCredentials: true` | Usar siempre `localhost` y conservar el interceptor |
| Error de CORS en el navegador | `UseCors()` después de la autenticación, u origen mal escrito | Orden: `UseCors` → `UseAuthentication` → `UseAuthorization`; origen exacto `http://localhost:4200` |
| Un cliente ve las reservas de todos | Falta el filtro `Where(r => r.UsuarioId == UsuarioId)` en `Listar` | Restaurar `if (!User.IsInRole(Admin)) q = q.Where(...)` |
| `POST /reservas` da 400 en `hora_inicio` | Se mandó `"20:00"` sin segundos | Mandar `"20:00:00"`, o agregar un converter en la API |
| `robocopy` falla en la terminal | En Git Bash interpreta `/E` como una ruta | Usar `cp -r` o el Explorador de Windows |
| `dotnet run -- --seed` no termina | Falta el `return;` o el bloque está después de `app.Run()` | Revisar `Program.cs` |
| El seeder no carga reservas nuevas | Ya había reservas y el seeder se salta | Borrar `esquiu3.db` y volver a sembrar |
| `no such table` | Migración sin aplicar | `dotnet run -- --seed` o `dotnet ef database update` |
| Los cambios del código no se reflejan | La API sigue corriendo con la versión anterior | Cortar con `Ctrl+C` y volver a correr `dotnet run` |

---

## 14. Equivalencias Django → .NET

| Django | ASP.NET Core |
|---|---|
| `models.py` | Entidades + `DbContext` de EF Core |
| `makemigrations` / `migrate` | `dotnet ef migrations add` / `database update` |
| Serializers de DRF | DTOs (`record`) + validación con atributos |
| `APIView` / ViewSets | Controllers |
| `AbstractUser` + `login(request, user)` | `IdentityUser<int>` + `SignInManager` (cookie) |
| `permissions.IsAuthenticated` | `[Authorize]` |
| `EsAdministrador` | `[Authorize(Roles = "Administrador")]` |
| `get_object_or_404` | `FindAsync` + `return NotFound()` |
| `Reserva.clean()` | Validaciones al inicio de `Crear` en el controller |
| `try/except` con "Error interno" | `UseExceptionHandler` |
| `python manage.py cargar_datos` | `dotnet run -- --seed` |
| `django-cors-headers` | `AddCors` / `UseCors` |
| `.env` con `python-dotenv` | `appsettings.json` o User Secrets |
| Token CSRF (`X-CSRFToken`) | No se usa; la cookie es `SameSite=Lax` |
| Django Admin (`/admin/`) | No existe equivalente |

---

## 15. Créditos

Proyecto académico original (Django, Django REST Framework, MySQL y Angular), desarrollado por un equipo del ISPC:
[Hacknet-ISPC/SharedSpaceManager](https://github.com/Hacknet-ISPC/SharedSpaceManager)

| Integrante |
|---|
| Victor Antonio Oviedo |
| Agustín Tanno |
| Marcos David Reinoso Cavoli |
| Maribel Riesgo |
| Gadiel Ezequiel Silva Monteabaro |
| Fabricio Andrés Cocconi Huenz |

Este repositorio conserva su frontend (adaptado) y reescribe el backend en ASP.NET Core como ejercicio de aprendizaje.