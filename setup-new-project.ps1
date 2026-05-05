# ============================================================================
# 🏗️ SCRIPT DE SETUP PARA NUEVO PROYECTO - CLEAN ARCHITECTURE TEMPLATE
# ============================================================================
# Autor: Sistema automatizado
# Versión: 1.0
# Descripción: Transforma este template en un nuevo proyecto con Clean Architecture
# ============================================================================

param(
    [Parameter(Mandatory=$true)]
    [string]$ProjectName,
    
    [Parameter(Mandatory=$false)]
    [string]$CompanyNamespace = "MiEmpresa",
    
    [Parameter(Mandatory=$false)]
    [string]$DatabaseName = "",
    
    [Parameter(Mandatory=$false)]
    [switch]$KeepGitHistory = $false,
    
    [Parameter(Mandatory=$false)]
    [switch]$Verbose = $false
)

# Configuración
$ErrorActionPreference = "Stop"
$oldProjectName = "DConceptos_APK"
$oldCompanyName = "Medialityc"

if ([string]::IsNullOrWhiteSpace($DatabaseName)) {
    $DatabaseName = "$($ProjectName.ToLower())db"
}

# Funciones auxiliares
function Write-Step {
    param([string]$Message)
    Write-Host "`n✅ $Message" -ForegroundColor Green
}

function Write-Info {
    param([string]$Message)
    if ($Verbose) {
        Write-Host "   ℹ️  $Message" -ForegroundColor Cyan
    }
}

function Write-Warning-Custom {
    param([string]$Message)
    Write-Host "   ⚠️  $Message" -ForegroundColor Yellow
}

function Write-Error-Custom {
    param([string]$Message)
    Write-Host "   ❌ $Message" -ForegroundColor Red
}

# Banner
Clear-Host
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Magenta
Write-Host "   🏗️  GENERADOR DE PROYECTO - CLEAN ARCHITECTURE TEMPLATE" -ForegroundColor Magenta
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Magenta
Write-Host ""
Write-Host "   📦 Nuevo Proyecto: $ProjectName" -ForegroundColor White
Write-Host "   🏢 Namespace:      $CompanyNamespace" -ForegroundColor White
Write-Host "   💾 Base de Datos:  $DatabaseName" -ForegroundColor White
Write-Host ""
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Magenta
Write-Host ""

# Confirmación
$confirmation = Read-Host "¿Deseas continuar? (S/N)"
if ($confirmation -ne 'S' -and $confirmation -ne 's') {
    Write-Host "`n❌ Operación cancelada por el usuario." -ForegroundColor Red
    exit
}

try {
    # ========================================================================
    # PASO 1: Validaciones
    # ========================================================================
    Write-Step "PASO 1: Validando entorno..."
    
    # Validar que estamos en el directorio correcto
    if (-not (Test-Path "src/$oldProjectName.Domain")) {
        throw "❌ No se encontró la estructura del proyecto template. Asegúrate de ejecutar este script desde la raíz del template."
    }
    
    # Validar nombre del proyecto
    if ($ProjectName -match '[^a-zA-Z0-9_]') {
        throw "❌ El nombre del proyecto solo puede contener letras, números y guiones bajos."
    }
    
    Write-Info "Validaciones completadas"

    # ========================================================================
    # PASO 2: Backup de configuración Git (opcional)
    # ========================================================================
    Write-Step "PASO 2: Gestionando Git..."
    
    if (-not $KeepGitHistory) {
        if (Test-Path ".git") {
            Write-Info "Eliminando historial de Git del template..."
            Remove-Item -Path ".git" -Recurse -Force
            Write-Info "✓ Historial de Git eliminado"
        }
        
        # Inicializar nuevo repositorio
        Write-Info "Inicializando nuevo repositorio Git..."
        git init
        Write-Info "✓ Nuevo repositorio Git inicializado"
    } else {
        Write-Warning-Custom "Se mantendrá el historial de Git existente"
    }

    # ========================================================================
    # PASO 3: Renombrar carpetas y archivos
    # ========================================================================
    Write-Step "PASO 3: Renombrando estructura de carpetas..."
    
    # Obtener todas las carpetas y archivos que contienen el nombre antiguo
    $itemsToRename = Get-ChildItem -Recurse -Force | 
        Where-Object { $_.Name -like "*$oldProjectName*" } |
        Sort-Object -Property FullName -Descending # Ordenar descendente para renombrar desde lo más profundo
    
    $renamedCount = 0
    foreach ($item in $itemsToRename) {
        $newName = $item.Name.Replace($oldProjectName, $ProjectName)
        $newPath = Join-Path $item.Directory $newName
        
        if ($item.FullName -ne $newPath) {
            Write-Info "Renombrando: $($item.Name) → $newName"
            Rename-Item -Path $item.FullName -NewName $newName -Force
            $renamedCount++
        }
    }
    
    Write-Info "✓ $renamedCount elementos renombrados"

    # ========================================================================
    # PASO 4: Actualizar contenido de archivos
    # ========================================================================
    Write-Step "PASO 4: Actualizando contenido de archivos..."
    
    # Copiar archivos template de appsettings
    $webApiPath = "src/$ProjectName.WebApi"
    if (Test-Path "$webApiPath/appsettings.template.json") {
        Copy-Item "$webApiPath/appsettings.template.json" "$webApiPath/appsettings.json" -Force
        Write-Info "✓ Creado: appsettings.json desde template"
    }
    if (Test-Path "$webApiPath/appsettings.Development.template.json") {
        Copy-Item "$webApiPath/appsettings.Development.template.json" "$webApiPath/appsettings.Development.json" -Force
        Write-Info "✓ Creado: appsettings.Development.json desde template"
    }
    
    # Archivos a procesar
    $fileExtensions = @("*.cs", "*.csproj", "*.sln", "*.json", "*.md", "*.txt", "*.yml", "*.yaml", "Dockerfile")
    $filesToUpdate = @()
    
    foreach ($ext in $fileExtensions) {
        $filesToUpdate += Get-ChildItem -Path "." -Filter $ext -Recurse -File -Force |
            Where-Object { $_.FullName -notlike "*\bin\*" -and $_.FullName -notlike "*\obj\*" -and $_.FullName -notlike "*\.git\*" }
    }
    
    $updatedFilesCount = 0
    foreach ($file in $filesToUpdate) {
        try {
            $content = Get-Content -Path $file.FullName -Raw -Encoding UTF8
            $originalContent = $content
            
            # Reemplazar nombre del proyecto
            $content = $content -replace $oldProjectName, $ProjectName
            
            # Reemplazar namespace de la empresa (solo si no es el proyecto)
            if ($CompanyNamespace -ne $oldCompanyName) {
                $content = $content -replace $oldCompanyName, $CompanyNamespace
            }
            
            # Reemplazar nombre de base de datos en appsettings
            if ($file.Name -like "appsettings*.json") {
                $content = $content -replace "dconceptosdb", $DatabaseName
            }
            
            # Solo escribir si hubo cambios
            if ($content -ne $originalContent) {
                Set-Content -Path $file.FullName -Value $content -Encoding UTF8 -NoNewline
                Write-Info "✓ Actualizado: $($file.FullName.Replace($PWD.Path, '.'))"
                $updatedFilesCount++
            }
        }
        catch {
            Write-Warning-Custom "No se pudo actualizar: $($file.Name) - $_"
        }
    }
    
    Write-Info "✓ $updatedFilesCount archivos actualizados"

    # ========================================================================
    # PASO 5: Limpiar entidades de negocio del template
    # ========================================================================
    Write-Step "PASO 5: Limpiando entidades de negocio del template..."
    
    $entitiesToRemove = @("RequestQuote", "Project", "PriceConfiguration")
    $removedItemsCount = 0
    
    foreach ($entity in $entitiesToRemove) {
        # Eliminar entidad del Domain
        $entityFile = "src/$ProjectName.Domain/Entities/$entity.cs"
        if (Test-Path $entityFile) {
            Remove-Item $entityFile -Force
            Write-Info "✓ Eliminado: $entityFile"
            $removedItemsCount++
        }
        
        # Eliminar eventos del Domain
        $eventsFolder = "src/$ProjectName.Domain/Events/$entity"
        if (Test-Path $eventsFolder) {
            Remove-Item $eventsFolder -Recurse -Force
            Write-Info "✓ Eliminado: $eventsFolder"
            $removedItemsCount++
        }
        
        # Eliminar repositorio del Domain
        $repoInterface = "src/$ProjectName.Domain/Repositories/I${entity}Repository.cs"
        if (Test-Path $repoInterface) {
            Remove-Item $repoInterface -Force
            Write-Info "✓ Eliminado: $repoInterface"
            $removedItemsCount++
        }
        
        # Eliminar features de Application
        $featuresFolder = "src/$ProjectName.Application/Features/${entity}s"
        if (Test-Path $featuresFolder) {
            Remove-Item $featuresFolder -Recurse -Force
            Write-Info "✓ Eliminado: $featuresFolder"
            $removedItemsCount++
        }
        
        # Eliminar DTOs relacionados
        $dtos = Get-ChildItem "src/$ProjectName.Application/DTOs/*$entity*.cs" -ErrorAction SilentlyContinue
        foreach ($dto in $dtos) {
            Remove-Item $dto.FullName -Force
            Write-Info "✓ Eliminado: $($dto.FullName)"
            $removedItemsCount++
        }
        
        # Eliminar configuración EF de Infrastructure
        $entityConfig = "src/$ProjectName.Infrastructure/Persistence/Configurations/${entity}Configuration.cs"
        if (Test-Path $entityConfig) {
            Remove-Item $entityConfig -Force
            Write-Info "✓ Eliminado: $entityConfig"
            $removedItemsCount++
        }
        
        # Eliminar repositorio de Infrastructure
        $repoImpl = "src/$ProjectName.Infrastructure/Repositories/${entity}Repository.cs"
        if (Test-Path $repoImpl) {
            Remove-Item $repoImpl -Force
            Write-Info "✓ Eliminado: $repoImpl"
            $removedItemsCount++
        }
        
        # Eliminar controlador
        $controller = "src/$ProjectName.WebApi/Controllers/${entity}sController.cs"
        if (Test-Path $controller) {
            Remove-Item $controller -Force
            Write-Info "✓ Eliminado: $controller"
            $removedItemsCount++
        }
        
        # Eliminar contratos
        $contractsFolder = "src/$ProjectName.WebApi/Contracts/${entity}s"
        if (Test-Path $contractsFolder) {
            Remove-Item $contractsFolder -Recurse -Force
            Write-Info "✓ Eliminado: $contractsFolder"
            $removedItemsCount++
        }
    }
    
    Write-Info "✓ $removedItemsCount elementos de negocio eliminados"

    # ========================================================================
    # PASO 6: Limpiar migraciones
    # ========================================================================
    Write-Step "PASO 6: Limpiando migraciones de Entity Framework..."
    
    $migrationsFolder = "src/$ProjectName.Infrastructure/Migrations"
    if (Test-Path $migrationsFolder) {
        $migrations = Get-ChildItem $migrationsFolder -File
        foreach ($migration in $migrations) {
            Remove-Item $migration.FullName -Force
            Write-Info "✓ Eliminado: $($migration.Name)"
        }
        Write-Info "✓ Todas las migraciones eliminadas"
    }

    # ========================================================================
    # PASO 7: Limpiar carpetas temporales
    # ========================================================================
    Write-Step "PASO 7: Limpiando archivos temporales (bin/obj)..."
    
    $tempFolders = Get-ChildItem -Path "src" -Recurse -Directory -Force |
        Where-Object { $_.Name -eq "bin" -or $_.Name -eq "obj" }
    
    foreach ($folder in $tempFolders) {
        Remove-Item $folder.FullName -Recurse -Force
        Write-Info "✓ Eliminado: $($folder.FullName.Replace($PWD.Path, '.'))"
    }

    # ========================================================================
    # PASO 8: Actualizar ApplicationDbContext
    # ========================================================================
    Write-Step "PASO 8: Actualizando ApplicationDbContext..."
    
    $dbContextFile = "src/$ProjectName.Infrastructure/Persistence/ApplicationDbContext.cs"
    if (Test-Path $dbContextFile) {
        $dbContextContent = Get-Content $dbContextFile -Raw
        
        # Eliminar DbSets de entidades removidas
        $dbContextContent = $dbContextContent -replace '\s*public DbSet<RequestQuote> RequestQuotes.*\r?\n', ''
        $dbContextContent = $dbContextContent -replace '\s*public DbSet<Project> Projects.*\r?\n', ''
        $dbContextContent = $dbContextContent -replace '\s*public DbSet<PriceConfiguration> PriceConfigurations.*\r?\n', ''
        
        Set-Content -Path $dbContextFile -Value $dbContextContent -Encoding UTF8 -NoNewline
        Write-Info "✓ ApplicationDbContext actualizado (DbSets removidos)"
    }

    # ========================================================================
    # PASO 9: Actualizar DependencyInjection de Infrastructure
    # ========================================================================
    Write-Step "PASO 9: Actualizando DependencyInjection de Infrastructure..."
    
    $diFile = "src/$ProjectName.Infrastructure/DependencyIngection.cs"
    if (Test-Path $diFile) {
        $diContent = Get-Content $diFile -Raw
        
        # Eliminar registros de repositorios removidos
        $diContent = $diContent -replace '\s*services\.AddScoped<IRequestQuoteRepository.*\r?\n', ''
        $diContent = $diContent -replace '\s*services\.AddScoped<IProjectRepository.*\r?\n', ''
        $diContent = $diContent -replace '\s*services\.AddScoped<IPriceConfigurationRepository.*\r?\n', ''
        
        Set-Content -Path $diFile -Value $diContent -Encoding UTF8 -NoNewline
        Write-Info "✓ DependencyInjection actualizado"
    }

    # ========================================================================
    # PASO 10: Crear README del nuevo proyecto
    # ========================================================================
    Write-Step "PASO 10: Creando README del nuevo proyecto..."
    
    $readmeContent = @"
# 🚀 $ProjectName

Proyecto creado con Clean Architecture Template basado en .NET 9.

## 📋 Descripción

[Agrega aquí la descripción de tu proyecto]

## 🏗️ Arquitectura

Este proyecto sigue los principios de **Clean Architecture** con:

- ✅ **Domain-Driven Design (DDD)**
- ✅ **CQRS** con MediatR
- ✅ **Result Pattern** (Railway-Oriented Programming)
- ✅ **FluentValidation** para validaciones
- ✅ **Entity Framework Core 9** con PostgreSQL
- ✅ **JWT Authentication** con roles
- ✅ **Domain Events** para desacoplamiento
- ✅ **AutoMapper** para mapeos
- ✅ **Serilog** para logging estructurado

### 📁 Estructura de Capas

``````
src/
├── $ProjectName.Domain/          # Lógica de negocio pura
├── $ProjectName.Application/     # Casos de uso (CQRS)
├── $ProjectName.Infrastructure/  # Implementaciones (EF Core, Email, etc.)
└── $ProjectName.WebApi/          # API REST (Controllers)
``````

## 🚀 Primeros Pasos

### 1️⃣ Requisitos Previos

- .NET 9 SDK
- PostgreSQL 15+
- Docker (opcional)

### 2️⃣ Configuración

> ℹ️ **Nota:** Los archivos ``appsettings.json`` y ``appsettings.Development.json`` 
> ya fueron copiados desde los templates con valores de ejemplo.

1. Actualiza la cadena de conexión en ``appsettings.json``:
``````json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=$DatabaseName;Username=postgres;Password=tu_password"
}
``````

2. Configura SMTP si usarás emails:
``````json
"SmtpSettings": {
  "Host": "smtp.gmail.com",
  "Port": "587",
  "Username": "tu_email@gmail.com",
  "Password": "tu_password_de_aplicacion"
}
``````

### 3️⃣ Crear la primera migración

``````powershell
cd src/$ProjectName.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../$ProjectName.WebApi
dotnet ef database update --startup-project ../$ProjectName.WebApi
``````

### 4️⃣ Ejecutar el proyecto

``````powershell
cd src/$ProjectName.WebApi
dotnet run
``````

La API estará disponible en: ``https://localhost:7000``  
Swagger UI: ``https://localhost:7000/swagger``

## 👤 Sistema de Usuarios Incluido

El template incluye un sistema completo de usuarios con:

- ✅ Registro de usuarios
- ✅ Login con JWT
- ✅ Roles (SuperAdmin, Admin, Cliente, ProfesionalTecnico)
- ✅ Recuperación de contraseña
- ✅ Gestión de perfil

### Usuario SuperAdmin por defecto

**Email:** ``superadmin@$($ProjectName.ToLower()).com``  
**Password:** ``Admin123!``

## 📚 Documentación Adicional

- [Arquitectura detallada](docs/ARCHITECTURE.md)
- [Cómo crear una nueva entidad](docs/HOW-TO-CREATE-ENTITY.md)
- [Behaviors de MediatR](docs/BEHAVIORS.md)

## 🛠️ Stack Tecnológico

- .NET 9.0
- ASP.NET Core WebAPI
- Entity Framework Core 9
- PostgreSQL
- MediatR 12.2.0
- FluentValidation 11.9.0
- AutoMapper 12.0.1
- Serilog
- Swagger/OpenAPI

## 📝 Licencia

[Especifica tu licencia aquí]

---

**Generado por Clean Architecture Template** 🏗️
"@

    Set-Content -Path "README.md" -Value $readmeContent -Encoding UTF8
    Write-Info "✓ README.md creado"

    # ========================================================================
    # PASO 11: Restaurar dependencias
    # ========================================================================
    Write-Step "PASO 11: Restaurando dependencias NuGet..."
    
    $solutionFile = Get-ChildItem -Filter "*.sln" | Select-Object -First 1
    if ($solutionFile) {
        Write-Info "Ejecutando: dotnet restore $($solutionFile.Name)"
        dotnet restore $solutionFile.FullName
    }

    # ========================================================================
    # RESUMEN FINAL
    # ========================================================================
    Write-Host "`n"
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Green
    Write-Host "   ✅ PROYECTO CREADO EXITOSAMENTE" -ForegroundColor Green
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Green
    Write-Host ""
    Write-Host "   📦 Proyecto:       $ProjectName" -ForegroundColor White
    Write-Host "   🏢 Namespace:      $CompanyNamespace" -ForegroundColor White
    Write-Host "   💾 Base de Datos:  $DatabaseName" -ForegroundColor White
    Write-Host ""
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Green
    Write-Host ""
    Write-Host "📝 PRÓXIMOS PASOS:" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "   1️⃣  Configurar cadena de conexión en appsettings.json" -ForegroundColor Cyan
    Write-Host "      → ConnectionStrings:DefaultConnection" -ForegroundColor Gray
    Write-Host ""
    Write-Host "   2️⃣  Crear la migración inicial:" -ForegroundColor Cyan
    Write-Host "      cd src/$ProjectName.Infrastructure" -ForegroundColor Gray
    Write-Host "      dotnet ef migrations add InitialCreate --startup-project ../$ProjectName.WebApi" -ForegroundColor Gray
    Write-Host "      dotnet ef database update --startup-project ../$ProjectName.WebApi" -ForegroundColor Gray
    Write-Host ""
    Write-Host "   3️⃣  Ejecutar el proyecto:" -ForegroundColor Cyan
    Write-Host "      cd src/$ProjectName.WebApi" -ForegroundColor Gray
    Write-Host "      dotnet run" -ForegroundColor Gray
    Write-Host ""
    Write-Host "   4️⃣  Acceder a Swagger:" -ForegroundColor Cyan
    Write-Host "      https://localhost:7000/swagger" -ForegroundColor Gray
    Write-Host ""
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Green
    Write-Host ""
    Write-Host "💡 TIP: Lee el archivo README.md para más información" -ForegroundColor Magenta
    Write-Host ""

}
catch {
    Write-Host "`n"
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Red
    Write-Host "   ❌ ERROR DURANTE LA CREACIÓN DEL PROYECTO" -ForegroundColor Red
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Red
    Write-Host ""
    Write-Error-Custom $_.Exception.Message
    Write-Host ""
    Write-Host "   Stack Trace:" -ForegroundColor Yellow
    Write-Host $_.ScriptStackTrace -ForegroundColor Gray
    Write-Host ""
    exit 1
}
