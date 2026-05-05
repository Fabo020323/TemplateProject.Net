# 🏗️ Clean Architecture Template - .NET 9

Template base con **Clean Architecture**, **DDD**, **CQRS** y sistema de autenticación completo con gestión de usuarios.

## 🎯 ¿Qué es este proyecto?

Este es un **template reutilizable** que incluye toda la arquitectura base necesaria para comenzar un nuevo proyecto empresarial con las mejores prácticas de .NET.

## ✨ Características Incluidas

### 🏛️ Arquitectura

- ✅ **Clean Architecture** (4 capas: Domain, Application, Infrastructure, WebApi)
- ✅ **Domain-Driven Design (DDD)** con entidades ricas
- ✅ **CQRS** con MediatR (Commands y Queries separados)
- ✅ **Result Pattern** (Railway-Oriented Programming, sin excepciones en handlers)
- ✅ **Domain Events** para desacoplamiento

### 🔐 Seguridad y Autenticación

- ✅ **JWT Bearer Authentication** configurado
- ✅ Sistema completo de usuarios (registro, login, recuperación de contraseña)
- ✅ **4 Roles** predefinidos: SuperAdmin, Admin, Cliente, ProfesionalTecnico
- ✅ **Value Objects** para Email, NombreCompleto, PasswordHash
- ✅ Políticas de autorización configuradas

### 📦 Infraestructura

- ✅ **Entity Framework Core 9** con PostgreSQL
- ✅ **FluentValidation** integrado automáticamente
- ✅ **AutoMapper** configurado
- ✅ **Serilog** para logging estructurado
- ✅ **5 Behaviors de MediatR** (Logging, Validation, Performance, Caching, Transaction)

### 📧 Servicios Base

- ✅ **EmailService** (SMTP configurado)
- ✅ **JwtTokenGenerator** (generación de tokens)
- ✅ **PasswordHasher** (hashing seguro con BCrypt)
- ✅ **DateTimeProvider** (para testing)

### 🛠️ DevOps

- ✅ **Swagger/OpenAPI** con soporte JWT
- ✅ **Dockerfile** multi-stage
- ✅ **GitHub Actions** workflows (CI/CD)
- ✅ **.editorconfig** para consistencia de código

## 🚀 Uso Rápido

### Opción 1: Usando el script PowerShell (Recomendado)

```powershell
# 1. Clonar el template
git clone https://github.com/tu-empresa/dotnet-clean-template.git MiNuevoProyecto
cd MiNuevoProyecto

# 2. Ejecutar el script de setup
.\setup-new-project.ps1 -ProjectName "MiApp" -CompanyNamespace "MiEmpresa"

# 3. Seguir las instrucciones en pantalla
```

### Opción 2: Manual

```powershell
# 1. Clonar el repositorio
git clone https://github.com/tu-empresa/dotnet-clean-template.git MiNuevoProyecto
cd MiNuevoProyecto

# 2. Eliminar historial Git del template
Remove-Item -Path ".git" -Recurse -Force
git init

# 3. Renombrar manualmente todos los archivos y contenido
# (Buscar y reemplazar "DConceptos_APK" por "TuProyecto")

# 4. Limpiar bin/obj
Get-ChildItem -Recurse -Directory -Filter "bin" | Remove-Item -Recurse -Force
Get-ChildItem -Recurse -Directory -Filter "obj" | Remove-Item -Recurse -Force

# 5. Eliminar migraciones viejas
Remove-Item "src/TuProyecto.Infrastructure/Migrations/*" -Force

# 6. Crear primera migración
cd src/TuProyecto.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../TuProyecto.WebApi
dotnet ef database update --startup-project ../TuProyecto.WebApi
```

## 📋 Parámetros del Script

### Obligatorios

| Parámetro      | Descripción                                           | Ejemplo   |
| -------------- | ----------------------------------------------------- | --------- |
| `-ProjectName` | Nombre del nuevo proyecto (solo letras, números y \_) | `"MiApp"` |

### Opcionales

| Parámetro           | Descripción                         | Valor por defecto | Ejemplo           |
| ------------------- | ----------------------------------- | ----------------- | ----------------- |
| `-CompanyNamespace` | Namespace de la empresa             | `"MiEmpresa"`     | `"Acme"`          |
| `-DatabaseName`     | Nombre de la base de datos          | `"miappdb"`       | `"producciondb"`  |
| `-KeepGitHistory`   | Mantener historial Git del template | `$false`          | `-KeepGitHistory` |
| `-Verbose`          | Mostrar logs detallados             | `$false`          | `-Verbose`        |

### Ejemplos de uso

```powershell
# Básico
.\setup-new-project.ps1 -ProjectName "TiendaOnline"

# Con namespace personalizado
.\setup-new-project.ps1 -ProjectName "CRM" -CompanyNamespace "Acme"

# Con base de datos específica
.\setup-new-project.ps1 -ProjectName "InventoryApp" -DatabaseName "inventory_prod"

# Con logs detallados
.\setup-new-project.ps1 -ProjectName "BlogApi" -Verbose

# Manteniendo historial Git
.\setup-new-project.ps1 -ProjectName "AdminPanel" -KeepGitHistory
```

## 🎨 Lo que el Script Hace Automáticamente

1. ✅ Valida el entorno y parámetros
2. ✅ Gestiona el repositorio Git (elimina o mantiene historial)
3. ✅ Renombra carpetas y archivos (DConceptos_APK → TuProyecto)
4. ✅ Actualiza contenido de archivos (.cs, .csproj, .json, etc.)
5. ✅ Limpia entidades de negocio del template (mantiene User)
6. ✅ Elimina migraciones antiguas
7. ✅ Limpia carpetas temporales (bin/obj)
8. ✅ Actualiza ApplicationDbContext (elimina DbSets)
9. ✅ Actualiza DependencyInjection (elimina registros de repositorios)
10. ✅ Crea README.md del nuevo proyecto
11. ✅ Restaura dependencias NuGet

## 📦 Lo que se Mantiene del Template

### ✅ Sistema de Usuarios Completo

- **Entidad User** con Value Objects (Email, NombreCompleto, PasswordHash)
- **4 Roles**: SuperAdmin, Admin, Cliente, ProfesionalTecnico
- **Features de Application**:
  - Register (CreateUser)
  - Login (AuthenticateUser)
  - ForgotPassword (RequestPasswordReset, ResetPassword)
  - GetUserProfile
  - UpdateUserProfile
- **UserController** con todos los endpoints
- **JWT Authentication** configurado
- **Password Hashing** con BCrypt

### ✅ Infraestructura Base

- ApplicationDbContext con auditoría automática
- Domain Events Publisher
- 5 Behaviors de MediatR (orden correcto)
- EmailService, JwtTokenGenerator, PasswordHasher
- Configuraciones de EF Core para User
- Swagger con JWT Bearer

### ✅ Domain Base

- BaseEntity (Id, CreatedAt, UpdatedAt, DomainEvents)
- ValueObject base class
- IDomainEvent interface
- Excepciones de dominio (DomainException, BusinessRuleViolationException, InvalidValueException)

## 🗑️ Lo que se Elimina del Template

- ❌ Entidades de negocio específicas (RequestQuote, Project, PriceConfiguration)
- ❌ Events de negocio
- ❌ Repositorios de negocio
- ❌ Features de Application relacionadas
- ❌ DTOs específicos
- ❌ Configuraciones EF de entidades de negocio
- ❌ Controladores de negocio
- ❌ Contratos de API específicos
- ❌ Migraciones antiguas

## 🏁 Después de Ejecutar el Script

### 1️⃣ Configurar Conexión a Base de Datos

Edita `src/TuProyecto.WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=tubd;Username=postgres;Password=tupassword"
  }
}
```

### 2️⃣ Crear Primera Migración

```powershell
cd src/TuProyecto.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../TuProyecto.WebApi
dotnet ef database update --startup-project ../TuProyecto.WebApi
```

### 3️⃣ Ejecutar el Proyecto

```powershell
cd src/TuProyecto.WebApi
dotnet run
```

Accede a: **https://localhost:7000/swagger**

### 4️⃣ Probar Autenticación

**Usuario SuperAdmin por defecto:**

- Email: `superadmin@tuproyecto.com`
- Password: `Admin123!`

Endpoints de prueba:

- `POST /api/users/login` - Autenticación
- `GET /api/users/profile` - Obtener perfil (requiere JWT)

## 📚 Documentación Adicional

Después de crear tu proyecto, consulta:

- [Arquitectura Detallada](docs/ARCHITECTURE.md)
- [Cómo Crear una Nueva Entidad](docs/HOW-TO-CREATE-ENTITY.md)
- [Guía de Behaviors](docs/BEHAVIORS.md)
- [Patrones y Convenciones](docs/PATTERNS.md)

## 🛠️ Stack Tecnológico Incluido

| Tecnología            | Versión | Propósito           |
| --------------------- | ------- | ------------------- |
| .NET                  | 9.0     | Framework base      |
| ASP.NET Core          | 9.0     | WebAPI              |
| Entity Framework Core | 9.0     | ORM                 |
| Npgsql                | 9.0     | Provider PostgreSQL |
| MediatR               | 12.2.0  | CQRS                |
| FluentValidation      | 11.9.0  | Validaciones        |
| AutoMapper            | 12.0.1  | Mapeos              |
| BCrypt.Net-Next       | 4.0.3   | Password hashing    |
| Serilog               | -       | Logging             |
| Swagger/OpenAPI       | -       | Documentación API   |

## 🔐 Seguridad

### Vulnerabilidades Conocidas y Mitigaciones

El template incluye documentación sobre vulnerabilidades conocidas en:

- **AutoMapper 12.0.1** (GHSA-rvv3-g6hj-g44x) - Ver mitigaciones en Application.csproj
- **SixLabors.ImageSharp 3.1.12** - Ver mitigaciones en Infrastructure.csproj

## 🤝 Contribuir al Template

Si deseas mejorar este template:

1. Fork el repositorio
2. Crea una branch: `git checkout -b feature/nueva-caracteristica`
3. Commit cambios: `git commit -m 'Add: nueva característica'`
4. Push a la branch: `git push origin feature/nueva-caracteristica`
5. Abre un Pull Request

## 📝 Changelog del Template

### v1.0.0 (Mayo 2026)

- ✅ Estructura inicial de Clean Architecture
- ✅ Sistema completo de usuarios y autenticación
- ✅ Script de setup automatizado
- ✅ Documentación completa
- ✅ 5 Behaviors de MediatR
- ✅ Result Pattern implementado
- ✅ Domain Events

## ❓ FAQ

**¿Puedo usar este template para proyectos comerciales?**  
Sí, el template es de libre uso.

**¿Debo mantener el sistema de usuarios?**  
El sistema de usuarios está diseñado para ser base. Puedes extenderlo o modificarlo según necesites, pero se recomienda mantenerlo.

**¿Puedo cambiar PostgreSQL por SQL Server?**  
Sí, solo cambia el provider NuGet de Npgsql a Microsoft.EntityFrameworkCore.SqlServer y actualiza la cadena de conexión.

**¿El script funciona en Linux/Mac?**  
El script actual es PowerShell para Windows. Para Linux/Mac, usa Bash o adapta el script.

**¿Cómo actualizo el template si hay nuevas versiones?**  
Puedes hacer pull del repositorio template y fusionar los cambios manualmente, o volver a ejecutar el script en un nuevo directorio.

## 📞 Soporte

Para preguntas o problemas:

- 📧 Email: tu-email@empresa.com
- 🐛 Issues: https://github.com/tu-empresa/dotnet-clean-template/issues
- 📖 Wiki: https://github.com/tu-empresa/dotnet-clean-template/wiki

---

**Creado con ❤️ para acelerar el desarrollo .NET empresarial**
