# 📘 GUÍA COMPLETA DE CLEAN ARCHITECTURE - SISTEMA DCONCEPTOS

## PARTE 1: ESTRUCTURA DEL PROYECTO Y CONFIGURACIÓN INICIAL

---

## 📋 ÍNDICE GENERAL

**PARTE 1** (Este documento):

- Introducción al Sistema DConceptos
- Conceptos Fundamentales de Clean Architecture
- Instalación de Herramientas y Prerequisitos
- Creación de la Estructura del Proyecto
- Instalación de Paquetes NuGet
- Configuración de Servicios Externos (PostgreSQL, RabbitMQ, Minio)
- Configuración de Docker Compose

**Próximas Partes:**

- **PARTE 2**: Domain Layer Completo (Entidades, Value Objects, Domain Events)
- **PARTE 3**: Application Layer - Users y Solicitudes (Commands, Queries, Handlers)
- **PARTE 4**: Application Layer - Proyectos, Entregables y Chats
- **PARTE 5**: Application Layer - Pagos, Obras y Notificaciones
- **PARTE 6**: Infrastructure Layer (DbContext, Configuraciones, Seeders)
- **PARTE 7**: API Layer (Controllers, Middleware, SignalR Hubs)
- **PARTE 8**: Mensajería con MassTransit (Consumers, Publishers)
- **PARTE 9**: Background Jobs con Quartz.NET
- **PARTE 10**: Testing y Deployment

---

## 🎯 INTRODUCCIÓN AL SISTEMA DCONCEPTOS

### ¿Qué es DConceptos?

**DConceptos** es una plataforma integral para la gestión de proyectos de diseño de interiores y obras de construcción. El sistema conecta a **clientes** que necesitan servicios profesionales con **técnicos** (arquitectos/ingenieros) que ejecutan los trabajos, proporcionando un ecosistema completo para gestionar todo el ciclo de vida de un proyecto o construcción.

### ¿Por qué es importante este sistema?

En el mundo real, los proyectos de diseño y construcción son complejos y requieren:

- **Comunicación constante** entre cliente y técnico
- **Transparencia** en el progreso y costos
- **Aprobaciones** de entregables en múltiples fases
- **Gestión de pagos** fraccionados y seguros
- **Evidencias fotográficas** de avances en obras
- **Seguimiento de cronogramas** y actividades

DConceptos digitaliza y optimiza todo este proceso, eliminando la necesidad de WhatsApp, emails desordenados, y hojas de cálculo dispersas.

### Contexto del Negocio

**Actores Principales:**

1. **Clientes** 👤
   - Personas que solicitan servicios de diseño o construcción
   - Pueden aprobar/rechazar entregables
   - Realizan pagos fraccionados
   - Reciben notificaciones de progreso en tiempo real

2. **Técnicos** 👷
   - Profesionales (arquitectos/ingenieros) que ejecutan proyectos
   - Suben entregables y evidencias de obra
   - Ajustan cotizaciones después de visitar propiedades
   - Generan cortes de pago basados en avance real

3. **Administradores** 👨‍💼
   - Asignan técnicos a solicitudes
   - Supervisan operaciones generales
   - Reciben reportes semanales

4. **Super Administradores** 🔐
   - Control total del sistema
   - Gestión de configuraciones
   - Acceso a todas las funcionalidades

### Flujo de Negocio Principal

```
┌─────────────────────────────────────────────────────────────────┐
│                    CICLO COMPLETO DE UN PROYECTO                │
└─────────────────────────────────────────────────────────────────┘

1. 📱 CLIENTE crea SOLICITUD desde app móvil
   ├─ Especifica: tipo de servicio (proyecto/obra)
   ├─ Detalla: área, tipo de propiedad, descripción
   ├─ Adjunta: fotos opcionales de la propiedad actual
   └─ Sistema: Genera cotización automática estimada
   ↓

2. 🔔 ADMIN recibe notificación de nueva solicitud
   ├─ Revisa detalles y disponibilidad
   └─ Asigna TÉCNICO disponible
   ↓

3. 🚗 TÉCNICO visita propiedad del cliente
   ├─ Evalúa condiciones reales in situ
   ├─ Registra visita en el sistema
   └─ Ajusta cotización basándose en evaluación
   ↓

4. ✅❌ CLIENTE aprueba o rechaza cotización ajustada
   │
   ├─ Si RECHAZA: Fin del proceso (sin penalización)
   │
   └─ Si APRUEBA: Continúa ⏬
      ↓

5. 🎨 Sistema convierte SOLICITUD en:
   │
   ├─ PROYECTO (Diseño de Interiores)
   │  ├─ Se crean 3 Fases:
   │  │  1️⃣ Levantamiento (Memoria descriptiva, planos técnicos)
   │  │  2️⃣ Ideas Conceptuales (Zonificación, collage, render)
   │  │  3️⃣ Proyecto Ejecutivo (Documentación final)
   │  ├─ Solo Fase 1 activa, las demás bloqueadas
   │  ├─ Chat general creado automáticamente
   │  └─ Factura inicializada según monto:
   │     ├─ < $2,000: 2 pagos
   │     └─ ≥ $2,000: 3 pagos
   │
   └─ OBRA (Construcción)
      ├─ Cliente paga un monto para elaboración de presupuesto
      ├─ Técnico crea presupuesto detallado con actividades
      ├─ Cliente aprueba presupuesto total
      └─ Obra inicia con actividades programadas
      ↓

6.A 🎨 FLUJO DE PROYECTO (Diseño)
   │
   ├─ Técnico trabaja en Fase 1 (Levantamiento)
   │  ├─ Sube entregable: "Memoria Descriptiva.pdf"
   │  └─ Marca: requiere_aprobacion = TRUE
   │     ↓
   ├─ Sistema crea chat automático para ese entregable
   │  ├─ Cliente recibe notificación push
   │  └─ Cliente puede escribir comentarios en el chat
   │     ↓
   ├─ Cliente revisa y puede:
   │  ├─ ✅ Aprobar: Chat se archiva, subfase se completa
   │  └─ ❌ Rechazar / Solicitar cambios:
   │     ├─ Cliente escribe: "Necesito balcón más grande"
   │     ├─ Técnico lee comentarios
   │     ├─ Técnico sube versión 2
   │     └─ Ciclo se repite hasta aprobación
   │        ↓
   ├─ Cuando todas las subfases de Fase 1 completas:
   │  ├─ Fase 1 se marca como completada
   │  └─ Fase 2 se desbloquea automáticamente
   │     ↓
   ├─ Proceso se repite para Fases 2 y 3
   │  ↓
   └─ Proyecto completado 🎉

6.B 🏗️ FLUJO DE OBRA (Construcción)
   │
   ├─ Técnico crea presupuesto con actividades:
   │  ├─ Demolición (5 actividades)
   │  ├─ Electricidad (10 actividades)
   │  ├─ Plomería (8 actividades)
   │  ├─ Mampostería (15 actividades)
   │  ├─ Acabados (12 actividades)
   │  └─ Pintura (6 actividades)
   │     ↓
   ├─ Técnico trabaja y marca actividades:
   │  ├─ "Demolición de muro 1" → en_proceso
   │  ├─ Sube fotos de evidencia durante ejecución
   │  └─ Al terminar → completada (fotos obligatorias)
   │     ↓
   ├─ Cuando se completan suficientes actividades:
   │  └─ Técnico genera CORTE DE PAGO:
   │     ├─ Sistema calcula % de avance por tipo:
   │     │  Ej: Demolición 100% + Electricidad 50% = X% total
   │     ├─ Genera PDF con:
   │     │  ├─ Desglose de actividades completadas
   │     │  ├─ Fotos de evidencia (todas incluidas)
   │     │  └─ Monto a pagar correspondiente
   │     ├─ Cliente recibe notificación
   │     └─ Cliente revisa corte:
   │        ├─ Ve todas las fotos de evidencia
   │        ├─ Verifica avance físico
   │        └─ Aprueba y paga desde la app
   │           ↓
   ├─ Proceso se repite hasta completar 100% de obra
   │  ↓
   └─ Obra completada 🎉

7. 💰 SISTEMA DE PAGOS (Ambos Flujos)
   │
   ├─ Opción A - Programación Anticipada:
   │  ├─ Técnico programa todos los pagos al inicio
   │  ├─ Define fechas específicas para cada pago
   │  ├─ Sistema programa jobs de Quartz para recordatorios
   │  └─ En fecha programada: estado → pendiente
   │
   └─ Opción B - On-Demand:
      ├─ Técnico solicita pago cuando lo necesita
      ├─ Ej: Al completar Fase 2 del proyecto
      └─ Cliente recibe notificación inmediata
      ↓

8. 💳 PROCESAMIENTO DE PAGOS
   │
   ├─ Cliente puede pagar con:
   │  ├─ Tarjeta de crédito/débito (Stripe)
   │  ├─ En tienda física (cajero registra)
   │  └─ Puede guardar tarjetas para pagos futuros
   │     ↓
   ├─ Si pago exitoso:
   │  ├─ Recibo PDF generado automáticamente
   │  ├─ Email enviado con comprobante
   │  ├─ Notificación al técnico
   │  └─ Timeline del proyecto actualizado
   │     ↓
   └─ Jobs automáticos de Quartz:
      ├─ Recordatorio 3 días antes del vencimiento (8 AM)
      ├─ Marcar como vencido si pasa fecha límite (2 AM)
      └─ Pausar proyecto si hay pagos vencidos

9. 💬 COMUNICACIÓN CONTINUA
   │
   ├─ Chat general por proyecto/obra
   │  ├─ Mensajes de texto
   │  ├─ Archivos adjuntos
   │  ├─ Mensajes del sistema (automáticos)
   │  └─ Tiempo real con SignalR
   │
   ├─ Chats específicos por entregable
   │  └─ Se archivan al aprobar
   │
   └─ Notificaciones push en tiempo real:
      ├─ Nuevos mensajes en chat
      ├─ Aprobaciones pendientes
      ├─ Recordatorios de pago
      ├─ Fase completada
      ├─ Corte de pago disponible
      └─ Cronograma actualizado

10. 📊 TRANSPARENCIA Y AUDITORÍA
    │
    ├─ Timeline de proyecto:
    │  └─ Historial completo de eventos importantes
    │     ├─ Fases completadas
    │     ├─ Aprobaciones realizadas
    │     ├─ Pagos recibidos
    │     └─ Mensajes del sistema
    │
    ├─ Historial de versiones de entregables
    │  └─ Cliente puede ver evolución de diseños
    │
    └─ Reportes semanales para administradores
       ├─ Proyectos activos/completados
       ├─ Ingresos de la semana
       └─ Pagos vencidos y pendientes
```

### ¿Qué hace especial a DConceptos?

**Para el Cliente:**

- ✅ Transparencia total del progreso de su proyecto
- ✅ Comunicación centralizada (no más WhatsApp caótico)
- ✅ Evidencias fotográficas de cada avance
- ✅ Pagos seguros y fraccionados
- ✅ Notificaciones en tiempo real
- ✅ Histórico completo de cambios y versiones

**Para el Técnico:**

- ✅ Gestión organizada de múltiples proyectos
- ✅ Cobros documentados y automáticos
- ✅ Sistema de aprobaciones claro
- ✅ Reducción de malentendidos con el cliente
- ✅ Generación automática de documentos (PDFs, recibos)

**Para el Administrador:**

- ✅ Visibilidad completa de operaciones
- ✅ Reportes automáticos semanales
- ✅ Detección temprana de problemas (pagos vencidos, retrasos)
- ✅ Métricas de desempeño de técnicos

---

## 🏗️ CONCEPTOS FUNDAMENTALES DE CLEAN ARCHITECTURE

### ¿Qué es Clean Architecture?

**Definición Simple (Para Principiantes):**

Imagina que estás construyendo una casa. No construyes todo en una sola habitación gigante desordenada, ¿verdad? Divides en habitaciones con funciones específicas: cocina, dormitorio, baño. Clean Architecture es lo mismo pero para código: organizamos nuestra aplicación en "capas" separadas donde cada una tiene una responsabilidad clara.

**La regla más importante:** Las capas internas (el núcleo del negocio) NO conocen ni dependen de las capas externas (APIs, bases de datos). Es como el corazón humano: funciona sin importar qué ropa uses o en qué casa vivas.

**Definición Técnica (Para Profesionales):**

Clean Architecture es un patrón arquitectónico que separa las preocupaciones del sistema en capas concéntricas con responsabilidades bien definidas, garantizando:

- **Independencia de frameworks**: El dominio no depende de ASP.NET, Entity Framework ni ninguna librería externa
- **Independencia de UI**: Puedes cambiar de API REST a gRPC sin tocar la lógica de negocio
- **Independencia de base de datos**: Puedes cambiar de PostgreSQL a MongoDB sin modificar el dominio
- **Independencia de cualquier agencia externa**: La lógica de negocio está aislada y protegida
- **Testeable**: Las reglas de negocio se pueden probar sin UI, BD, web server, ni elementos externos

### Las 4 Capas de Clean Architecture en DConceptos

```
┌────────────────────────────────────────────────────────────────┐
│                   🔴 API / PRESENTATION LAYER                   │
│          (Controllers, SignalR Hubs, Middleware)                │
│                                                                 │
│  ¿Qué hace? Expone endpoints HTTP, maneja requests/responses   │
│  Depende de: Application, Infrastructure                        │
│  Tecnologías: ASP.NET Core, SignalR, Swagger                   │
└────────────────────────────┬───────────────────────────────────┘
                             │ Depende de ↓
┌────────────────────────────▼───────────────────────────────────┐
│                  🟡 INFRASTRUCTURE LAYER                        │
│     (DbContext, Minio, Stripe, MassTransit, Quartz)            │
│                                                                 │
│  ¿Qué hace? Implementa persistencia y servicios externos       │
│  Depende de: Application                                        │
│  Tecnologías: EF Core, PostgreSQL, RabbitMQ, Minio             │
└────────────────────────────┬───────────────────────────────────┘
                             │ Implementa interfaces de ↓
┌────────────────────────────▼───────────────────────────────────┐
│                   🟢 APPLICATION LAYER                          │
│        (Commands, Queries, Handlers, Validators, DTOs)         │
│                                                                 │
│  ¿Qué hace? Orquesta casos de uso del sistema (CQRS)           │
│  Depende de: Domain                                             │
│  Tecnologías: MediatR, FluentValidation, AutoMapper           │
└────────────────────────────┬───────────────────────────────────┘
                             │ Depende de ↓
┌────────────────────────────▼───────────────────────────────────┐
│                      🔵 DOMAIN LAYER                            │
│    (Entidades, Value Objects, Domain Events, Reglas)           │
│                                                                 │
│  ¿Qué hace? Contiene TODA la lógica de negocio pura            │
│  Depende de: NADA (totalmente independiente)                   │
│  Tecnologías: SOLO C# puro, sin dependencias externas          │
└─────────────────────────────────────────────────────────────────┘
```

**Regla de Oro de las Dependencias:**

```
Las flechas de dependencia SIEMPRE apuntan hacia adentro (hacia el Domain).
Las capas externas conocen las internas, pero NUNCA al revés.
```

#### Capa 1: 🔵 DOMAIN LAYER (Núcleo del Negocio)

**¿Para qué existe esta capa?**

Esta es el corazón de tu aplicación. Contiene toda la lógica de negocio pura, independiente de cualquier tecnología. Si mañana decides cambiar de .NET a Java, de PostgreSQL a MongoDB, o de REST a GraphQL, **esta capa NO cambia**.

**¿Qué contiene?**

1. **Entidades Ricas** (NO anémicas)

   ```csharp
   // ❌ MAL: Entidad anémica (solo getters/setters, sin comportamiento)
   public class Proyecto
   {
       public int Id { get; set; }
       public string Nombre { get; set; }
       public EstadoProyecto Estado { get; set; }
       public int FaseActualId { get; set; }
   }

   // ✅ BIEN: Entidad rica (con comportamiento y reglas de negocio)
   public class Proyecto : AggregateRoot
   {
       public int Id { get; private set; }
       public string Nombre { get; private set; }
       public EstadoProyecto Estado { get; private set; }
       public int FaseActualId { get; private set; }

       private readonly List<ProyectoFase> _fases = new();
       public IReadOnlyList<ProyectoFase> Fases => _fases.AsReadOnly();

       // CONSTRUCTOR protege invariantes
       private Proyecto() { } // Para EF Core

       public static Result<Proyecto> Create(
           int solicitudId,
           int idCliente,
           int idTecnico,
           decimal cotizacionFinal)
       {
           // Validación de regla de negocio
           if (cotizacionFinal <= 0)
               return Result<Proyecto>.Failure(
                   new Error("COTIZACION_INVALIDA",
                            "La cotización debe ser mayor a 0"));

           var proyecto = new Proyecto
           {
               Nombre = $"Proyecto {DateTime.UtcNow:yyyy-MM-dd}",
               Estado = EstadoProyecto.Iniciado,
               IdCliente = idCliente,
               IdTecnicoResponsable = idTecnico,
               CotizacionFinal = cotizacionFinal,
               FechaInicio = DateTime.UtcNow
           };

           // Publicar evento de dominio
           proyecto.AddDomainEvent(new ProyectoCreadoEvent(proyecto.Id));

           return Result<Proyecto>.Success(proyecto);
       }

       // MÉTODO que encapsula regla de negocio
       public Result AvanzarAFaseSiguiente()
       {
           // REGLA: La fase actual debe estar completada
           var faseActual = _fases.FirstOrDefault(f => f.Id == FaseActualId);

           if (faseActual == null)
               return Result.Failure(
                   new Error("FASE_NO_ENCONTRADA", "Fase actual no existe"));

           if (faseActual.Estado != EstadoFase.Completada)
               return Result.Failure(
                   new Error("FASE_NO_COMPLETADA",
                            "No puedes avanzar sin completar la fase actual"));

           // Buscar siguiente fase
           var siguienteFase = _fases
               .Where(f => f.Orden == faseActual.Orden + 1)
               .FirstOrDefault();

           if (siguienteFase == null)
               return Result.Failure(
                   new Error("NO_HAY_MAS_FASES",
                            "El proyecto está en la última fase"));

           // Cambiar estado
           siguienteFase.Desbloquear();
           FaseActualId = siguienteFase.Id;
           Estado = EstadoProyecto.EnProgreso;

           // Publicar evento
           AddDomainEvent(new FaseCambiadaEvent(Id, siguienteFase.Id));

           return Result.Success();
       }

       public Result CompletarProyecto()
       {
           // REGLA: Todas las fases deben estar completadas
           if (_fases.Any(f => f.Estado != EstadoFase.Completada))
               return Result.Failure(
                   new Error("FASES_INCOMPLETAS",
                            "Todas las fases deben estar completadas"));

           Estado = EstadoProyecto.Completado;
           FechaFinReal = DateTime.UtcNow;

           AddDomainEvent(new ProyectoCompletadoEvent(Id));

           return Result.Success();
       }
   }
   ```

   **¿Por qué es importante?**
   - ✅ La lógica de negocio está centralizada en UN solo lugar
   - ✅ Imposible violar reglas de negocio (constructores y métodos protegen invariantes)
   - ✅ Fácil de testear (no depende de BD ni HTTP)
   - ✅ Código autodocumentado (los métodos explican qué hace el negocio)

2. **Value Objects** (Objetos sin identidad)

   ```csharp
   // Value Object: Money
   public record Money
   {
       public decimal Amount { get; init; }
       public string Currency { get; init; }

       private Money() { } // Para EF Core

       public static Money FromUSD(decimal amount)
       {
           if (amount < 0)
               throw new ArgumentException("Amount cannot be negative");

           return new Money { Amount = amount, Currency = "USD" };
       }

       public Money Add(Money other)
       {
           if (Currency != other.Currency)
               throw new InvalidOperationException(
                   $"Cannot add {other.Currency} to {Currency}");

           return new Money
           {
               Amount = Amount + other.Amount,
               Currency = Currency
           };
       }

       public Money Subtract(Money other)
       {
           if (Currency != other.Currency)
               throw new InvalidOperationException(
                   $"Cannot subtract {other.Currency} from {Currency}");

           if (Amount < other.Amount)
               throw new InvalidOperationException("Result would be negative");

           return new Money
           {
               Amount = Amount - other.Amount,
               Currency = Currency
           };
       }

       public bool IsGreaterThan(Money other)
       {
           if (Currency != other.Currency)
               throw new InvalidOperationException("Cannot compare different currencies");

           return Amount > other.Amount;
       }
   }

   // Value Object: DateRange
   public record DateRange
   {
       public DateTime Start { get; init; }
       public DateTime End { get; init; }

       public static Result<DateRange> Create(DateTime start, DateTime end)
       {
           if (start >= end)
               return Result<DateRange>.Failure(
                   new Error("INVALID_RANGE", "Start date must be before end date"));

           return Result<DateRange>.Success(new DateRange { Start = start, End = end });
       }

       public int DurationInDays => (End - Start).Days;

       public bool Overlaps(DateRange other)
       {
           return Start < other.End && other.Start < End;
       }
   }
   ```

   **¿Por qué usar Value Objects?**
   - ✅ Encapsulan lógica compleja (ej: suma de dineros con misma moneda)
   - ✅ Inmutables (record types en C#)
   - ✅ Comparación por valor, no por referencia
   - ✅ Evitan datos primitivos dispersos (ej: decimal amount + string currency)

3. **Domain Events** (Eventos que ocurren en el dominio)

   ```csharp
   // Interface base
   public interface IDomainEvent
   {
       DateTime OccurredOn { get; }
   }

   // Evento: Solicitud Aprobada
   public record SolicitudAprobadaEvent : IDomainEvent
   {
       public int SolicitudId { get; init; }
       public int IdCliente { get; init; }
       public int IdTecnico { get; init; }
       public string TipoServicio { get; init; } // "proyecto" o "obra"
       public decimal CotizacionAprobada { get; init; }
       public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
   }

   // Evento: Entregable Aprobado
   public record EntregableAprobadoEvent : IDomainEvent
   {
       public int EntregableId { get; init; }
       public int IdProyecto { get; init; }
       public int IdSubfase { get; init; }
       public int AprobadoPorId { get; init; }
       public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
   }

   // Evento: Pago Recibido
   public record PagoRecibidoEvent : IDomainEvent
   {
       public int TransaccionId { get; init; }
       public int IdCliente { get; init; }
       public decimal Monto { get; init; }
       public string MetodoPago { get; init; }
       public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
   }
   ```

   **¿Para qué sirven los Domain Events?**
   - ✅ Desacoplan consecuencias de una acción (Event-Driven Architecture)
   - ✅ Permiten reaccionar a cambios sin modificar la entidad original
   - ✅ Base para mensajería asíncrona con MassTransit
   - ✅ Auditoría automática (historial de qué pasó y cuándo)

4. **Enums del Dominio**

   ```csharp
   public enum EstadoSolicitud
   {
       Creada = 1,
       VerificacionPago = 2,
       TecnicoAsignado = 3,
       VisitaRealizada = 4,
       CotizacionAjustada = 5,
       Aprobada = 6,
       Rechazada = 7,
       Convertida = 8
   }

   public enum EstadoProyecto
   {
       Iniciado = 1,
       EnProgreso = 2,
       PendienteAprobacion = 3,
       PagoPendiente = 4,
       Completado = 5,
       Cancelado = 6,
       Archivado = 7
   }

   public enum EstadoFase
   {
       Bloqueada = 1,
       Activa = 2,
       EnProgreso = 3,
       PendienteAprobacion = 4,
       Completada = 5
   }

   public enum EstadoAprobacion
   {
       Pendiente = 1,
       Aprobado = 2,
       Rechazado = 3,
       CambiosSolicitados = 4
   }

   public enum RolUser
   {
       Cliente = 1,
       Tecnico = 2,
       Admin = 3,
       SuperAdmin = 4
   }

   public enum TipoNotificacion
   {
       AprobacionPendiente = 1,
       MensajeNuevo = 2,
       PagoProximo = 3,
       PagoVencido = 4,
       PagoConfirmado = 5,
       FaseCompletada = 6,
       CortePago = 7,
       CronogramaActualizado = 8,
       DocumentoNuevo = 9,
       Sistema = 10
   }
   ```

5. **Domain Exceptions** (Excepciones específicas del dominio)

   ```csharp
   public abstract class DomainException : Exception
   {
       protected DomainException(string message) : base(message) { }
   }

   public class BusinessRuleException : DomainException
   {
       public string Code { get; }

       public BusinessRuleException(string code, string message)
           : base(message)
       {
           Code = code;
       }
   }

   public class EntityNotFoundException : DomainException
   {
       public EntityNotFoundException(string entityName, object id)
           : base($"{entityName} with ID {id} was not found")
       {
       }
   }
   ```

**Regla Absoluta del Domain:**

```
❌ PROHIBIDO:
- Referencias a Entity Framework
- Referencias a ASP.NET Core
- Referencias a MediatR, AutoMapper, etc.
- Referencias a servicios externos (Minio, Stripe)
- CUALQUIER dependencia de NuGet

✅ PERMITIDO SOLO:
- C# puro
- System.Collections.Generic
- System.Linq
- Tipos base de .NET
```

---

#### Capa 2: 🟢 APPLICATION LAYER (Casos de Uso)

**¿Para qué existe esta capa?**

Esta capa orquesta los casos de uso del sistema. Es el "director de orquesta" que coordina el flujo de datos entre las capas y ejecuta la lógica de aplicación (no de negocio). Implementa el patrón **CQRS** (Command Query Responsibility Segregation).

**¿Qué contiene?**

1. **Commands** (Operaciones de escritura que modifican estado)

   ```csharp
   // Command: Crear Solicitud
   public record CreateSolicitudCommand : IRequest<Result<int>>
   {
       public int IdCliente { get; init; }
       public string TipoServicio { get; init; } // "proyecto" o "obra"
       public string TipoPropiedad { get; init; }
       public decimal AreaM2 { get; init; }
       public int CantidadAmbientes { get; init; }
       public string ProvinciaAddress { get; init; }
       public string CiudadAddress { get; init; }
       public string DireccionCompleta { get; init; }
       public string Descripcion { get; init; }
       public decimal PresupuestoEstimadoMin { get; init; }
       public decimal PresupuestoEstimadoMax { get; init; }
       public DateTime FechaInicioDeseada { get; init; }
   }

   // Handler del Command
   public class CreateSolicitudCommandHandler
       : IRequestHandler<CreateSolicitudCommand, Result<int>>
   {
       private readonly IApplicationDbContext _context;
       private readonly ICurrentUserService _currentUser;
       private readonly IPublishEndpoint _publishEndpoint; // MassTransit

       public CreateSolicitudCommandHandler(
           IApplicationDbContext context,
           ICurrentUserService currentUser,
           IPublishEndpoint publishEndpoint)
       {
           _context = context;
           _currentUser = currentUser;
           _publishEndpoint = publishEndpoint;
       }

       public async Task<Result<int>> Handle(
           CreateSolicitudCommand request,
           CancellationToken cancellationToken)
       {
           // 1. Validar que el usuario sea cliente
           var usuario = await _context.Users
               .FirstOrDefaultAsync(u => u.Id == request.IdCliente, cancellationToken);

           if (usuario == null)
               return Result<int>.Failure(
                   new Error("USUARIO_NO_ENCONTRADO", "User no existe"));

           if (usuario.Rol != RolUser.Cliente)
               return Result<int>.Failure(
                   new Error("ROL_INVALIDO", "Solo clientes pueden crear solicitudes"));

           // 2. Calcular cotización automática (lógica de negocio de aplicación)
           var cotizacionAutomatica = CalcularCotizacionAutomatica(
               request.TipoServicio,
               request.AreaM2,
               request.CantidadAmbientes);

           // 3. Crear entidad de dominio
           var solicitud = Solicitud.Create(
               idCliente: request.IdCliente,
               tipoServicio: request.TipoServicio,
               tipoPropiedad: request.TipoPropiedad,
               areaM2: request.AreaM2,
               cantidadAmbientes: request.CantidadAmbientes,
               ubicacion: new Address(
                   request.ProvinciaAddress,
                   request.CiudadAddress,
                   request.DireccionCompleta),
               descripcion: request.Descripcion,
               presupuestoEstimado: new DateRange
               {
                   Start = request.PresupuestoEstimadoMin,
                   End = request.PresupuestoEstimadoMax
               },
               fechaInicioDeseada: request.FechaInicioDeseada,
               cotizacionAutomatica: cotizacionAutomatica);

           if (!solicitud.IsSuccess)
               return Result<int>.Failure(solicitud.Error);

           // 4. Persistir en base de datos
           _context.Solicitudes.Add(solicitud.Value);
           await _context.SaveChangesAsync(cancellationToken);

           // 5. Publicar Domain Event (MassTransit)
           await _publishEndpoint.Publish(
               new SolicitudCreadaEvent
               {
                   SolicitudId = solicitud.Value.Id,
                   IdCliente = request.IdCliente,
                   TipoServicio = request.TipoServicio
               },
               cancellationToken);

           // 6. Retornar ID de la solicitud creada
           return Result<int>.Success(solicitud.Value.Id);
       }

       private decimal CalcularCotizacionAutomatica(
           string tipoServicio,
           decimal areaM2,
           int cantidadAmbientes)
       {
           // Fórmula de negocio simplificada
           decimal basePrice = tipoServicio == "proyecto" ? 50 : 100;
           decimal precioPorM2 = basePrice * areaM2;
           decimal precioPorAmbiente = cantidadAmbientes * 200;

           return precioPorM2 + precioPorAmbiente;
       }
   }

   // Validator del Command (FluentValidation)
   public class CreateSolicitudCommandValidator
       : AbstractValidator<CreateSolicitudCommand>
   {
       public CreateSolicitudCommandValidator()
       {
           RuleFor(x => x.IdCliente)
               .GreaterThan(0)
               .WithMessage("ID de cliente inválido");

           RuleFor(x => x.TipoServicio)
               .NotEmpty()
               .WithMessage("Tipo de servicio es requerido")
               .Must(x => x == "proyecto" || x == "obra")
               .WithMessage("Tipo de servicio debe ser 'proyecto' u 'obra'");

           RuleFor(x => x.AreaM2)
               .GreaterThan(0)
               .WithMessage("Área debe ser mayor a 0")
               .LessThan(10000)
               .WithMessage("Área no puede exceder 10,000 m²");

           RuleFor(x => x.CantidadAmbientes)
               .GreaterThan(0)
               .WithMessage("Debe tener al menos 1 ambiente")
               .LessThanOrEqualTo(50)
               .WithMessage("Cantidad de ambientes máxima: 50");

           RuleFor(x => x.Descripcion)
               .MaximumLength(2000)
               .WithMessage("Descripción no puede exceder 2000 caracteres");

           RuleFor(x => x.FechaInicioDeseada)
               .GreaterThanOrEqualTo(DateTime.Today)
               .WithMessage("Fecha de inicio no puede ser en el pasado");

           RuleFor(x => x.PresupuestoEstimadoMax)
               .GreaterThan(x => x.PresupuestoEstimadoMin)
               .WithMessage("Presupuesto máximo debe ser mayor al mínimo");
       }
   }
   ```

   **¿Por qué Commands?**
   - ✅ Representan intenciones del usuario (CreateSolicitud, ApproveEntregable)
   - ✅ Son inmutables (record types)
   - ✅ Fáciles de testear (input + output, sin efectos secundarios ocultos)
   - ✅ Se validan automáticamente antes de ejecutarse

2. **Queries** (Operaciones de lectura que NO modifican estado)

   ```csharp
   // Query: Obtener Proyecto por ID
   public record GetProyectoByIdQuery(int IdProyecto)
       : IRequest<Result<ProyectoDetailDto>>;

   // Handler del Query
   public class GetProyectoByIdQueryHandler
       : IRequestHandler<GetProyectoByIdQuery, Result<ProyectoDetailDto>>
   {
       private readonly IApplicationDbContext _context;
       private readonly IMapper _mapper;

       public GetProyectoByIdQueryHandler(
           IApplicationDbContext context,
           IMapper mapper)
       {
           _context = context;
           _mapper = mapper;
       }

       public async Task<Result<ProyectoDetailDto>> Handle(
           GetProyectoByIdQuery request,
           CancellationToken cancellationToken)
       {
           // Proyección optimizada con AutoMapper (o Mapster)
           var proyecto = await _context.Proyectos
               .Where(p => p.Id == request.IdProyecto)
               .Include(p => p.Cliente)
               .Include(p => p.TecnicoResponsable)
               .Include(p => p.Fases)
                   .ThenInclude(f => f.Subfases)
                       .ThenInclude(sf => sf.Entregables)
               .ProjectTo<ProyectoDetailDto>(_mapper.ConfigurationProvider)
               .FirstOrDefaultAsync(cancellationToken);

           if (proyecto == null)
               return Result<ProyectoDetailDto>.Failure(
                   new Error("PROYECTO_NO_ENCONTRADO",
                            $"Proyecto con ID {request.IdProyecto} no existe"));

           return Result<ProyectoDetailDto>.Success(proyecto);
       }
   }

   // DTOs (Data Transfer Objects)
   public class ProyectoDetailDto
   {
       public int Id { get; set; }
       public string CodigoProyecto { get; set; }
       public string NombreProyecto { get; set; }
       public string Descripcion { get; set; }
       public decimal CotizacionFinal { get; set; }
       public EstadoProyecto Estado { get; set; }
       public DateTime FechaInicio { get; set; }
       public DateTime? FechaFinEstimada { get; set; }

       public ClienteDto Cliente { get; set; }
       public TecnicoDto TecnicoResponsable { get; set; }

       public List<FaseDto> Fases { get; set; }
       public int PorcentajeCompletado { get; set; }
   }

   public class FaseDto
   {
       public int Id { get; set; }
       public string NombreFase { get; set; }
       public EstadoFase Estado { get; set; }
       public bool VisibleCliente { get; set; }
       public List<SubfaseDto> Subfases { get; set; }
   }
   ```

   **¿Por qué Queries separados?**
   - ✅ Modelo de lectura optimizado (solo datos necesarios para la UI)
   - ✅ NO incluyen lógica de negocio compleja
   - ✅ Pueden usar proyecciones SQL para mejor performance
   - ✅ Cacheables fácilmente sin riesgo de datos obsoletos

3. **Behaviors** (Pipeline de MediatR para cross-cutting concerns)

   ```csharp
   // Behavior: Validación automática con FluentValidation
   public class ValidationBehavior<TRequest, TResponse>
       : IPipelineBehavior<TRequest, TResponse>
       where TRequest : IRequest<TResponse>
   {
       private readonly IEnumerable<IValidator<TRequest>> _validators;

       public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
       {
           _validators = validators;
       }

       public async Task<TResponse> Handle(
           TRequest request,
           RequestHandlerDelegate<TResponse> next,
           CancellationToken cancellationToken)
       {
           if (!_validators.Any())
               return await next();

           var context = new ValidationContext<TRequest>(request);

           var validationResults = await Task.WhenAll(
               _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

           var failures = validationResults
               .SelectMany(r => r.Errors)
               .Where(f => f != null)
               .ToList();

           if (failures.Any())
           {
               // Retornar errores de validación
               var errors = failures
                   .Select(f => new Error(f.PropertyName, f.ErrorMessage))
                   .ToList();

               // Dependiendo de TResponse, retornar error apropiado
               // (asume que TResponse es Result<T>)
               return (TResponse)(object)Result.Failure(errors.First());
           }

           return await next();
       }
   }

   // Behavior: Logging de todas las requests
   public class LoggingBehavior<TRequest, TResponse>
       : IPipelineBehavior<TRequest, TResponse>
       where TRequest : IRequest<TResponse>
   {
       private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

       public async Task<TResponse> Handle(
           TRequest request,
           RequestHandlerDelegate<TResponse> next,
           CancellationToken cancellationToken)
       {
           var requestName = typeof(TRequest).Name;

           _logger.LogInformation(
               "Handling {RequestName}: {@Request}",
               requestName,
               request);

           var stopwatch = Stopwatch.StartNew();

           var response = await next();

           stopwatch.Stop();

           _logger.LogInformation(
               "Handled {RequestName} in {ElapsedMilliseconds}ms",
               requestName,
               stopwatch.ElapsedMilliseconds);

           return response;
       }
   }

   // Behavior: Transacciones automáticas
   public class TransactionBehavior<TRequest, TResponse>
       : IPipelineBehavior<TRequest, TResponse>
       where TRequest : IRequest<TResponse>
   {
       private readonly IApplicationDbContext _context;

       public TransactionBehavior(IApplicationDbContext context)
       {
           _context = context;
       }

       public async Task<TResponse> Handle(
           TRequest request,
           RequestHandlerDelegate<TResponse> next,
           CancellationToken cancellationToken)
       {
           // Solo aplicar transacción a Commands (no a Queries)
           if (request is not ICommand)
               return await next();

           using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

           try
           {
               var response = await next();

               await _context.SaveChangesAsync(cancellationToken);
               await transaction.CommitAsync(cancellationToken);

               return response;
           }
           catch
           {
               await transaction.RollbackAsync(cancellationToken);
               throw;
           }
       }
   }
   ```

   **Pipeline de MediatR:**

   ```
   Request → Validation → Logging → Transaction → Handler → Response
   ```

4. **Interfaces** (Contratos de servicios externos)

   ```csharp
   // Interface de DbContext (implementada en Infrastructure)
   public interface IApplicationDbContext
   {
       DbSet<User> Users { get; }
       DbSet<Solicitud> Solicitudes { get; }
       DbSet<Proyecto> Proyectos { get; }
       DbSet<Obra> Obras { get; }
       DbSet<Chat> Chats { get; }
       DbSet<Notificacion> Notificaciones { get; }
       // ... todas las entidades

       Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
       Database Database { get; }
   }

   // Interface de almacenamiento de archivos
   public interface IFileStorageService
   {
       Task<string> UploadAsync(
           Stream fileStream,
           string bucketName,
           string fileName,
           CancellationToken cancellationToken = default);

       Task<Stream> DownloadAsync(
           string fileUrl,
           CancellationToken cancellationToken = default);

       Task<bool> DeleteAsync(
           string fileUrl,
           CancellationToken cancellationToken = default);

       Task<bool> ExistsAsync(
           string fileUrl,
           CancellationToken cancellationToken = default);

       Task<string> GeneratePresignedUrl(
           string fileUrl,
           int expirationMinutes = 60);
   }

   // Interface de notificaciones push
   public interface INotificationService
   {
       Task SendPushNotificationAsync(
           int userId,
           string title,
           string message,
           Dictionary<string, string> data = null,
           CancellationToken cancellationToken = default);

       Task SendPushToMultipleUsersAsync(
           List<int> userIds,
           string title,
           string message,
           Dictionary<string, string> data = null,
           CancellationToken cancellationToken = default);
   }

   // Interface de pagos
   public interface IPaymentGatewayService
   {
       Task<PaymentResult> ProcessPaymentAsync(
           string paymentToken,
           decimal amount,
           string currency,
           string description,
           CancellationToken cancellationToken = default);

       Task<string> CreateCustomerAsync(
           int userId,
           string email,
           CancellationToken cancellationToken = default);

       Task<string> SavePaymentMethodAsync(
           string customerId,
           string paymentToken,
           CancellationToken cancellationToken = default);

       Task<RefundResult> RefundPaymentAsync(
           string transactionId,
           decimal amount,
           CancellationToken cancellationToken = default);
   }

   // Interface de usuario actual (del token JWT)
   public interface ICurrentUserService
   {
       int UserId { get; }
       string Email { get; }
       RolUser Role { get; }
       bool IsAuthenticated { get; }
   }
   ```

**Regla del Application:**

```
✅ PUEDE:
- Depender de Domain
- Definir interfaces de servicios
- Usar MediatR, FluentValidation, AutoMapper
- Contener lógica de aplicación (orquestación)

❌ NO PUEDE:
- Depender de Infrastructure directamente
- Implementar persistencia (eso es Infrastructure)
- Contener lógica de negocio (eso es Domain)
```

---

#### Capa 3: 🟡 INFRASTRUCTURE LAYER (Implementaciones)

**¿Para qué existe esta capa?**

Contiene todas las implementaciones concretas de tecnologías externas: base de datos, servicios de almacenamiento, APIs de terceros, etc. Esta capa es la única que "conoce" detalles técnicos específicos como PostgreSQL, Minio, RabbitMQ, Stripe, etc.

**¿Qué contiene?**

1. **DbContext de Entity Framework Core**

   ```csharp
   public class ApplicationDbContext : DbContext, IApplicationDbContext
   {
       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
       {
       }

       // DbSets de todas las entidades
       public DbSet<User> Users => Set<User>();
       public DbSet<Solicitud> Solicitudes => Set<Solicitud>();
       public DbSet<Proyecto> Proyectos => Set<Proyecto>();
       public DbSet<ProyectoFase> ProyectoFases => Set<ProyectoFase>();
       public DbSet<Entregable> Entregables => Set<Entregable>();
       public DbSet<Obra> Obras => Set<Obra>();
       public DbSet<ActividadObra> ActividadesObra => Set<ActividadObra>();
       public DbSet<CortePago> CortesPago => Set<CortePago>();
       public DbSet<Chat> Chats => Set<Chat>();
       public DbSet<MensajeChat> MensajesChat => Set<MensajeChat>();
       public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
       public DbSet<Factura> Facturas => Set<Factura>();
       public DbSet<TransaccionPago> TransaccionesPago => Set<TransaccionPago>();

       protected override void OnModelCreating(ModelBuilder modelBuilder)
       {
           base.OnModelCreating(modelBuilder);

           // Aplicar todas las configuraciones Fluent API
           modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
       }

       public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
       {
           // Interceptor para actualizar timestamps automáticamente
           foreach (var entry in ChangeTracker.Entries<BaseEntity>())
           {
               if (entry.State == EntityState.Added)
               {
                   entry.Entity.CreatedAt = DateTime.UtcNow;
                   entry.Entity.UpdatedAt = DateTime.UtcNow;
               }
               else if (entry.State == EntityState.Modified)
               {
                   entry.Entity.UpdatedAt = DateTime.UtcNow;
               }
           }

           return await base.SaveChangesAsync(cancellationToken);
       }
   }
   ```

2. **Configuraciones Fluent API** (Entity Type Configurations)

   ```csharp
   // Configuración de Proyecto
   public class ProyectoConfiguration : IEntityTypeConfiguration<Proyecto>
   {
       public void Configure(EntityTypeBuilder<Proyecto> builder)
       {
           builder.ToTable("Proyectos");

           builder.HasKey(p => p.Id);

           builder.Property(p => p.CodigoProyecto)
               .IsRequired()
               .HasMaxLength(20);

           builder.HasIndex(p => p.CodigoProyecto)
               .IsUnique();

           builder.Property(p => p.NombreProyecto)
               .IsRequired()
               .HasMaxLength(200);

           builder.Property(p => p.CotizacionFinal)
               .HasColumnType("decimal(18,2)");

           builder.Property(p => p.Estado)
               .HasConversion<string>();

           // Relaciones
           builder.HasOne(p => p.Cliente)
               .WithMany()
               .HasForeignKey(p => p.IdCliente)
               .OnDelete(DeleteBehavior.Restrict);

           builder.HasOne(p => p.TecnicoResponsable)
               .WithMany()
               .HasForeignKey(p => p.IdTecnicoResponsable)
               .OnDelete(DeleteBehavior.Restrict);

           builder.HasMany(p => p.Fases)
               .WithOne(f => f.Proyecto)
               .HasForeignKey(f => f.IdProyecto)
               .OnDelete(DeleteBehavior.Cascade);

           // Value Objects
           builder.OwnsOne(p => p.Ubicacion, ubicacion =>
           {
               ubicacion.Property(u => u.Provincia).HasColumnName("Provincia");
               ubicacion.Property(u => u.Ciudad).HasColumnName("Ciudad");
               ubicacion.Property(u => u.DireccionCompleta).HasColumnName("DireccionCompleta");
           });
       }
   }
   ```

3. **Implementación de Servicios Externos**

   **MinioFileStorageService (Implementa IFileStorageService)**

   ```csharp
   public class MinioFileStorageService : IFileStorageService
   {
       private readonly IMinioClient _minioClient;
       private readonly ILogger<MinioFileStorageService> _logger;

       public MinioFileStorageService(
           IMinioClient minioClient,
           ILogger<MinioFileStorageService> logger)
       {
           _minioClient = minioClient;
           _logger = logger;
       }

       public async Task<string> UploadAsync(
           Stream fileStream,
           string bucketName,
           string fileName,
           CancellationToken cancellationToken = default)
       {
           try
           {
               // Verificar si el bucket existe, si no, crearlo
               var bucketExists = await _minioClient.BucketExistsAsync(
                   new BucketExistsArgs().WithBucket(bucketName),
                   cancellationToken);

               if (!bucketExists)
               {
                   await _minioClient.MakeBucketAsync(
                       new MakeBucketArgs().WithBucket(bucketName),
                       cancellationToken);
               }

               // Subir archivo
               var putObjectArgs = new PutObjectArgs()
                   .WithBucket(bucketName)
                   .WithObject(fileName)
                   .WithStreamData(fileStream)
                   .WithObjectSize(fileStream.Length);

               await _minioClient.PutObjectAsync(putObjectArgs, cancellationToken);

               _logger.LogInformation(
                   "Archivo subido exitosamente: {BucketName}/{FileName}",
                   bucketName,
                   fileName);

               return $"{bucketName}/{fileName}";
           }
           catch (Exception ex)
           {
               _logger.LogError(ex, "Error al subir archivo a Minio");
               throw;
           }
       }

       public async Task<string> GeneratePresignedUrl(
           string fileUrl,
           int expirationMinutes = 60)
       {
           var parts = fileUrl.Split('/');
           var bucketName = parts[0];
           var objectName = string.Join("/", parts.Skip(1));

           var presignedUrl = await _minioClient.PresignedGetObjectAsync(
               new PresignedGetObjectArgs()
                   .WithBucket(bucketName)
                   .WithObject(objectName)
                   .WithExpiry(expirationMinutes * 60));

           return presignedUrl;
       }
   }
   ```

   **StripePaymentGatewayService (Implementa IPaymentGatewayService)**

   ```csharp
   public class StripePaymentGatewayService : IPaymentGatewayService
   {
       private readonly ILogger<StripePaymentGatewayService> _logger;

       public StripePaymentGatewayService(
           IConfiguration configuration,
           ILogger<StripePaymentGatewayService> logger)
       {
           StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"];
           _logger = logger;
       }

       public async Task<PaymentResult> ProcessPaymentAsync(
           string paymentToken,
           decimal amount,
           string currency,
           string description,
           CancellationToken cancellationToken = default)
       {
           try
           {
               var options = new ChargeCreateOptions
               {
                   Amount = (long)(amount * 100), // Stripe usa centavos
                   Currency = currency,
                   Source = paymentToken,
                   Description = description
               };

               var service = new ChargeService();
               var charge = await service.CreateAsync(options, cancellationToken: cancellationToken);

               return new PaymentResult
               {
                   IsSuccess = charge.Status == "succeeded",
                   TransactionId = charge.Id,
                   Message = charge.Status
               };
           }
           catch (StripeException ex)
           {
               _logger.LogError(ex, "Error al procesar pago con Stripe");
               return new PaymentResult
               {
                   IsSuccess = false,
                   Message = ex.Message
               };
           }
       }
   }
   ```

4. **MassTransit Consumers**

   ```csharp
   public class SolicitudAprobadaConsumer : IConsumer<SolicitudAprobadaEvent>
   {
       private readonly IMediator _mediator;
       private readonly ILogger<SolicitudAprobadaConsumer> _logger;

       public SolicitudAprobadaConsumer(
           IMediator mediator,
           ILogger<SolicitudAprobadaConsumer> logger)
       {
           _mediator = mediator;
           _logger = logger;
       }

       public async Task Consume(ConsumeContext<SolicitudAprobadaEvent> context)
       {
           var evento = context.Message;

           _logger.LogInformation(
               "Procesando SolicitudAprobadaEvent: {SolicitudId}",
               evento.SolicitudId);

           // Crear Proyecto o Obra según tipo de servicio
           if (evento.TipoServicio == "proyecto")
           {
               await _mediator.Send(new CreateProyectoCommand
               {
                   SolicitudId = evento.SolicitudId,
                   IdCliente = evento.IdCliente,
                   IdTecnico = evento.IdTecnico,
                   CotizacionFinal = evento.CotizacionAprobada
               });
           }
           else if (evento.TipoServicio == "obra")
           {
               await _mediator.Send(new CreateObraCommand
               {
                   SolicitudId = evento.SolicitudId,
                   IdCliente = evento.IdCliente,
                   IdTecnico = evento.IdTecnico
               });
           }

           _logger.LogInformation(
               "SolicitudAprobadaEvent procesado exitosamente");
       }
   }
   ```

5. **Quartz.NET Jobs**

   ```csharp
   [DisallowConcurrentExecution]
   public class MarkVencidoPagosJob : IJob
   {
       private readonly IServiceScopeFactory _serviceScopeFactory;
       private readonly ILogger<MarkVencidoPagosJob> _logger;

       public MarkVencidoPagosJob(
           IServiceScopeFactory serviceScopeFactory,
           ILogger<MarkVencidoPagosJob> logger)
       {
           _serviceScopeFactory = serviceScopeFactory;
           _logger = logger;
       }

       public async Task Execute(IJobExecutionContext context)
       {
           _logger.LogInformation("Ejecutando MarkVencidoPagosJob");

           using var scope = _serviceScopeFactory.CreateScope();
           var dbContext = scope.ServiceProvider
               .GetRequiredService<ApplicationDbContext>();
           var mediator = scope.ServiceProvider
               .GetRequiredService<IMediator>();

           var pagosVencidos = await dbContext.ItemsFactura
               .Where(i => i.Estado == EstadoItemFactura.Pendiente
                        && i.FechaLimite < DateTime.UtcNow)
               .ToListAsync();

           foreach (var item in pagosVencidos)
           {
               item.Estado = EstadoItemFactura.Vencido;

               await mediator.Send(new CreateNotificacionCommand
               {
                   IdUserDestino = item.Factura.IdCliente,
                   TipoNotificacion = TipoNotificacion.PagoVencido,
                   Titulo = "Pago Vencido",
                   Mensaje = $"Tu pago de ${item.Monto:N2} ha vencido"
               });
           }

           await dbContext.SaveChangesAsync();

           _logger.LogInformation(
               "MarkVencidoPagosJob completado. {Count} pagos marcados como vencidos",
               pagosVencidos.Count);
       }
   }
   ```

**Regla de Infrastructure:**

```
✅ PUEDE:
- Implementar interfaces definidas en Application
- Usar librerías externas (EF Core, Minio, Stripe)
- Conocer detalles de tecnologías específicas

❌ NO PUEDE:
- Contener lógica de negocio (eso es Domain)
- Definir nuevos casos de uso (eso es Application)
```

---

#### Capa 4: 🔴 API / PRESENTATION LAYER (Punto de Entrada)

**¿Para qué existe esta capa?**

Es el punto de entrada HTTP de la aplicación. Expone endpoints REST, maneja autenticación, valida inputs, y orquesta las respuestas del sistema.

**¿Qué contiene?**

1. **Controllers (Endpoints REST)**

   ```csharp
   [ApiController]
   [Route("api/[controller]")]
   [Authorize] // Requiere JWT token
   public class ProyectosController : ControllerBase
   {
       private readonly IMediator _mediator;
       private readonly ILogger<ProyectosController> _logger;

       public ProyectosController(
           IMediator mediator,
           ILogger<ProyectosController> logger)
       {
           _mediator = mediator;
           _logger = logger;
       }

       /// <summary>
       /// Obtiene proyecto por ID
       /// </summary>
       /// <param name="id">ID del proyecto</param>
       /// <returns>Detalle completo del proyecto</returns>
       [HttpGet("{id}")]
       [ProducesResponseType(typeof(ProyectoDetailDto), StatusCodes.Status200OK)]
       [ProducesResponseType(StatusCodes.Status404NotFound)]
       public async Task<IActionResult> GetById(int id)
       {
           var query = new GetProyectoByIdQuery(id);
           var result = await _mediator.Send(query);

           if (!result.IsSuccess)
               return NotFound(new { error = result.Error.Message });

           return Ok(result.Value);
       }

       /// <summary>
       /// Lista proyectos del cliente autenticado
       /// </summary>
       [HttpGet("mis-proyectos")]
       [Authorize(Roles = "Cliente")]
       [ProducesResponseType(typeof(List<ProyectoDto>), StatusCodes.Status200OK)]
       public async Task<IActionResult> GetMisProyectos(
           [FromQuery] bool incluirArchivados = false)
       {
           var query = new GetProyectosByClienteQuery
           {
               IncluirArchivados = incluirArchivados
           };

           var result = await _mediator.Send(query);

           return Ok(result.Value);
       }

       /// <summary>
       /// Crea proyecto desde solicitud aprobada
       /// </summary>
       [HttpPost]
       [Authorize(Roles = "Admin,Tecnico")]
       [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
       [ProducesResponseType(StatusCodes.Status400BadRequest)]
       public async Task<IActionResult> Create([FromBody] CreateProyectoCommand command)
       {
           var result = await _mediator.Send(command);

           if (!result.IsSuccess)
               return BadRequest(new { error = result.Error.Message });

           return CreatedAtAction(
               nameof(GetById),
               new { id = result.Value },
               result.Value);
       }

       /// <summary>
       /// Archivar proyecto (cliente)
       /// </summary>
       [HttpPost("{id}/archivar")]
       [Authorize(Roles = "Cliente")]
       public async Task<IActionResult> Archivar(int id)
       {
           var command = new ArchivarProyectoCommand { IdProyecto = id };
           var result = await _mediator.Send(command);

           if (!result.IsSuccess)
               return BadRequest(new { error = result.Error.Message });

           return NoContent();
       }
   }
   ```

2. **SignalR Hubs (Tiempo Real)**

   ```csharp
   [Authorize]
   public class NotificationHub : Hub
   {
       private readonly ILogger<NotificationHub> _logger;

       public NotificationHub(ILogger<NotificationHub> _logger)
       {
           _logger = logger;
       }

       public override async Task OnConnectedAsync()
       {
           var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

           if (!string.IsNullOrEmpty(userId))
           {
               // Agregar usuario a su grupo personal
               await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

               _logger.LogInformation(
                   "User {UserId} conectado a NotificationHub",
                   userId);
           }

           await base.OnConnectedAsync();
       }

       public async Task SendNotificationToUser(int userId, string message)
       {
           await Clients.Group($"user_{userId}")
               .SendAsync("ReceiveNotification", message);
       }

       public async Task SendChatMessage(int chatId, string message)
       {
           await Clients.Group($"chat_{chatId}")
               .SendAsync("ReceiveMessage", message);
       }
   }

   [Authorize]
   public class ChatHub : Hub
   {
       private readonly IMediator _mediator;

       public ChatHub(IMediator mediator)
       {
           _mediator = mediator;
       }

       public async Task JoinChat(int chatId)
       {
           await Groups.AddToGroupAsync(Context.ConnectionId, $"chat_{chatId}");
       }

       public async Task SendMessage(int chatId, string message)
       {
           var command = new SendMensajeTextoCommand
           {
               IdChat = chatId,
               Contenido = message
           };

           var result = await _mediator.Send(command);

           if (result.IsSuccess)
           {
               await Clients.Group($"chat_{chatId}")
                   .SendAsync("ReceiveMessage", result.Value);
           }
       }
   }
   ```

3. **Middleware (Manejo Global)**

   ```csharp
   public class ExceptionHandlingMiddleware
   {
       private readonly RequestDelegate _next;
       private readonly ILogger<ExceptionHandlingMiddleware> _logger;

       public ExceptionHandlingMiddleware(
           RequestDelegate next,
           ILogger<ExceptionHandlingMiddleware> logger)
       {
           _next = next;
           _logger = logger;
       }

       public async Task InvokeAsync(HttpContext context)
       {
           try
           {
               await _next(context);
           }
           catch (Exception ex)
           {
               _logger.LogError(ex, "Excepción no controlada");
               await HandleExceptionAsync(context, ex);
           }
       }

       private static Task HandleExceptionAsync(HttpContext context, Exception exception)
       {
           context.Response.ContentType = "application/json";

           var response = exception switch
           {
               BusinessRuleException bre => new
               {
                   statusCode = StatusCodes.Status400BadRequest,
                   message = bre.Message,
                   code = bre.Code
               },
               EntityNotFoundException => new
               {
                   statusCode = StatusCodes.Status404NotFound,
                   message = exception.Message
               },
               _ => new
               {
                   statusCode = StatusCodes.Status500InternalServerError,
                   message = "Ocurrió un error interno del servidor"
               }
           };

           context.Response.StatusCode = response.statusCode;
           return context.Response.WriteAsJsonAsync(response);
       }
   }
   ```

**Regla de API Layer:**

```
✅ PUEDE:
- Exponer endpoints HTTP
- Manejar autenticación y autorización
- Validar inputs básicos
- Orquestar respuestas

❌ NO PUEDE:
- Contener lógica de negocio
- Acceder directamente a la base de datos
- Implementar casos de uso complejos
```

---

## 🛠️ PASO A PASO: CREACIÓN DEL PROYECTO

### Prerequisitos

Antes de comenzar, asegúrate de tener instalado:

1. **.NET 8 SDK** (o superior)

   ```bash
   # Verificar instalación
   dotnet --version
   # Debe mostrar: 8.0.x o superior
   ```

2. **Visual Studio 2022** (Community, Professional o Enterprise) o **VS Code**
   - Workloads requeridos en VS 2022:
     - ASP.NET and web development
     - .NET desktop development

3. **PostgreSQL 15+**
   - Windows: https://www.postgresql.org/download/windows/
   - macOS: `brew install postgresql@15`
   - Linux: `sudo apt install postgresql-15`

4. **Docker Desktop** (para RabbitMQ y Minio)
   - Windows/macOS: https://www.docker.com/products/docker-desktop

5. **Herramientas de CLI**

   ```bash
   # Entity Framework Core tools
   dotnet tool install --global dotnet-ef

   # Verificar
   dotnet ef --version
   ```

---

### Paso 1: Crear la Solución y Proyectos

#### 1.1 Crear carpeta raíz y solución

```bash
# Crear carpeta del proyecto
mkdir DConceptos
cd DConceptos

# Crear archivo de solución
dotnet new sln -n DConceptos
```

**¿Qué acabamos de hacer?**

- Creamos una carpeta `DConceptos` que contendrá todo
- Creamos un archivo `DConceptos.sln` que agrupará todos los proyectos

#### 1.2 Crear estructura de carpetas

```bash
# Crear carpetas para organizar proyectos
mkdir -p src/Core
mkdir -p src/Infrastructure
mkdir -p src/Presentation
mkdir -p tests
```

**Estructura resultante:**

```
DConceptos/
├── DConceptos.sln
├── src/
│   ├── Core/
│   ├── Infrastructure/
│   └── Presentation/
└── tests/
```

#### 1.3 Crear proyecto Domain (Capa de Dominio)

```bash
cd src/Core

# Crear proyecto Class Library para Domain
dotnet new classlib -n DConceptos.Domain -f net8.0

cd ../..
```

**¿Por qué Class Library?**

- Domain no es ejecutable, es una biblioteca de clases
- NO tiene Program.cs ni Main
- Genera DLL que otros proyectos referenciarán

**Agregar a la solución:**

```bash
dotnet sln add src/Core/DConceptos.Domain/DConceptos.Domain.csproj
```

#### 1.4 Crear proyecto Application (Capa de Aplicación)

```bash
cd src/Core

# Crear proyecto Application
dotnet new classlib -n DConceptos.Application -f net8.0

cd ../..

# Agregar a solución
dotnet sln add src/Core/DConceptos.Application/DConceptos.Application.csproj
```

**Application depende de Domain:**

```bash
cd src/Core/DConceptos.Application

# Agregar referencia a Domain
dotnet add reference ../DConceptos.Domain/DConceptos.Domain.csproj

cd ../../..
```

#### 1.5 Crear proyecto Infrastructure (Capa de Infraestructura)

```bash
cd src/Infrastructure

# Crear proyecto Infrastructure
dotnet new classlib -n DConceptos.Infrastructure -f net8.0

cd ../..

# Agregar a solución
dotnet sln add src/Infrastructure/DConceptos.Infrastructure/DConceptos.Infrastructure.csproj
```

**Infrastructure depende de Application:**

```bash
cd src/Infrastructure/DConceptos.Infrastructure

# Agregar referencia a Application (que ya tiene Domain)
dotnet add reference ../../Core/DConceptos.Application/DConceptos.Application.csproj

cd ../../..
```

#### 1.6 Crear proyecto API (Capa de Presentación)

```bash
cd src/Presentation

# Crear proyecto Web API
dotnet new webapi -n DConceptos.API -f net8.0

cd ../..

# Agregar a solución
dotnet sln add src/Presentation/DConceptos.API/DConceptos.API.csproj
```

**API depende de Application e Infrastructure:**

```bash
cd src/Presentation/DConceptos.API

# Agregar referencia a Application
dotnet add reference ../../Core/DConceptos.Application/DConceptos.Application.csproj

# Agregar referencia a Infrastructure
dotnet add reference ../../Infrastructure/DConceptos.Infrastructure/DConceptos.Infrastructure.csproj

cd ../../..
```

#### 1.7 Verificar estructura completa

```bash
# Listar proyectos de la solución
dotnet sln list
```

Deberías ver:

```
Proyecto(s)
-----------
src\Core\DConceptos.Domain\DConceptos.Domain.csproj
src\Core\DConceptos.Application\DConceptos.Application.csproj
src\Infrastructure\DConceptos.Infrastructure\DConceptos.Infrastructure.csproj
src\Presentation\DConceptos.API\DConceptos.API.csproj
```

**Diagrama de dependencias:**

```
API → Application → Domain
API → Infrastructure → Application → Domain
```

#### 1.8 Compilar para verificar

```bash
dotnet build

# Debe mostrar:
# Build succeeded.
#     0 Warning(s)
#     0 Error(s)
```

---

### Paso 2: Instalar Paquetes NuGet

#### 2.1 Domain Layer - NO necesita paquetes

```bash
# Domain debe ser PURO, sin dependencias externas
# Solo usa System.Collections.Generic, System.Linq, etc.
```

**Principio:** El dominio NUNCA debe depender de frameworks externos.

#### 2.2 Application Layer - Paquetes de lógica de aplicación

```bash
cd src/Core/DConceptos.Application

# MediatR (CQRS con Mediator Pattern)
dotnet add package MediatR --version 12.2.0

# FluentValidation (Validaciones declarativas)
dotnet add package FluentValidation --version 11.9.0
dotnet add package FluentValidation.DependencyInjectionExtensions --version 11.9.0

# AutoMapper (Mapeo de objetos)
dotnet add package AutoMapper --version 12.0.1
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1

cd ../../..
```

**¿Para qué sirve cada uno?**

- **MediatR**: Implementar CQRS sin acoplamiento directo
- **FluentValidation**: Validar Commands y Queries antes de ejecutarlos
- **AutoMapper**: Mapear Entidades → DTOs automáticamente

#### 2.3 Infrastructure Layer - Paquetes de tecnologías

```bash
cd src/Infrastructure/DConceptos.Infrastructure

# === PERSISTENCIA (PostgreSQL) ===
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore --version 8.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.0

# === MENSAJERÍA (RabbitMQ) ===
dotnet add package MassTransit --version 8.1.3
dotnet add package MassTransit.RabbitMQ --version 8.1.3

# === TRABAJOS PROGRAMADOS (Quartz) ===
dotnet add package Quartz --version 3.8.0
dotnet add package Quartz.Extensions.Hosting --version 3.8.0

# === ALMACENAMIENTO DE ARCHIVOS (Minio) ===
dotnet add package Minio --version 6.0.1

# === PAGOS (Stripe) ===
dotnet add package Stripe.net --version 43.0.0

# === LOGGING (Serilog) ===
dotnet add package Serilog.AspNetCore --version 8.0.0
dotnet add package Serilog.Sinks.Console --version 5.0.0
dotnet add package Serilog.Sinks.File --version 5.0.0
dotnet add package Serilog.Sinks.PostgreSQL --version 2.3.0

# === RESILIENCIA (Polly) ===
dotnet add package Polly --version 8.2.0
dotnet add package Microsoft.Extensions.Http.Polly --version 8.0.0

# === PROCESAMIENTO DE IMÁGENES ===
dotnet add package SixLabors.ImageSharp --version 3.1.0

# === GENERACIÓN DE PDFs ===
dotnet add package QuestPDF --version 2023.12.0

cd ../../..
```

**¿Por qué PostgreSQL en vez de SQL Server?**

- ✅ Gratuito y open source
- ✅ Excelente soporte de JSON
- ✅ Mejor rendimiento para concurrencia
- ✅ Funciona en Linux/Docker sin licencias

**¿Por qué RabbitMQ?**

- ✅ Message broker maduro y confiable
- ✅ MassTransit tiene excelente integración
- ✅ Retry automático y Dead Letter Queues

**¿Por qué Minio?**

- ✅ Compatible con API S3 de AWS
- ✅ Self-hosted (control total)
- ✅ Perfecto para desarrollo local

#### 2.4 API Layer - Paquetes de presentación

```bash
cd src/Presentation/DConceptos.API

# JWT Authentication
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 8.0.0
dotnet add package System.IdentityModel.Tokens.Jwt --version 7.0.0

# SignalR (ya incluido en ASP.NET Core 8)

# Swagger (ya incluido en template webapi)

# Health Checks
dotnet add package AspNetCore.HealthChecks.Npgsql --version 7.0.0
dotnet add package AspNetCore.HealthChecks.Rabbitmq --version 7.0.0

cd ../../..
```

#### 2.5 Compilar todo nuevamente

```bash
dotnet restore
dotnet build

# Ahora puede tardar más por los paquetes descargados
```

---

### Paso 3: Configurar Servicios Externos con Docker

#### 3.1 Crear archivo docker-compose.yml

En la raíz del proyecto (`DConceptos/`), crear archivo `docker-compose.yml`:

```yaml
version: "3.8"

services:
  # ===== POSTGRESQL =====
  postgres:
    image: postgres:15-alpine
    container_name: dconceptos-postgres
    environment:
      POSTGRES_USER: postgres
      POSTGRES_PASSWORD: admin123
      POSTGRES_DB: dconceptos
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U postgres"]
      interval: 10s
      timeout: 5s
      retries: 5

  # ===== RABBITMQ =====
  rabbitmq:
    image: rabbitmq:3.12-management-alpine
    container_name: dconceptos-rabbitmq
    environment:
      RABBITMQ_DEFAULT_USER: admin
      RABBITMQ_DEFAULT_PASS: admin123
    ports:
      - "5672:5672" # Puerto AMQP (MassTransit)
      - "15672:15672" # UI Management (http://localhost:15672)
    volumes:
      - rabbitmq_data:/var/lib/rabbitmq
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD", "rabbitmq-diagnostics", "ping"]
      interval: 10s
      timeout: 5s
      retries: 5

  # ===== MINIO (S3-compatible) =====
  minio:
    image: minio/minio:latest
    container_name: dconceptos-minio
    command: server /data --console-address ":9001"
    environment:
      MINIO_ROOT_USER: minioadmin
      MINIO_ROOT_PASSWORD: minioadmin123
    ports:
      - "9000:9000" # API (código se conecta aquí)
      - "9001:9001" # Consola web (http://localhost:9001)
    volumes:
      - minio_data:/data
    networks:
      - dconceptos-network
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:9000/minio/health/live"]
      interval: 10s
      timeout: 5s
      retries: 5

  # ===== PGADMIN (Opcional - UI para PostgreSQL) =====
  pgadmin:
    image: dpage/pgadmin4:latest
    container_name: dconceptos-pgadmin
    environment:
      PGADMIN_DEFAULT_EMAIL: admin@dconceptos.com
      PGADMIN_DEFAULT_PASSWORD: admin123
    ports:
      - "5050:80" # http://localhost:5050
    depends_on:
      - postgres
    networks:
      - dconceptos-network

volumes:
  postgres_data:
  rabbitmq_data:
  minio_data:

networks:
  dconceptos-network:
    driver: bridge
```

**¿Qué hace cada servicio?**

**PostgreSQL:**

- Base de datos principal
- Puerto 5432 para conexiones desde la API
- Datos persisten en volumen `postgres_data`

**RabbitMQ:**

- Message broker para MassTransit
- Puerto 5672 para AMQP (mensajes)
- Puerto 15672 para UI de gestión
- User: admin / Password: admin123

**Minio:**

- Almacenamiento de archivos (S3-compatible)
- Puerto 9000 para API
- Puerto 9001 para consola web
- User: minioadmin / Password: minioadmin123

**pgAdmin:**

- Interfaz visual para PostgreSQL
- Puerto 5050 para acceso web
- Email: admin@dconceptos.com / Password: admin123

#### 3.2 Iniciar servicios

```bash
# Iniciar todos los contenedores
docker-compose up -d

# Verificar que estén corriendo
docker ps

# Deberías ver 4 contenedores:
# - dconceptos-postgres
# - dconceptos-rabbitmq
# - dconceptos-minio
# - dconceptos-pgadmin
```

#### 3.3 Verificar conectividad

**PostgreSQL:**

```bash
# Conectar desde línea de comandos
docker exec -it dconceptos-postgres psql -U postgres -d dconceptos

# Debe conectar y mostrar:
# psql (15.x)
# Type "help" for help.
# dconceptos=#

# Salir con: \q
```

**RabbitMQ:**

```
Abrir navegador: http://localhost:15672
User: admin
Password: admin123

Debe mostrar dashboard con colas vacías (normal al inicio)
```

**Minio:**

```
Abrir navegador: http://localhost:9001
User: minioadmin
Password: minioadmin123

1. Click "Buckets" → "Create Bucket"
2. Crear estos buckets:
   - solicitudes
   - entregables
   - anexos-actividades
   - recibos
```

**pgAdmin (Opcional):**

```
Abrir navegador: http://localhost:5050
Email: admin@dconceptos.com
Password: admin123

Para conectar a PostgreSQL:
1. Click derecho en "Servers" → "Register" → "Server..."
2. General tab:
   - Name: DConceptos Local
3. Connection tab:
   - Host: postgres (nombre del servicio en Docker)
   - Port: 5432
   - Username: postgres
   - Password: admin123
4. Save

Debe conectar y mostrar la base de datos dconceptos
```

---

### Paso 4: Configurar appsettings.json

En `src/Presentation/DConceptos.API/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  "AllowedHosts": "*",

  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dconceptos;Username=postgres;Password=admin123;Include Error Detail=true"
  },

  "JwtSettings": {
    "Secret": "TU_SECRET_KEY_MUY_SEGURA_MINIMO_32_CARACTERES_AQUI",
    "Issuer": "DConceptos.API",
    "Audience": "DConceptos.Client",
    "ExpirationMinutes": 1440
  },

  "Minio": {
    "Endpoint": "localhost:9000",
    "AccessKey": "minioadmin",
    "SecretKey": "minioadmin123",
    "UseSSL": false
  },

  "RabbitMq": {
    "Host": "localhost",
    "Port": 5672,
    "Username": "admin",
    "Password": "admin123"
  },

  "Stripe": {
    "PublishableKey": "pk_test_YOUR_KEY_HERE",
    "SecretKey": "sk_test_YOUR_KEY_HERE"
  },

  "Firebase": {
    "ServerKey": "YOUR_FIREBASE_SERVER_KEY"
  }
}
```

**⚠️ SEGURIDAD:**

```
❌ NUNCA hacer commit de este archivo con credenciales reales
✅ Usar Azure KeyVault, AWS Secrets Manager o variables de entorno en producción
✅ Agregar appsettings.Production.json al .gitignore
```

---

## ✅ RESUMEN DE LA PARTE 1

Has completado:

✅ **Comprensión completa** de Clean Architecture y sus 4 capas
✅ **Estructura de solución** creada con proyectos separados por responsabilidad
✅ **Paquetes NuGet** instalados en cada capa
✅ **Referencias entre proyectos** configuradas correctamente
✅ **Servicios externos** (PostgreSQL, RabbitMQ, Minio) corriendo en Docker
✅ **Configuración inicial** lista en appsettings.json

**Estado actual del proyecto:**

```
DConceptos/
├── src/
│   ├── Core/
│   │   ├── DConceptos.Domain/         ✅ Creado (sin código aún)
│   │   └── DConceptos.Application/    ✅ Creado + Paquetes (MediatR, FluentValidation)
│   ├── Infrastructure/
│   │   └── DConceptos.Infrastructure/ ✅ Creado + Paquetes (EF Core, MassTransit, etc.)
│   └── Presentation/
│       └── DConceptos.API/            ✅ Creado + Paquetes (JWT, SignalR)
├── docker-compose.yml                 ✅ Servicios corriendo
└── DConceptos.sln                     ✅ Referencias configuradas
```

**Servicios funcionando:**

- ✅ PostgreSQL en puerto 5432
- ✅ RabbitMQ en puerto 5672 (UI: 15672)
- ✅ Minio en puerto 9000 (UI: 9001)
- ✅ pgAdmin en puerto 5050

---

## ⏭️ PRÓXIMOS PASOS - PARTE 2

En la **PARTE 2** crearemos el **Domain Layer completo**:

1. 🔵 **Clase Base**: `BaseEntity`, `AggregateRoot`, `ValueObject`
2. 🔵 **Value Objects**: `Money`, `DateRange`, `Address`
3. 🔵 **Enums**: Todos los estados y tipos del sistema
4. 🔵 **Entidades Ricas** con comportamiento:
   - `User`
   - `Solicitud` (con máquina de estados)
   - `Proyecto` (raíz de agregado)
   - `ProyectoFase`, `ProyectoSubfase`
   - `Entregable`
   - `Obra` (raíz de agregado)
   - `ActividadObra`, `CortePago`
   - `Chat`, `MensajeChat`
   - `Factura`, `ItemFactura`, `TransaccionPago`
   - `Notificacion`
5. 🔵 **Domain Events**: Todos los eventos publicables
6. 🔵 **Domain Exceptions**: Excepciones específicas del negocio
7. 🔵 **Result Pattern**: Implementación completa de manejo de errores

¿Deseas continuar con la **PARTE 2**? 🚀
