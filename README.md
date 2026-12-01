# Recicrea · EcoTransform SOA

Sistema web para registrar residuos reciclables, clasificarlos y simular cuántos productos útiles se pueden fabricar con ellos. Trabaja con tres líneas de material: **plástico** (PET, HDPE, PP), **caucho** (neumáticos fuera de uso) y **orgánicos** (compostaje).

Proyecto Integrador 2026. Esta versión corresponde al **primer bimestre**: inicio de sesión con roles, recuperación de cuenta por correo y los CRUD de proveedores, materias primas, clasificación y productos.

## Tecnologías y lenguajes

| Capa | Tecnología | Lenguaje |
| --- | --- | --- |
| Backend | ASP.NET Core 10 MVC | C# |
| Vistas | Razor + Bootstrap 5 + Bootstrap Icons | HTML, CSS, JavaScript |
| Acceso a datos | Entity Framework Core 10 (migraciones) | C# |
| Base de datos | SQL Server | T-SQL |
| Correo | SMTP (Gmail) con `System.Net.Mail` | C# |

## Arquitectura

Aplicación MVC en capas. Cada petición baja por estas capas:

```
Navegador
   │
   ▼
Presentación        Vistas Razor · Bootstrap 5 · wwwroot/css/site.css
   │
   ▼
Pipeline            HTTPS · cookie de sesión "Recicrea.Sesion" · [Authorize(Roles = ...)]
   │
   ▼
Controladores       Cuenta · Panel · Proveedores · MateriasPrimas · Clasificacion
                    Productos · Organizaciones · Usuarios
   │        └──────► CorreoService ──► Gmail SMTP (códigos de recuperación)
   ▼
Acceso a datos      EF Core · RecicreaContext · Migrations/
   │
   ▼
SQL Server          EcoTransformDB · 67 tablas en 13 esquemas
```

### Roles

| Código | Rol | Qué hace |
| --- | --- | --- |
| ADM | Administrador | Usuarios, organizaciones, materias primas; habilita productos |
| REC | Recepción | Proveedores y recepción de material |
| ING | Analista de procesos | Productos y reglas de clasificación |
| GES | Gestor ambiental/calidad | Valida productos y reglas |
| CLI | Cliente/aliado | Consulta productos habilitados |

### Seguridad

- Contraseñas guardadas con PBKDF2 (`PasswordHasher` de ASP.NET Core), nunca en texto plano.
- 5 intentos fallidos bloquean la cuenta 15 minutos.
- Sesión por cookie de 8 horas; con "Recuérdame" dura 30 días.
- Si el administrador bloquea a un usuario o le cambia el rol, su sesión se cierra en la siguiente petición.
- Recuperación de contraseña con un código de 6 dígitos por correo (guardado con SHA-256, vence en 15 minutos).

## Estructura del proyecto

```
Proyecto_Recicrea/
├── Controllers/     Lógica de cada pantalla
├── Models/          Entidades y view models
├── Views/           Vistas Razor
├── Data/            RecicreaContext (EF Core) y datos iniciales
├── Services/        CorreoService (envío de correos)
├── Migrations/      Migraciones de la base de datos
├── wwwroot/         CSS, JavaScript y librerías
└── Program.cs       Configuración y arranque
```

## Cómo ejecutarlo

**Requisitos:** .NET 10 SDK, SQL Server y Visual Studio 2022 (o `dotnet` CLI).

1. Clonar el repositorio y abrir `Proyecto_Recicrea.slnx`.
2. Si SQL Server no está en `localhost`, cambiar la cadena `Recicrea` en `appsettings.json`.
3. Ejecutar. Al arrancar, la app crea la base `EcoTransformDB`, sus tablas, los roles, las materias primas iniciales y las cuentas de prueba.

**Cuentas de prueba** (solo en desarrollo): `admin`, `recepcion`, `analista`, `gestor` y `cliente`, una por rol. Las contraseñas están en `appsettings.Development.json`, sección `Seed`.

**Correo (opcional):** para que la recuperación de contraseña envíe correos reales, guarda un Gmail y su contraseña de aplicación en los secretos de usuario (clic derecho en el proyecto → *Administrar secretos de usuario*):

```json
{
  "Smtp": {
    "Usuario": "correo-remitente@gmail.com",
    "Password": "contraseña-de-aplicación"
  }
}
```

Sin esos datos, en desarrollo el correo se muestra en la consola de la app.
