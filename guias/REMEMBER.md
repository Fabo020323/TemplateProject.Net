# 📝 RECORDATORIO: Funcionalidades de MinIO - Cuándo Usarlas

## 🎯 Funcionalidades Implementadas en MinIO Service

### 1. 📊 **GetFileMetadataAsync** - Obtener Metadata de Archivo

#### ¿Para qué sirve en DConceptos?

**Validación de entregables de proyecto:**
- Cuando un técnico sube un entregable (planos, renders, memoria descriptiva)
- Verificar que el archivo cumpla requisitos antes de mostrarlo al cliente
- Validar formato (PDF para documentos, JPG/PNG para renders)
- Mostrar la fecha de última modificación para control de versiones

**Gestión de evidencias fotográficas de obra:**
- Determinar el espacio que ocupan todas las fotos de un corte de pago
- Validar que las imágenes tengan calidad suficiente (resolución mínima)
- Obtener metadata EXIF (fecha/hora en que se tomó la foto) para verificar autenticidad

**Panel de administración:**
- Ver cuánto espacio de almacenamiento usa cada proyecto/obra
- Generar reportes de uso de MinIO
- Detectar archivos duplicados o archivos huérfanos

#### ⚡ Cuándo Usarla

```csharp
// ✅ USAR cuando necesitas:
- Validar tamaño antes de mostrar al usuario
- Verificar tipo de archivo en reportes
- Auditoría de almacenamiento
- Generar reportes de uso de espacio
- Mostrar información del archivo en la UI

// ❌ NO USAR para:
- Validación antes de subir (usa validación del IFormFile)
- Solo obtener el nombre del archivo
```

---

### 2. 🗜️ **CompressAndUploadImageAsync** - Comprimir Imagen Antes de Subir

#### ¿Para qué sirve en DConceptos?

**Obras de construcción con múltiples fotos:**
- Un técnico puede subir 50-100 fotos por actividad de obra
- Sin compresión: 50 fotos × 4 MB = **200 MB por actividad**
- Con compresión: 50 fotos × 200 KB = **10 MB** (ahorro del 95%)

**Velocidad en app móvil:**
- Los técnicos usan principalmente móviles desde obra
- Reducir tiempo de subida (conexión 4G puede ser limitada en zonas de construcción)
- Reducir consumo de datos móviles del técnico
- Mejorar experiencia de usuario (subidas más rápidas)

**Visualización rápida en listas:**
- Cuando el cliente revisa un corte de pago con 50 fotos
- Cargar miniaturas comprimidas es mucho más rápido
- Mejor experiencia en dispositivos con conexión lenta

**Costos de almacenamiento:**
- MinIO cobra por espacio usado
- Con compresión inteligente puedes ahorrar 70-90% de espacio
- Proyectos a largo plazo con muchas fotos = ahorro significativo

#### ⚡ Cuándo Usarla

```csharp
// ✅ USAR SIEMPRE para:
- Evidencias fotográficas de obra (múltiples fotos)
- Imágenes enviadas en chat de proyecto/obra
- Anexos de solicitudes del cliente (fotos de la propiedad)
- Cualquier imagen que no requiera calidad original 100%
- Previsualizaciones y gallerías

// ⚙️ CONFIGURACIÓN RECOMENDADA:
// Evidencias de obra:
maxSizeKB: 800, quality: 85

// Imágenes de chat:
maxSizeKB: 500, quality: 80

// Anexos de solicitudes:
maxSizeKB: 600, quality: 85

// ❌ NO USAR para:
- Planos técnicos (PDF) - NO son imágenes
- Documentos oficiales que requieren calidad original
- Videos (usa otro método)
```

---

### 3. 🖼️ **GenerateThumbnailAsync** - Generar Thumbnail de Imagen

#### ¿Para qué sirve en DConceptos?

**Chat de proyecto/obra:**
- Cuando usuarios envían imágenes en el chat
- Mostrar thumbnails en la lista de mensajes (vista previa rápida)
- Solo cargar imagen completa cuando el usuario hace clic
- Mejora drásticamente el rendimiento del chat con muchas imágenes

**Galería de evidencias de obra:**
- En la vista de actividades completadas
- Mostrar grid de thumbnails de todas las fotos de evidencia
- El cliente puede navegar rápidamente por 100+ fotos
- Solo abre la imagen completa al seleccionar

**Entregables de proyecto con imágenes:**
- Vista previa en tarjetas/cards del listado de entregables
- Thumbnail en notificaciones push ("Nuevo entregable subido: [thumbnail]")

**Anexos de solicitud:**
- Cuando clientes suben fotos de su propiedad actual
- Mostrar previsualizaciones pequeñas en el formulario
- Listar todas las fotos de la solicitud sin consumir ancho de banda

**Reportes de pago:**
- En PDFs de cortes de pago
- Incluir thumbnails de evidencias fotográficas (varias por página)
- PDF más liviano y manejable para enviar por email

#### ⚡ Cuándo Usarla

```csharp
// ✅ USAR SIEMPRE junto con CompressAndUploadImageAsync:
- Evidencias de obra (para la galería)
- Imágenes de chat (para la lista de mensajes)
- Entregables con imágenes (para el listado)
- Anexos de solicitudes (para vista previa)

// ⚙️ CONFIGURACIÓN RECOMENDADA:
// Para galerías de obra (grid):
thumbnailWidth: 200, thumbnailHeight: 200

// Para chat (lista de mensajes):
thumbnailWidth: 150, thumbnailHeight: 150

// Para listados de entregables:
thumbnailWidth: 300, thumbnailHeight: 300

// ❌ NO USAR para:
- Archivos PDF (no son imágenes)
- Videos (usa poster/frame)
- Imágenes muy pequeñas (< 100x100px)
```

---

## 🔄 FLUJO TÍPICO DE USO

### Ejemplo: Subir Evidencia de Obra

```csharp
// 1. COMPRIMIR Y SUBIR IMAGEN ORIGINAL
var (urlOriginal, tamaño) = await _minioService.CompressAndUploadImageAsync(
    folderPath: $"obras/{obraId}/evidencias",
    fileName: archivo.FileName,
    imageStream: stream,
    contentType: archivo.ContentType,
    maxSizeKB: 800,  // ⚙️ Configuración para evidencias
    quality: 85,
    cancellationToken
);

// 2. GENERAR THUMBNAIL PARA GALERÍA
stream.Position = 0; // ⚠️ IMPORTANTE: Resetear stream
var urlThumbnail = await _minioService.GenerateThumbnailAsync(
    folderPath: $"obras/{obraId}/evidencias",
    fileName: archivo.FileName,
    imageStream: stream,
    thumbnailWidth: 200,  // ⚙️ Para grid de galería
    thumbnailHeight: 200,
    cancellationToken
);

// 3. OBTENER METADATA PARA REGISTRO
var metadata = await _minioService.GetFileMetadataAsync(
    objectName: urlOriginal,
    cancellationToken
);

// 4. GUARDAR EN BASE DE DATOS
var evidencia = new AnexoActividad
{
    ActividadId = actividadId,
    UrlArchivo = urlOriginal,
    UrlThumbnail = urlThumbnail,
    TamañoBytes = metadata.Size,
    TipoArchivo = metadata.ContentType,
    FechaSubida = DateTime.UtcNow
};
```

---

## 📊 IMPACTO EN EL NEGOCIO

| Funcionalidad | Ahorro/Beneficio | Prioridad |
|--------------|------------------|-----------|
| **Comprimir** | **70-90%** ahorro en almacenamiento + subidas rápidas | **CRÍTICA** ⭐⭐⭐ |
| **Thumbnails** | **95%** carga más rápida en listas/galerías | **ALTA** ⭐⭐⭐ |
| **Metadata** | Control y auditoría de archivos | **MEDIA** ⭐⭐ |

---

## 🎯 CASOS DE USO POR MÓDULO

### 📦 Módulo: Obras
- ✅ `CompressAndUploadImageAsync` → Evidencias fotográficas
- ✅ `GenerateThumbnailAsync` → Galería de evidencias
- ✅ `GetFileMetadataAsync` → Validación antes de incluir en corte de pago

### 💬 Módulo: Chat
- ✅ `CompressAndUploadImageAsync` → Imágenes enviadas en mensajes
- ✅ `GenerateThumbnailAsync` → Lista de mensajes con previews
- ⚠️ `GetFileMetadataAsync` → Opcional (para mostrar tamaño del archivo)

### 📋 Módulo: Proyectos/Entregables
- ✅ `CompressAndUploadImageAsync` → Renders, collages
- ✅ `GenerateThumbnailAsync` → Listado de entregables
- ✅ `GetFileMetadataAsync` → Validación de entregables

### 📝 Módulo: Solicitudes
- ✅ `CompressAndUploadImageAsync` → Fotos de la propiedad actual
- ✅ `GenerateThumbnailAsync` → Vista previa en formulario
- ⚠️ `GetFileMetadataAsync` → Validación de tamaño

---

## ⚠️ RECORDATORIOS IMPORTANTES

### 1. Siempre Resetear el Stream
```csharp
// ❌ MAL - El segundo uso fallará
var url = await CompressAndUploadImageAsync(..., stream, ...);
var thumb = await GenerateThumbnailAsync(..., stream, ...); // ERROR

// ✅ BIEN - Resetear entre usos
var url = await CompressAndUploadImageAsync(..., stream, ...);
stream.Position = 0; // ⚠️ RESETEAR
var thumb = await GenerateThumbnailAsync(..., stream, ...);
```

### 2. Validar Antes de Procesar
```csharp
// ✅ Validar SIEMPRE antes de comprimir
if (!archivo.ContentType.StartsWith("image/"))
    return Error.Validation(...);

if (archivo.Length > 10 * 1024 * 1024) // 10 MB
    return Error.Validation(...);
```

### 3. Usar Ambas Funciones Juntas
```csharp
// ✅ PATRÓN RECOMENDADO para imágenes
// 1. Comprimir y subir original
var (url, size) = await CompressAndUploadImageAsync(...);

// 2. Generar thumbnail
stream.Position = 0;
var thumb = await GenerateThumbnailAsync(...);

// 3. Guardar ambas URLs en BD
```

---

**Última actualización:** 13 de Abril, 2026
**Recuerda:** Siempre usa compresión y thumbnails para imágenes en DConceptos
