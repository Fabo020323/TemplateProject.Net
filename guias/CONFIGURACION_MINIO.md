# Configuración de MinIO para DConceptos

## 📋 Resumen

Este documento detalla la implementación completa del servicio de almacenamiento de archivos usando MinIO en el proyecto DConceptos_APK.

---

## 🏗️ Arquitectura Implementada

### **Patrón de diseño: Service Layer**

Se creó un servicio de aplicación (`IFileManagementService`) que encapsula toda la lógica de gestión de archivos, separando responsabilidades y manteniendo los handlers limpios.

**Capas involucradas:**

- **Application**: Interfaces y lógica de negocio (`IFileManagementService`, `FileManagementService`)
- **Infrastructure**: Implementación técnica (`IMinioService`, `MinioService`)
- **WebApi**: Controladores que consumen los servicios

---

## 📦 Servicios Implementados

### 1. **IMinioService** (Infrastructure)

Servicio de bajo nivel que interactúa directamente con el SDK de MinIO.

**Responsabilidades:**

- Subir archivos al bucket
- Descargar archivos
- Eliminar archivos
- Generar URLs presignadas
- Gestionar buckets

**Ubicación:** `Infrastructure/Services/MinioService.cs`

### 2. **IFileManagementService** (Application)

Servicio de alto nivel con lógica de negocio.

**Responsabilidades:**

- Subir y reemplazar archivos automáticamente
- Generar nombres únicos con categoría y timestamp
- Generar URLs presignadas con manejo de errores
- Eliminar archivos de forma segura

**Ubicación:** `Application/Services/FileManagementService.cs`

---

## 🔧 Configuración

### **appsettings.json**

#### Opción 1: MinIO Local (Desarrollo)

```json
"MinioOptions": {
  "AccessKey": "minioadmin",
  "SecretKey": "minioadmin",
  "Bucket": "dconceptos",
  "Endpoint": "localhost",
  "Port": 9000,
  "UseSSL": false,
  "Region": ""
}
```

#### Opción 2: MinIO Remoto (Producción)

```json
"MinioOptions": {
  "AccessKey": "TU_ACCESS_KEY",
  "SecretKey": "TU_SECRET_KEY",
  "Bucket": "nombre-bucket",
  "Endpoint": "minio.tudominio.com",
  "Port": 443,
  "UseSSL": true,
  "Region": "us-east-1"
}
```

#### Opción 3: MinIO Play (Pruebas públicas)

```json
"MinioOptions": {
  "AccessKey": "Q3AM3UQ867SPQQA43P2F",
  "SecretKey": "zuf+tfteSlswRu7BJ86wekitnifILbZam1KYY3TG",
  "Bucket": "dconceptos-test",
  "Endpoint": "play.min.io",
  "Port": 9000,
  "UseSSL": true,
  "Region": ""
}
```

---

## 🚀 Instalación de MinIO Local (Desarrollo)

### **Windows**

```powershell
# 1. Crear carpeta para MinIO
New-Item -Path "C:\minio" -ItemType Directory -Force

# 2. Descargar MinIO (Windows 64-bit)
Invoke-WebRequest -Uri "https://dl.min.io/server/minio/release/windows-amd64/minio.exe" -OutFile "C:\minio\minio.exe"

# 3. Crear carpeta de datos
New-Item -Path "C:\minio\data" -ItemType Directory -Force

# 4. Ejecutar MinIO
cd C:\minio
.\minio.exe server .\data --console-address ":9001"
```

**Credenciales por defecto:**

- Usuario: `minioadmin`
- Contraseña: `minioadmin`
- API: http://localhost:9000
- Consola Web: http://localhost:9001

### **Docker (Alternativa más sencilla)**

```powershell
docker run -d `
  -p 9000:9000 `
  -p 9001:9001 `
  --name minio `
  -e "MINIO_ROOT_USER=minioadmin" `
  -e "MINIO_ROOT_PASSWORD=minioadmin" `
  minio/minio server /data --console-address ":9001"
```

---

## 💻 Uso en Handlers

### **Ejemplo 1: Subir Avatar de Usuario**

```csharp
public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand, Result<UpdateUserProfileDto>>
{
    private readonly IFileManagementService _fileManagementService;

    public async Task<Result<UpdateUserProfileDto>> Handle(
        UpdateUserProfileCommand request,
        CancellationToken cancellationToken)
    {
        // Subir avatar (simple y limpio)
        if (request.AvatarStream != null)
        {
            var objectName = await _fileManagementService.UploadAndReplaceAsync(
                fileStream: request.AvatarStream,
                fileName: request.AvatarFileName,
                contentType: request.AvatarContentType,
                category: "avatar",
                entityId: request.UserId,
                previousObjectName: user.AvatarUrl, // Elimina automáticamente el anterior
                cancellationToken: cancellationToken);

            user.UpdateAvatar(objectName); // Guardar solo el objectName en BD
        }

        await _context.SaveChangesAsync(cancellationToken);

        // Generar URL presignada para retornar al cliente
        var avatarUrl = await _fileManagementService.GetPresignedUrlAsync(
            user.AvatarUrl,
            expiryInDays: 7,
            cancellationToken);

        return Result<UpdateUserProfileDto>.Success(new UpdateUserProfileDto
        {
            AvatarUrl = avatarUrl // URL completa para el cliente
        });
    }
}
```

### **Ejemplo 2: Obtener Usuario con Avatar**

```csharp
public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, Result<UserDetailDto>>
{
    private readonly IFileManagementService _fileManagementService;

    public async Task<Result<UserDetailDto>> Handle(
        GetUserByIdQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(request.UserId, cancellationToken);
        var userDto = _mapper.Map<UserDetailDto>(user);

        // Generar URL presignada si tiene avatar
        var avatarUrl = await _fileManagementService.GetPresignedUrlAsync(
            user.AvatarUrl, // ObjectName desde BD
            expiryInDays: 7,
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(avatarUrl))
        {
            userDto = userDto with { AvatarUrl = avatarUrl };
        }

        return Result<UserDetailDto>.Success(userDto);
    }
}
```

### **Ejemplo 3: Subir Foto de Proyecto**

```csharp
// En CreateProjectHandler
var projectImageObjectName = await _fileManagementService.UploadAndReplaceAsync(
    fileStream: request.ImageStream,
    fileName: request.ImageFileName,
    contentType: request.ImageContentType,
    category: "project",
    entityId: Guid.NewGuid(),
    previousObjectName: null,
    cancellationToken: cancellationToken);

project.SetImage(projectImageObjectName); // Guardar en BD
```

---

## 📊 Flujo de Datos

### **Subida de archivo:**

1. Cliente envía archivo → Handler
2. Handler llama `FileManagementService.UploadAndReplaceAsync()`
3. Genera nombre único: `categoria_entityId_timestamp.ext`
4. Llama `MinioService.UploadFileAsync()`
5. Retorna `objectName` (ej: `avatar_123_20240410120000.jpg`)
6. Handler guarda `objectName` en BD

### **Consulta de archivo:**

1. Handler obtiene `objectName` de BD
2. Llama `FileManagementService.GetPresignedUrlAsync()`
3. Genera URL presignada válida por 7 días
4. Retorna URL completa al cliente
5. Cliente puede acceder directamente a la imagen

### **Eliminación:**

- Al actualizar avatar, el anterior se elimina automáticamente
- `FileManagementService` maneja errores sin bloquear el flujo

---

## 🗄️ Estructura de Almacenamiento

### **Base de Datos (PostgreSQL)**

```sql
-- Tabla Users
CREATE TABLE users (
    id UUID PRIMARY KEY,
    nombre_completo VARCHAR(255),
    avatar_url VARCHAR(500), -- Solo guarda: avatar_123_20240410120000.jpg
    ...
);
```

### **MinIO Bucket**

```
dconceptos/
├── avatar_123_20240410120000.jpg
├── avatar_456_20240410120530.png
├── project_789_20240410121045.jpg
└── chat_999_20240410121530.webp
```

**Buena práctica:** No se usan carpetas, todos los archivos están en el root del bucket con nombres únicos.

---

## 🔒 Seguridad

### **URLs Presignadas**

- Expiración: 7 días por defecto
- Solo lectura (GET)
- No exponen credenciales
- Se regeneran en cada consulta

### **Validaciones Implementadas**

- ✅ Tamaño máximo: 10MB imágenes, 100MB videos
- ✅ Tipos permitidos: jpg, png, webp, gif, mp4, webm
- ✅ Sanitización de nombres (elimina caracteres peligrosos)
- ✅ Nombres únicos (evita colisiones)

---

## 🐛 Troubleshooting

### **Error: "Intento de acceso a un socket no permitido"**

**Causa:** Permisos de Windows/Firewall bloqueando conexiones SSL desde .NET

**Soluciones:**

1. Ejecutar VS Code como Administrador
2. Agregar regla de firewall:

```powershell
New-NetFirewallRule `
    -DisplayName "MinIO HTTPS" `
    -Direction Outbound `
    -Protocol TCP `
    -RemotePort 443 `
    -Action Allow `
    -Program "C:\Program Files\dotnet\dotnet.exe"
```

3. Usar MinIO local sin SSL (desarrollo)
4. Desactivar temporalmente el antivirus/firewall para probar

### **Error: "The specified executable is not a valid application"**

**Causa:** Versión de MinIO incorrecta para tu arquitectura

**Solución:**

```powershell
# Verificar arquitectura
$env:PROCESSOR_ARCHITECTURE  # Debe ser AMD64

# Asegurar descargar versión correcta
Invoke-WebRequest -Uri "https://dl.min.io/server/minio/release/windows-amd64/minio.exe" -OutFile "C:\minio\minio.exe"
```

### **Verificar conectividad**

```powershell
# Test básico de red
Test-NetConnection -ComputerName tu-endpoint.com -Port 443

# Si TcpTestSucceeded: True → Red OK, problema es de código/permisos
# Si TcpTestSucceeded: False → Firewall/red bloqueando
```

---

## ✅ Resumen de Archivos Creados/Modificados

### **Nuevos archivos:**

1. `Application/Common/Interfaces/IFileManagementService.cs`
2. `Application/Services/FileManagementService.cs`
3. `Infrastructure/Services/MinioService.cs`

### **Archivos modificados:**

1. `Application/DependencyInjection.cs` - Registró `IFileManagementService`
2. `Application/Features/Users/Commands/UpdateUserProfile/UpdateUserProfileHandler.cs`
3. `Application/Features/Users/Queries/GetById/GetByIdQueryHandler.cs`
4. `Application/Features/Users/Commands/CreateUser/CreateUserCommandHandler.cs`
5. `Application/Mappings/MappingProfile.cs` - Mapeo de AvatarUrl

### **Configuración:**

1. `WebApi/appsettings.json` - Sección `MinioOptions`
2. `Infrastructure/DependencyInjection.cs` - Registró `IMinioService`

---

## 🎯 Próximos Pasos

1. **Producción:** Configurar servidor MinIO remoto con SSL
2. **Optimización:** Implementar caché de URLs presignadas
3. **Seguridad:** Agregar límite de rate-limiting para uploads
4. **Monitoreo:** Logging de uso de almacenamiento
5. **Backup:** Configurar replicación de buckets

---

## 📚 Referencias

- [MinIO Documentación Oficial](https://min.io/docs/minio/linux/index.html)
- [MinIO .NET SDK](https://github.com/minio/minio-dotnet)
- [Clean Architecture - File Storage](https://docs.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/common-web-application-architectures)

---

**Última actualización:** 10 de abril de 2026

**Autor:** Equipo DConceptos

**Estado:** ✅ Implementación completada y probada
