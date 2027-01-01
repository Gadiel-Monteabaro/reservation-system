# Esquiú 3 — Sistema de reservas de canchas de fútbol (versión .NET)

Sistema web para reservar canchas de fútbol 8 y fútbol 11 del complejo Esquiú 3 (Córdoba). Los clientes consultan horarios ocupados, reservan y cancelan turnos. Los administradores confirman las reservas pendientes.

Esta es una **migración a ASP.NET Core** del proyecto académico original, hecha con fines de práctica. El frontend en Angular se reutilizó y se adaptó para trabajar con la nueva API.

## Tecnologías

**Backend**

- .NET 11 y ASP.NET Core (controllers)
- Entity Framework Core 11 con SQLite
- ASP.NET Core Identity (sesión con cookie, roles)

**Frontend**

- Angular 22 y TypeScript
- Bootstrap 5.3

## Estructura

```
ReservatiosSystem/
├── Esquiu3.sln
├── Esquiu3.Api/     API REST en .NET
└── Esquiu3.Web/     Frontend en Angular
```

## Requisitos

- .NET SDK 11
- Node.js (versión LTS) y Angular CLI (`npm install -g @angular/cli`)

## Cómo ejecutarlo

Se necesitan dos terminales.

### 1. API

```bash
cd Esquiu3.Api
dotnet run -- --seed    # crea la base SQLite y carga los datos de prueba
dotnet run              # levanta la API
```

La API queda en `http://localhost:5247`.

El parámetro `--seed` es idempotente: se puede ejecutar varias veces sin duplicar datos. Para empezar de cero, borrá el archivo `esquiu3.db` y volvé a ejecutarlo.

### 2. Frontend

```bash
cd Esquiu3.Web
npm install
ng serve
```

La aplicación queda en `http://localhost:4200`. La URL de la API se configura en `src/environments/environment.ts`.

> **Importante:** usar siempre `localhost` y no `127.0.0.1`. La sesión funciona con una cookie, y el navegador trata a cada host como un sitio distinto.

## Usuarios de prueba

Todos usan la contraseña `prueba1234`. El login es por email.

| Email              | Rol           |
| ------------------ | ------------- |
| victor@gmail.com   | Administrador |
| gadiel@gmail.com   | Cliente       |
| maribel@gmail.com  | Cliente       |
| agustin@gmail.com  | Cliente       |
| fabricio@gmail.com | Cliente       |
| marcos@gmail.com   | Cliente       |

## Endpoints principales

Todos cuelgan de `/api/v1`.

| Método | Ruta                                            | Acceso                | Descripción                                  |
| ------ | ----------------------------------------------- | --------------------- | -------------------------------------------- |
| GET    | `/canchas`                                      | Público               | Listado de canchas                           |
| GET    | `/canchas/{id}`                                 | Público               | Detalle de una cancha                        |
| GET    | `/canchas/{id}/disponibilidad?fecha=AAAA-MM-DD` | Público               | Horarios ocupados de un día                  |
| POST   | `/usuarios/registro`                            | Público               | Alta de cliente                              |
| POST   | `/usuarios/login`                               | Público               | Inicio de sesión                             |
| POST   | `/usuarios/logout`                              | Autenticado           | Cierre de sesión                             |
| GET    | `/usuarios/me`                                  | Autenticado           | Datos del usuario actual                     |
| GET    | `/reservas`                                     | Autenticado           | Reservas propias (el administrador ve todas) |
| POST   | `/reservas`                                     | Autenticado           | Crear una reserva                            |
| PATCH  | `/reservas/{id}/cancelar`                       | Dueño o administrador | Cancelar una reserva                         |
| GET    | `/reservas/pendientes`                          | Administrador         | Reservas pendientes                          |
| PATCH  | `/reservas/{id}/confirmar`                      | Administrador         | Confirmar una reserva                        |

## Reglas de negocio

- No se permiten reservas que se solapen en la misma cancha y fecha. Las reservas canceladas liberan el horario.
- No se puede reservar una cancha en mantenimiento.
- Las reservas nuevas quedan **pendientes** hasta que un administrador las confirma.
- Un cliente solo puede cancelar sus propias reservas. Las canceladas o finalizadas no se pueden cancelar de nuevo.
- Un servicio en segundo plano pasa a **finalizada** las reservas confirmadas cuyo horario ya terminó (se revisa cada 5 minutos, con hora de Argentina).

## Decisiones de diseño

- **Sesión con cookie en lugar de JWT**, igual que el proyecto original. Identity maneja el login y los roles.
- **JSON en `snake_case`** para mantener el contrato que ya usaba el frontend.
- **Base SQLite** para no depender de instalar un servidor. Cambiar de motor solo requiere otro proveedor de EF Core.

## Proyecto original

La versión académica usaba Django, Django REST Framework y MySQL, y fue desarrollada por un equipo del ISPC: [Hacknet-ISPC/SharedSpaceManager](https://github.com/Hacknet-ISPC/SharedSpaceManager). Este repositorio conserva su frontend y reescribe el backend.
