# DCONCEPTOS APK - BACKEND API

## CORTE #1 (SPRINTS 1-3) - FUNCIONALIDADES

> **NOTA:** Este documento presenta todas las funcionalidades de la API implementadas hasta el Sprint 3. Está orientado al equipo de frontend para integración.

---

## MÓDULO 1: AUTENTICACIÓN

### 1. REGISTRO DE USUARIOS

**Endpoint:** `POST /api/auth/register`

- Registro público de nuevos usuarios
- Validación de email único
- Contraseña segura (mínimo 8 caracteres, mayúscula, minúscula, número)
- **Retorna:** RegisterResponseDto (UserId, Token, Email, CompleteName, Role, CreatedAt, ExpiresAt)
- **Acceso:** Público (AllowAnonymous)

### 2. LOGIN

**Endpoint:** `POST /api/auth/login`

- Autenticación con email y contraseña
- Validación de usuario activo
- **Retorna:** LoginResponseDto (Token, UserId, Email, CompleteName, Role, ExpiresAt)
- **Acceso:** Público (AllowAnonymous)

### 3. SOLICITAR RECUPERACIÓN DE CONTRASEÑA

**Endpoint:** `POST /api/auth/forgot-password`

- Solicita token de recuperación por email
- Genera token de 6 dígitos válido por 15 minutos
- Envía email con token
- **Retorna:** Siempre 200 OK (seguridad)
- **Acceso:** Público (AllowAnonymous)

### 4. RESETEAR CONTRASEÑA

**Endpoint:** `POST /api/auth/reset-password`

- Confirma reseteo con token recibido por email
- Valida token (no expirado, no usado)
- Establece nueva contraseña
- **Retorna:** Confirmación de éxito
- **Acceso:** Público (AllowAnonymous)

---

## MÓDULO 2: GESTIÓN DE USUARIOS

### 5. CREAR USUARIO

**Endpoint:** `POST /api/users`

- Creación administrativa de usuarios
- Puede asignar cualquier rol
- **Retorna:** UserDetailDto
- **Acceso:** Autenticado + Rol (SuperAdmin o Admin)

### 6. OBTENER USUARIO POR ID

**Endpoint:** `GET /api/users/{id}`

- Consulta detalles completos de un usuario
- **Retorna:** UserDetailDto (Id, nombre, email, rol, teléfono, avatar, estado, fechas)
- **Acceso:** Autenticado + Rol (SuperAdmin o Admin)

### 7. CAMBIAR CONTRASEÑA

**Endpoint:** `PATCH /api/users/change-password`

- Cambio de contraseña conociendo la actual
- Requiere contraseña actual para validación
- **Retorna:** Confirmación de éxito
- **Acceso:** Público (AllowAnonymous)

### 8. ACTUALIZAR PERFIL

**Endpoint:** `PATCH /api/users/profile`

- Usuario actualiza sus datos (nombre, teléfono, avatar)
- Integración con Minio para avatares
- Avatar: máximo 10MB (jpeg, png, webp, gif)
- **Retorna:** UpdateUserProfileDto
- **Acceso:** Autenticado

---

## MÓDULO 3: GESTIÓN DE SOLICITUDES DE COTIZACIÓN

> **NOTA:** Cuando una solicitud es **APROBADA**, se crea automáticamente un Proyecto en el sistema. Ver MÓDULO 4 para más detalles.

### 9. CREAR SOLICITUD DE COTIZACIÓN

**Endpoint:** `POST /api/requestquotes`

- Cliente crea solicitud para proyecto arquitectónico
- Cálculo automático de precio
- Genera número de referencia único (DC-YYYY-XXXXXXXX)
- Estado inicial: "Pendiente"
- Envía notificación por email
- **Retorna:** Solicitud creada con precio
- **Acceso:** Autenticado

**Campos requeridos:**

- Topic, Place, Local, Space, Ubication
- SpecialityToBeHireds (al menos 1)
- ProjectPhases (al menos 1)
- ArchitecturalStyle
- ReferenceImage (opcional)

### 10. OBTENER SOLICITUDES POR CLIENTE

**Endpoint:** `GET /api/requestquotes/client/{clientId}`

- Consulta historial de solicitudes de un cliente
- Incluye información de cliente y técnico
- Ordenadas por fecha (más recientes primero)
- **Retorna:** Lista de RequestQuoteDto
- **Acceso:** Autenticado

### 11. OBTENER SOLICITUDES POR TÉCNICO

**Endpoint:** `GET /api/requestquotes/technician/{technicianId}`

- Consulta solicitudes asignadas a un técnico
- Incluye información de cliente y técnico
- Ordenadas por fecha (más recientes primero)
- **Retorna:** Lista de RequestQuoteDto
- **Acceso:** Autenticado

### 12. ACTUALIZAR ESTADO DE SOLICITUD

**Endpoint:** `PATCH /api/requestquotes/{id}/state`

- Cambia estado según flujo de trabajo
- **Transiciones válidas:**
  - Pendiente → EnRevision
  - EnRevision → Aprobada
  - Cualquiera → Rechazada (requiere razón)
- Publica eventos de dominio
- **Retorna:** Confirmación
- **Acceso:** Autenticado

### 13. ASIGNAR TÉCNICO

**Endpoint:** `POST /api/requestquotes/{referenceNumber}/assign-technician`

- Administrador asigna técnico profesional
- Validaciones: técnico activo, rol correcto, estado válido
- Envía notificaciones por email
- **Retorna:** Confirmación de asignación
- **Acceso:** Autenticado

### 14. ACTUALIZAR SOLICITUD

**Endpoint:** `PATCH /api/requestquotes/{id}/request-quote`

- Actualiza detalles de una solicitud
- Campos: Topic, Price, Place, Local, Space, Ubication, etc.
- **Retorna:** Confirmación
- **Acceso:** Autenticado

---

## ESTADOS DE SOLICITUDES DE COTIZACIÓN

| Estado          | Descripción                                                  |
| --------------- | ------------------------------------------------------------ |
| **PENDIENTE**   | Estado inicial tras la creación                              |
| **EN REVISIÓN** | Asignado a un técnico para revisión                          |
| **APROBADA**    | Aprobada por el técnico. Se crea automáticamente un Proyecto |
| **RECHAZADA**   | Rechazada con razón especificada                             |

---

## MÓDULO 4: GESTIÓN DE PROYECTOS

### 15. CREACIÓN AUTOMÁTICA DE PROYECTO

- Cuando una solicitud de cotización es **APROBADA** (estado = Aprobada)
- Se crea automáticamente un Proyecto con los datos de la solicitud
- Estado inicial del proyecto: "Activo"
- Se genera número de referencia único para el proyecto
- Se notifica al cliente por email sobre la creación del proyecto

### 16. OBTENER PROYECTO POR ID

**Endpoint:** `GET /api/projects/{projectId}`

- Consulta detalles completos de un proyecto
- Incluye fases asignadas, información del cliente y técnico
- **Retorna:** ProjectDto
- **Acceso:** Autenticado

### 17. LISTAR PROYECTOS CON FILTROS

**Endpoint:** `GET /api/projects`

- Lista paginada de proyectos con filtros opcionales
- **Filtros disponibles:**
  - `page`: Número de página (default: 1)
  - `pageSize`: Elementos por página (default: 10, máx: 100)
  - `role`: Filtro por rol (Cliente, Tecnico, Admin, SuperAdmin)
  - `searchTerm`: Búsqueda por referencia o nombre
  - `estado`: Estado del proyecto (Activo, Pausado, Finalizado, Cancelado)
  - `isArchived`: Filtrar archivados
  - `createdFrom` / `createdTo`: Rango de fechas
  - `sortBy`: Campo de ordenamiento
  - `sortDescending`: Dirección del ordenamiento
- **Retorna:** PaginatedList<ProjectDto>
- **Acceso:** Autenticado (con autorización dinámica por rol)

### 18. ASIGNAR FASE A PROYECTO

**Endpoint:** `POST /api/projects/{projectId}/assign-phase`

- Asigna una fase del proyecto arquitectónico
- **Fases disponibles:**
  - DesignProject (Diseño)
  - ConstructionProject (Construcción)
  - ManageProject (Gestión)
  - LicensingProject (Licenciamiento)
  - Appraisal (Avalúo)
  - Supervision (Supervisión)
  - ConstructionBudget (solo como subfase)
- Estado inicial de fase: "Pendiente"
- Validación de fases duplicadas
- **Retorna:** Proyecto actualizado con la fase asignada
- **Acceso:** Autenticado

---

## ESTADOS DE PROYECTOS

| Estado         | Descripción                      |
| -------------- | -------------------------------- |
| **ACTIVO**     | Proyecto en ejecución            |
| **PAUSADO**    | Proyecto temporalmente detenido  |
| **FINALIZADO** | Proyecto completado exitosamente |
| **CANCELADO**  | Proyecto cancelado               |

## ESTADOS DE FASES DE PROYECTO

| Estado         | Descripción       |
| -------------- | ----------------- |
| **PENDIENTE**  | Fase no iniciada  |
| **EN PROCESO** | Fase en ejecución |
| **COMPLETADA** | Fase finalizada   |

---

## ROLES DE USUARIO

| Rol                    | Descripción                  |
| ---------------------- | ---------------------------- |
| **SUPERADMIN**         | Máximos privilegios          |
| **ADMIN**              | Gestión administrativa       |
| **CLIENTE**            | Solicita cotizaciones        |
| **PROFESIONALTECNICO** | Revisa y aprueba solicitudes |

---

## AUTENTICACIÓN JWT

Para endpoints protegidos, incluir el token JWT en el header:

```
Authorization: Bearer {token}
```

**El token se obtiene en:**

- `POST /api/auth/register`
- `POST /api/auth/login`

---

## INTEGRACIÓN CON SERVICIOS

### 1. MINIO (Almacenamiento)

- Gestión de avatares de usuario
- Carpeta: "avatars"
- Formatos: jpeg, png, webp, gif
- Tamaño máximo: 10MB

### 2. EMAIL (Notificaciones)

- Recuperación de contraseña (token 6 dígitos)
- Asignación de técnico a solicitud
- Creación de solicitud de cotización

### 3. POSTGRESQL (Base de Datos)

- Persistencia de datos
- Migraciones con Entity Framework Core

---

## VALIDACIONES GENERALES

### CONTRASEÑAS

- Mínimo 8 caracteres
- Al menos 1 mayúscula, 1 minúscula, 1 número

### EMAIL

- Formato válido
- Único en el sistema

### NOMBRE COMPLETO

- 3-100 caracteres
- Solo letras y espacios

### TELÉFONO

- Formato internacional (+573001234567)

---

## MANEJO DE ERRORES (HTTP STATUS)

| Código               | Descripción           |
| -------------------- | --------------------- |
| **200 OK**           | Operación exitosa     |
| **201 Created**      | Recurso creado        |
| **400 Bad Request**  | Datos inválidos       |
| **401 Unauthorized** | No autenticado        |
| **403 Forbidden**    | Sin permisos          |
| **404 Not Found**    | Recurso no encontrado |

---

## OBSERVACIONES

- Fechas en UTC (timestamp with time zone)
- Precios desde tabla PriceConfiguration (actualizables)
- Números de referencia únicos (DC-YYYY-XXXXXXXX)
- Tokens de recuperación expiran en 15 minutos
- Avatares antiguos se eliminan al subir uno nuevo

---

**Fecha de creación:** 19/04/2026 | **Última actualización:** 24/04/2026 | **Sprint:** 3
