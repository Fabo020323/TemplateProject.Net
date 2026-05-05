# 🚀 QUICK START - Uso del Template

## ⚡ En 3 Pasos

### 1. Clonar y Configurar

```powershell
# Clonar el template
git clone https://github.com/tu-empresa/dotnet-clean-template.git MiProyecto
cd MiProyecto

# Ejecutar script de setup
.\setup-new-project.ps1 -ProjectName "MiApp" -CompanyNamespace "MiEmpresa"
```

### 2. Configurar Base de Datos

**Copiar archivos de configuración template:**

```powershell
# Si el script no los copió automáticamente
cd src/MiApp.WebApi
Copy-Item appsettings.template.json appsettings.json
Copy-Item appsettings.Development.template.json appsettings.Development.json
```

**Editar `src/MiApp.WebApi/appsettings.json`** con tus credenciales:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=miappdb;Username=postgres;Password=TU_PASSWORD"
  },
  "JwtSettings": {
    "SecretKey": "TuClaveSecretaMinimode32Caracteres!"
  },
  "SmtpSettings": {
    "Username": "tu-email@gmail.com",
    "Password": "tu-app-password"
  }
}
```

### 3. Crear Migración y Ejecutar

```powershell
# Crear migración
cd src/MiApp.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../MiApp.WebApi
dotnet ef database update --startup-project ../MiApp.WebApi

# Ejecutar proyecto
cd ../MiApp.WebApi
dotnet run
```

**Swagger:** `https://localhost:7000/swagger`

---

## 🔐 Usuario SuperAdmin por Defecto

**Email:** `superadmin@miapp.com`  
**Password:** `Admin123!`

---

## 📖 Documentación Completa

- [README del Template](TEMPLATE-README.md)
- [Arquitectura Detallada](docs/ARCHITECTURE.md)
- [Cómo Crear una Entidad](docs/HOW-TO-CREATE-ENTITY.md)

---

## 🛠️ Comandos Útiles

```powershell
# Limpiar bin/obj
Get-ChildItem -Recurse -Directory -Filter "bin" | Remove-Item -Recurse -Force
Get-ChildItem -Recurse -Directory -Filter "obj" | Remove-Item -Recurse -Force

# Restaurar dependencias
dotnet restore

# Compilar
dotnet build

# Crear migración
dotnet ef migrations add NombreMigracion --startup-project ../[ProjectName].WebApi

# Aplicar migraciones
dotnet ef database update --startup-project ../[ProjectName].WebApi

# Ejecutar
dotnet run --project src/[ProjectName].WebApi

# Ejecutar con hot reload
dotnet watch run --project src/[ProjectName].WebApi
```

---

## 🎨 Estructura que Obtendrás

```
MiApp/
├── src/
│   ├── MiApp.Domain/          # ✅ Lógica de negocio
│   │   ├── Entities/
│   │   │   └── User.cs        # ✅ Usuario incluido
│   │   ├── ValueObjects/
│   │   ├── Enums/
│   │   ├── Events/
│   │   └── Repositories/
│   ├── MiApp.Application/     # ✅ Casos de uso (CQRS)
│   │   ├── Features/
│   │   │   └── Users/         # ✅ Features de User incluidos
│   │   ├── Common/
│   │   │   └── Behaviors/     # ✅ 5 Behaviors configurados
│   │   └── DTOs/
│   ├── MiApp.Infrastructure/  # ✅ Implementaciones
│   │   ├── Persistence/
│   │   ├── Repositories/
│   │   └── Services/          # ✅ Email, JWT, Password
│   └── MiApp.WebApi/          # ✅ API REST
│       ├── Controllers/
│       │   └── UsersController.cs  # ✅ Endpoints de User
│       └── Program.cs
└── docs/                      # ✅ Documentación completa
```

---

## ✅ Lo que YA Funciona

- ✅ Registro de usuarios
- ✅ Login con JWT
- ✅ Gestión de roles
- ✅ Recuperación de contraseña
- ✅ Actualización de perfil
- ✅ Swagger con autenticación JWT
- ✅ Validaciones automáticas
- ✅ Logging estructurado
- ✅ Transacciones automáticas
- ✅ Domain Events

---

## 🎯 Siguiente Paso

**Crea tu primera entidad de negocio:**

Lee: [Cómo Crear una Nueva Entidad](docs/HOW-TO-CREATE-ENTITY.md)

---

**Template creado con ❤️ para acelerar desarrollo .NET**
