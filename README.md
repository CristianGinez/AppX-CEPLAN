# AppX — Sistema de Autenticación CEPLAN

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019+-CC2927?logo=microsoftsqlserver)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-0078D7?logo=dotnet)

Sistema de autenticación institucional desarrollado para **CEPLAN / PCM** (Centro Nacional de Planeamiento Estratégico — Presidencia del Consejo de Ministros), implementado como aplicación web ASP.NET Core MVC con autenticación por sesión, bloqueo automático de cuentas y notificaciones por correo electrónico.

---

## Características implementadas

- ✅ Login con tipo de documento (DNI / CE) y contraseña
- ✅ Bloqueo temporal de cuenta tras 5 intentos fallidos (15 min)
- ✅ Contador de fallos (CVF) con barra de progreso visual en el login
- ✅ Pantalla de cuenta bloqueada con cuenta regresiva MM:SS
- ✅ Notificación por correo electrónico en acceso exitoso (N1)
- ✅ Notificación por correo en bloqueo de cuenta con hora de desbloqueo (N2)
- ✅ Gestión de sesión con timeout de inactividad (20 min)
- ✅ Modal de advertencia de sesión con countdown de 49 seg
- ✅ Extensión de sesión vía AJAX sin recargar la página
- ✅ Página de perfil con datos personales e institucionales
- ✅ Historial de los últimos 10 intentos de acceso
- ✅ Recuperación de contraseña por correo con token seguro
- ✅ Confirmación de registro por correo electrónico
- ✅ Validación PIDE / RENIEC (badge informativo)
- ✅ Diseño responsive (mobile-first) con Bootstrap 5
- ✅ Identidad visual institucional CEPLAN (rojo #9B1C1C + azul #003366)

---

## Prerrequisitos

| Herramienta | Versión mínima |
|---|---|
| .NET SDK | 10.0 |
| SQL Server | 2019 (o SQL Server Express) |
| Visual Studio / VS Code | Cualquier versión reciente |
| EF Core CLI | `dotnet tool install --global dotnet-ef` |

---

## Instalación y puesta en marcha

### 1. Clonar el repositorio

```bash
git clone <url-del-repositorio>
cd AppX
```

### 2. Configurar appsettings.json

Copie el archivo de ejemplo y complete los valores reales:

```bash
cp appsettings.Example.json appsettings.json
```

Edite `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AppXDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "EmailSettings": {
    "Host": "smtp.tuservidor.com",
    "Port": 587,
    "Username": "correo@dominio.gob.pe",
    "Password": "tu-password-smtp"
  }
}
```

### 3. Aplicar migraciones y crear la base de datos

```bash
dotnet ef database update
```

Esto crea todas las tablas y siembra los datos iniciales (entidad + usuario administrador).

### 4. Ejecutar la aplicación

```bash
dotnet run
```

Abrir el navegador en `https://localhost:7XXX` (el puerto se muestra en la consola).

---

## Credenciales de prueba

| Campo | Valor |
|---|---|
| Tipo de documento | DNI |
| Número de documento | `46844596` |
| Contraseña | `Admin2024!` |
| Rol | Administrador |
| Usuario | July Camila Mendoza Quispe |

---

## Arquitectura del proyecto

```
Presentación (Views + Controllers)
        │
        ▼
   Servicios (Services/)
   IAuthService · IProfileService · IEmailService
        │
        ▼
  Repositorios (Data/Repositories/)
  IUsuarioRepository → UsuarioRepository
        │
        ▼
   Base de datos (AppDbContext → SQL Server)
   Tablas: Usuarios · Entidades · LoginAttempts · AccountLocks · SesionesLog
```

### Estructura de carpetas

```
AppX/
├── Controllers/         # AccountController, ProfileController
├── Data/
│   ├── Repositories/    # IUsuarioRepository, UsuarioRepository
│   └── AppDbContext.cs
├── Filters/             # SessionAuthorizeAttribute
├── Middleware/          # SessionMiddleware
├── Migrations/          # EF Core migrations
├── Models/
│   ├── Entities/        # Usuario, Entidad, LoginAttempt, AccountLock, SesionLog, Enums
│   ├── ViewModels/      # LoginViewModel, ProfileViewModel, etc.
│   └── AuthResult.cs
├── Services/            # AuthService, ProfileService, EmailService
├── Views/
│   ├── Account/         # Login, Blocked, LoginHistory, ForgotPassword, etc.
│   ├── Profile/         # Index, Edit, ChangePassword
│   └── Shared/          # _Layout.cshtml
└── wwwroot/
    ├── css/site.css
    └── js/login.js · session.js
```

---

## Decisiones técnicas

| Decisión | Justificación |
|---|---|
| **BCrypt** para hash de contraseñas | Resistente a ataques de fuerza bruta; factor de coste ajustable |
| **CVF almacenado en BD** (no en sesión) | Persiste entre sesiones y dispositivos; no puede ser eludido borrando cookies |
| **Repository pattern** | Desacopla la lógica de negocio del ORM; facilita pruebas unitarias |
| **MailKit** para correos | Soporte nativo para StartTLS/OAuth; más robusto que SmtpClient de .NET |
| **Autenticación por sesión** (no ASP.NET Identity) | Cumple con los requisitos específicos del HU-TEST institucional |
| **AccountLock en tabla separada** | Auditable, consultable por historial, no mezcla estado con la entidad Usuario |
| **Middleware de sesión** | Expiración server-side independiente de la lógica del cliente |

---

## Configuración adicional

- **Timeout de sesión**: `AppSettings:SessionTimeoutMinutes` (default: 20 min)
- **Intentos antes del bloqueo**: `AppSettings:MaxLoginAttempts` (default: 5)
- **Duración del bloqueo**: `AppSettings:LockoutMinutes` (default: 15 min)
- **Advertencia previa al cierre**: `AppSettings:SessionWarningSeconds` (default: 49 seg)
