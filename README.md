# Backend — Docentes API (.NET 10) · Semana 7

API REST en **.NET 10** con autenticación por cookies y CRUD de usuarios y docentes.

## Estructura

```
backend/
├── src/
│   ├── Semana7Api.Api/            # Controllers, Program.cs, middleware
│   ├── Semana7Api.Application/    # DTOs, interfaces
│   ├── Semana7Api.Domain/         # Entidades
│   └── Semana7Api.Infrastructure/ # EF Core, repositorios, servicios
├── tests/
│   └── Semana7Api.Tests/          # Pruebas unitarias
├── Semana7Api.slnx
└── Semana7Api.http                # Colección de requests HTTP
```

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server en `localhost:1433` con base de datos `semana7`

## Configuración

Archivo: `src/Semana7Api.Api/appsettings.json`

| Clave | Descripción |
|---|---|
| `ConnectionStrings:DefaultConnection` | Cadena de conexión a SQL Server |
| `Cors:AllowedOrigin` | Origen permitido del cliente (`http://localhost:4200`) |
| `CookieSettings:Secure` | `false` en desarrollo HTTP; `true` en producción con HTTPS |

## Ejecutar

```bash
cd backend
dotnet restore
dotnet run --project src/Semana7Api.Api
```

La API queda en `http://localhost:5121`.

Las migraciones y seeders se aplican automáticamente al iniciar.

## Credenciales de prueba

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `Admin123!` | Administrador |
| `maria.garcia` | `Maria2024!` | Usuario |
| `carlos.lopez` | `Carlos2024!` | Usuario |
| `ana.rodriguez` | `Ana2024!` | Administrador |
| `juan.perez` | `Juan2024!` | Usuario |

## Endpoints principales

| Método | Ruta | Descripción | Auth |
|---|---|---|---|
| POST | `/api/auth/login` | Iniciar sesión | No |
| POST | `/api/auth/logout` | Cerrar sesión | Cookie |
| GET | `/api/auth/status` | Estado de sesión | No |
| GET | `/api/usuarios` | Listar usuarios | Cookie |
| POST | `/api/usuarios` | Crear usuario | Admin |
| PUT | `/api/usuarios/{id}` | Actualizar | Admin |
| DELETE | `/api/usuarios/{id}` | Eliminar | Admin |

## Seguridad

- Cookie de sesión `LoginSession` (HttpOnly, SameSite=Strict, Secure configurable)
- Protección CSRF con token en header `X-XSRF-TOKEN`
- Contraseñas hasheadas con BCrypt

También puede probar la API con `Semana7Api.http` (REST Client en VS Code).
