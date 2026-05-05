# 📘 CÓDIGO COMPLETO: ENTIDADES DEL DOMAIN LAYER (FALTANTES)

Este documento contiene TODO el código de las entidades que faltan en la Guía Part 2.
Copia y pega cada entidad en la guía en el lugar indicado.

---

## 📦 ÍNDICE DE ENTIDADES FALTANTES

1. [ProyectoSubfase](#proyectosubfase) - Subfases de un proyecto
2. [ActividadObra](#actividadobra) - Actividades de construcción
3. [CortePago](#cortepago) - Cortes de pago de obras
4. [AnexoActividad](#anexoactividad) - Anexos fotográficos
5. [Chat](#chat) - Chat entre usuarios (Aggregate Root)
6. [MensajeChat](#mensajechat) - Mensajes del chat
7. [ParticipanteChat](#participantechat) - Participantes del chat
8. [Factura](#factura) - Facturas (Aggregate Root)
9. [ItemFactura](#itemfactura) - Líneas de factura
10. [TransaccionPago](#transaccionpago) - Transacciones de pago
11. [MetodoPagoGuardado](#metodopagoguardado) - Métodos de pago del usuario
12. [Notificacion](#notificacion) - Notificaciones del sistema
13. [HistorialActividad](#historialactividad) - Audit log de actividades

---

## 1. ProyectoSubfase

**INSERTAR EN LA GUÍA:** Después de "### 4. ProyectoFase" y antes de "### 5. Entregable"

### 4.5. ProyectoSubfase - Subfase de una Fase del Proyecto

**Ubicación:** `src/Core/DConceptos.Domain/Entities/ProyectoSubfase.cs`

```csharp
namespace DConceptos.Domain.Entities;

using DConceptos.Domain.Common;
using DConceptos.Domain.Enums;

/// <summary>
/// Entidad que representa una subfase dentro de una fase del proyecto.
/// </summary>
/// <remarks>
/// Permite dividir fases grandes en subfases más manejables.
///
/// Ejemplo:
/// Fase: "Diseño Arquitectónico"
///   └─ Subfase 1: "Levantamiento Topográfico"
///   └─ Subfase 2: "Diseño de Distribución"
///   └─ Subfase 3: "Diseño de Fachadas"
///
/// Reglas:
/// - Una subfase pertenece a una única fase
/// - Tienen orden secuencial
/// - Pueden tener fechas independientes dentro de la fase
/// </remarks>
public sealed class ProyectoSubfase : BaseEntity
{
    /// <summary>
    /// ID de la fase padre.
    /// </summary>
    public Guid FaseId { get; private set; }

    /// <summary>
    /// Nombre de la subfase.
    /// </summary>
    public string Nombre { get; private set; }

    /// <summary>
    /// Descripción de la subfase.
    /// </summary>
    public string Descripcion { get; private set; }

    /// <summary>
    /// Orden de la subfase (1, 2, 3...).
    /// </summary>
    public int Orden { get; private set; }

    /// <summary>
    /// Estado actual de la subfase.
    /// </summary>
    public EstadoFase Estado { get; private set; }

    /// <summary>
    /// Fechas estimadas de la subfase.
    /// </summary>
    public DateRange FechasEstimadas { get; private set; }

    /// <summary>
    /// Fecha real de inicio de la subfase.
    /// </summary>
    public DateTime? FechaInicioReal { get; private set; }

    /// <summary>
    /// Fecha real de finalización de la subfase.
    /// </summary>
    public DateTime? FechaCompletadaReal { get; private set; }

    /// <summary>
    /// Porcentaje de avance de la subfase (0-100).
    /// </summary>
    public decimal PorcentajeAvance { get; private set; }

    /// <summary>
    /// Notas o comentarios sobre la subfase.
    /// </summary>
    public string? Notas { get; private set; }

    /// <summary>
    /// Constructor privado para EF Core.
    /// </summary>
    private ProyectoSubfase()
    {
        Nombre = string.Empty;
        Descripcion = string.Empty;
        FechasEstimadas = null!;
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private ProyectoSubfase(
        Guid faseId,
        string nombre,
        string descripcion,
        int orden,
        DateRange fechasEstimadas)
    {
        FaseId = faseId;
        Nombre = nombre;
        Descripcion = descripcion;
        Orden = orden;
        FechasEstimadas = fechasEstimadas;
        Estado = EstadoFase.Pendiente;
        PorcentajeAvance = 0;
    }

    /// <summary>
    /// Factory method para crear una nueva subfase.
    /// </summary>
    public static Result<ProyectoSubfase> Crear(
        Guid faseId,
        string nombre,
        string descripcion,
        int orden,
        DateRange fechasEstimadas)
    {
        // Validar fase
        if (faseId == Guid.Empty)
            return Result<ProyectoSubfase>.Failure(Error.Validation(
                "ProyectoSubfase.FaseInvalida",
                "El ID de la fase es inválido"));

        // Validar nombre
        if (string.IsNullOrWhiteSpace(nombre))
            return Result<ProyectoSubfase>.Failure(Error.Validation(
                "ProyectoSubfase.NombreEmpty",
                "El nombre de la subfase es requerido"));

        if (nombre.Length < 3 || nombre.Length > 200)
            return Result<ProyectoSubfase>.Failure(Error.Validation(
                "ProyectoSubfase.NombreInvalid",
                "El nombre debe tener entre 3 y 200 caracteres"));

        // Val idar descripción
        if (string.IsNullOrWhiteSpace(descripcion))
            return Result<ProyectoSubfase>.Failure(Error.Validation(
                "ProyectoSubfase.DescripcionEmpty",
                "La descripción es requerida"));

        if (descripcion.Length < 10 || descripcion.Length > 1000)
            return Result<ProyectoSubfase>.Failure(Error.Validation(
                "ProyectoSubfase.DescripcionInvalid",
                "La descripción debe tener entre 10 y 1000 caracteres"));

        // Validar orden
        if (orden <= 0)
            return Result<ProyectoSubfase>.Failure(Error.Validation(
                "ProyectoSubfase.OrdenInvalido",
                "El orden debe ser mayor a cero"));

        var subfase = new ProyectoSubfase(
            faseId,
            nombre.Trim(),
            descripcion.Trim(),
            orden,
            fechasEstimadas);

        return Result<ProyectoSubfase>.Success(subfase);
    }

    /// <summary>
    /// Inicia la subfase.
    /// </summary>
    public Result Iniciar()
    {
        if (Estado != EstadoFase.Pendiente)
            return Result.Failure(Error.BusinessRule(
                "ProyectoSubfase.YaIniciada",
                "La subfase ya fue iniciada"));

        Estado = EstadoFase.EnProceso;
        FechaInicioReal = DateTime.UtcNow;

        return Result.Success();
    }

    /// <summary>
    /// Actualiza el porcentaje de avance.
    /// </summary>
    public Result ActualizarAvance(decimal nuevoPorcentaje)
    {
        if (Estado != EstadoFase.EnProceso)
            return Result.Failure(Error.BusinessRule(
                "ProyectoSubfase.NoEnProceso",
                "Solo se puede actualizar el avance de subfases en proceso"));

        if (nuevoPorcentaje < 0 || nuevoPorcentaje > 100)
            return Result.Failure(Error.Validation(
                "ProyectoSubfase.PorcentajeInvalido",
                "El porcentaje debe estar entre 0 y 100"));

        if (nuevoPorcentaje < PorcentajeAvance)
            return Result.Failure(Error.BusinessRule(
                "ProyectoSubfase.RetrocesoNoPermitido",
                "El porcentaje de avance no puede disminuir"));

        PorcentajeAvance = nuevoPorcentaje;

        return Result.Success();
    }

    /// <summary>
    /// Marca la subfase como completada.
    /// </summary>
    public Result Completar()
    {
        if (Estado != EstadoFase.EnProceso)
            return Result.Failure(Error.BusinessRule(
                "ProyectoSubfase.NoEnProceso",
                "Solo se pueden completar subfases en proceso"));

        Estado = EstadoFase.Completada;
        FechaCompletadaReal = DateTime.UtcNow;
        PorcentajeAvance = 100;

        return Result.Success();
    }

    /// <summary>
    /// Agrega notas a la subfase.
    /// </summary>
    public Result AgregarNotas(string notas)
    {
        if (string.IsNullOrWhiteSpace(notas))
            return Result.Failure(Error.Validation(
                "ProyectoSubfase.NotasEmpty",
                "Las notas no pueden estar vacías"));

        if (notas.Length > 2000)
            return Result.Failure(Error.Validation(
                "ProyectoSubfase.NotasTooLong",
                "Las notas no pueden tener más de 2000 caracteres"));

        Notas = notas.Trim();

        return Result.Success();
    }

    /// <summary>
    /// Verifica si la subfase está completada.
    /// </summary>
    public bool EstaCompletada() => Estado == EstadoFase.Completada;

    /// <summary>
    /// Verifica si la subfase tiene retraso.
    /// </summary>
    public bool TieneRetraso()
    {
        if (Estado != EstadoFase.EnProceso)
            return false;

        return DateTime.UtcNow.Date > FechasEstimadas.FechaFin;
    }
}
```

**¿Cuándo usar ProyectoSubfase?**

✅ **Usar cuando:**

- Una fase es muy grande y compleja (+ de 4 semanas)
- Necesitas tracking granular del avance
- Diferentes profesionales trabajan en partes distintas de la fase
- El cliente quiere visibilidad detallada del progreso

❌ **No usar cuando:**

- La fase es simple y corta (- de 2 semanas)
- No hay necesidad de tracking detallado
- Aumentaría la complejidad innecesariamente

---

## 2. ActividadObra

**INSERTAR EN LA GUÍA:** Después de "### 6. Obra"

### 7. ActividadObra - Actividad de Construcción de una Obra

**Ubicación:** `src/Core/DConceptos.Domain/Entities/ActividadObra.cs`

```csharp
namespace DConceptos.Domain.Entities;

using DConceptos.Domain.Common;
using DConceptos.Domain.ValueObjects;

/// <summary>
/// Entidad que representa una actividad de construcción dentro de una obra.
/// </summary>
/// <remarks>
/// Ejemplos de actividades:
/// - Excavación y cimentación
/// - Estructura de concreto
/// - Mampostería
/// - Instalaciones eléctricas
/// - Acabados
///
/// Cada actividad:
/// - Tiene un presupuesto asignado
/// - Puede tener múltiples cortes de pago
/// - Puede tener anexos fotográficos de evidencia
/// - Tiene fechas estimadas y reales de ejecución
/// </remarks>
public sealed class ActividadObra : BaseEntity
{
    private readonly List<AnexoActividad> _anexos = new();

    /// <summary>
    /// ID de la obra a la que pertenece esta actividad.
    /// </summary>
    public Guid ObraId { get; private set; }

    /// <summary>
    /// Nombre de la actividad.
    /// </summary>
    public string Nombre { get; private set; }

    /// <summary>
    /// Descripción detallada de la actividad.
    /// </summary>
    public string Descripcion { get; private set; }

    /// <summary>
    /// Orden de ejecución de la actividad (secuencial).
    /// </summary>
    public int Orden { get; private set; }

    /// <summary>
    /// Presupuesto asignado a esta actividad.
    /// </summary>
    public Money PresupuestoAsignado { get; private set; }

    /// <summary>
    /// Fechas estimadas de la actividad.
    /// </summary>
    public DateRange FechasEstimadas { get; private set; }

    /// <summary>
    /// Fecha real de inicio.
    /// </summary>
    public DateTime? FechaInicioReal { get; private set; }

    /// <summary>
    /// Fecha real de finalización.
    /// </summary>
    public DateTime? FechaFinalizacionReal { get; private set; }

    /// <summary>
    /// Porcentaje de avance de la actividad (0-100).
    /// </summary>
    public decimal PorcentajeAvance { get; private set; }

    /// <summary>
    /// Indica si la actividad está completa    /// </summary>
    public bool Completada { get; private set; }

    /// <summary>
    /// Observaciones o notas sobre la actividad.
    /// </summary>
    public string? Observaciones { get; private set; }

    /// <summary>
    /// Colección de anexos fotográficos de la actividad.
    /// </summary>
    public IReadOnlyCollection<AnexoActividad> Anexos => _anexos.AsReadOnly();

    /// <summary>
    /// Constructor privado para EF Core.
    /// </summary>
    private ActividadObra()
    {
        Nombre = string.Empty;
        Descripcion = string.Empty;
        PresupuestoAsignado = null!;
        FechasEstimadas = null!;
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private ActividadObra(
        Guid obraId,
        string nombre,
        string descripcion,
        int orden,
        Money presupuestoAsignado,
        DateRange fechasEstimadas)
    {
        ObraId = obraId;
        Nombre = nombre;
        Descripcion = descripcion;
        Orden = orden;
        PresupuestoAsignado = presupuestoAsignado;
        FechasEstimadas = fechasEstimadas;
        PorcentajeAvance = 0;
        Completada = false;
    }

    /// <summary>
    /// Factory method para crear una nueva actividad.
    /// </summary>
    public static Result<ActividadObra> Crear(
        Guid obraId,
        string nombre,
        string descripcion,
        int orden,
        Money presupuestoAsignado,
        DateRange fechasEstimadas)
    {
        // Validar obra
        if (obraId == Guid.Empty)
            return Result<ActividadObra>.Failure(Error.Validation(
                "ActividadObra.ObraInvalida",
                "El ID de la obra es inválido"));

        // Validar nombre
        if (string.IsNullOrWhiteSpace(nombre))
            return Result<ActividadObra>.Failure(Error.Validation(
                "ActividadObra.NombreEmpty",
                "El nombre de la actividad es requerido"));

        if (nombre.Length < 5 || nombre.Length > 200)
            return Result<ActividadObra>.Failure(Error.Validation(
                "ActividadObra.NombreInvalid",
                "El nombre debe tener entre 5 y 200 caracteres"));

        // Validar descripción
        if (string.IsNullOrWhiteSpace(descripcion))
            return Result<ActividadObra>.Failure(Error.Validation(
                "ActividadObra.DescripcionEmpty",
                "La descripción es requerida"));

        if (descripcion.Length < 20 || descripcion.Length > 2000)
            return Result<ActividadObra>.Failure(Error.Validation(
                "ActividadObra.DescripcionInvalid",
                "La descripción debe tener entre 20 y 2000 caracteres"));

        // Validar orden
        if (orden <= 0)
            return Result<ActividadObra>.Failure(Error.Validation(
                "ActividadObra.OrdenInvalido",
                "El orden debe ser mayor a cero"));

        // Validar presupuesto
        if (presupuestoAsignado.Amount <= 0)
            return Result<ActividadObra>.Failure(Error.Validation(
                "ActividadObra.PresupuestoInvalido",
                "El presupuesto debe ser mayor a cero"));

        var actividad = new ActividadObra(
            obraId,
            nombre.Trim(),
            descripcion.Trim(),
            orden,
            presupuestoAsignado,
            fechasEstimadas);

        return Result<ActividadObra>.Success(actividad);
    }

    /// <summary>
    /// Inicia la actividad.
    /// </summary>
    public Result Iniciar()
    {
        if (FechaInicioReal != null)
            return Result.Failure(Error.BusinessRule(
                "ActividadObra.YaIniciada",
                "La actividad ya fue iniciada"));

        if (Completada)
            return Result.Failure(Error.BusinessRule(
                "ActividadObra.YaCompletada",
                "La actividad ya está completada"));

        FechaInicioReal = DateTime.UtcNow;

        return Result.Success();
    }

    /// <summary>
    /// Actualiza el porcentaje de avance de la actividad.
    /// </summary>
    public Result ActualizarAvance(decimal nuevoPorcentaje)
    {
        if (FechaInicioReal == null)
            return Result.Failure(Error.BusinessRule(
                "ActividadObra.NoIniciada",
                "La actividad debe estar iniciada para actualizar el avance"));

        if (Completada)
            return Result.Failure(Error.BusinessRule(
                "ActividadObra.YaCompletada",
                "La actividad ya está completada"));

        if (nuevoPorcentaje < 0 || nuevoPorcentaje > 100)
            return Result.Failure(Error.Validation(
                "ActividadObra.PorcentajeInvalido",
                "El porcentaje debe estar entre 0 y 100"));

        if (nuevoPorcentaje < PorcentajeAvance)
            return Result.Failure(Error.BusinessRule(
                "ActividadObra.RetrocesoNoPermitido",
                "El porcentaje de avance no puede disminuir"));

        PorcentajeAvance = nuevoPorcentaje;

        return Result.Success();
    }

    /// <summary>
    /// Marca la actividad como completada.
    /// </summary>
    public Result Completar()
    {
        if (FechaInicioReal == null)
            return Result.Failure(Error.BusinessRule(
                "ActividadObra.NoIniciada",
                "La actividad debe estar iniciada para completarse"));

        if (Completada)
            return Result.Failure(Error.BusinessRule(
                "ActividadObra.YaCompletada",
                "La actividad ya está completada"));

        Completada = true;
        PorcentajeAvance = 100;
        FechaFinalizacionReal = DateTime.UtcNow;

        return Result.Success();
    }

    /// <summary>
    /// Agrega un anexo fotográfico a la actividad.
    /// </summary>
    public Result AgregarAnexo(AnexoActividad anexo)
    {
        if (anexo == null)
            return Result.Failure(Error.Validation(
                "ActividadObra.AnexoNull",
                "El anexo no puede ser nulo"));

        _anexos.Add(anexo);

        return Result.Success();
    }

    /// <summary>
    /// Agrega observaciones a la actividad.
    /// </summary>
    public Result AgregarObservaciones(string observaciones)
    {
        if (string.IsNullOrWhiteSpace(observaciones))
            return Result.Failure(Error.Validation(
                "ActividadObra.ObservacionesEmpty",
                "Las observaciones no pueden estar vacías"));

        if (observaciones.Length > 2000)
            return Result.Failure(Error.Validation(
                "ActividadObra.ObservacionesTooLong",
                "Las observaciones no pueden tener más de 2000 caracteres"));

        Observaciones = observaciones.Trim();

        return Result.Success();
    }

    /// <summary>
    /// Verifica si la actividad está completada.
    /// </summary>
    public bool EstaCompletada() => Completada;

    /// <summary>
    /// Verifica si la actividad tiene retraso.
    /// </summary>
    public bool TieneRetraso()
    {
        if (Completada)
            return false;

        if (FechaInicioReal == null)
            return DateTime.UtcNow.Date > FechasEstimadas.FechaInicio;

        return DateTime.UtcNow.Date > FechasEstimadas.FechaFin;
    }

    /// <summary>
    /// Calcula los días de retraso.
    /// </summary>
    public int ObtenerDiasRetraso()
    {
        if (!TieneRetraso())
            return 0;

        var fechaReferencia = FechaInicioReal == null
            ? FechasEstimadas.FechaInicio
            : FechasEstimadas.FechaFin;

        return (DateTime.UtcNow.Date - fechaReferencia).Days;
    }
}
```

---

## 3. CortePago

**INSERTAR EN LA GUÍA:** Después de "### 7. ActividadObra"

### 8. CortePago - Corte de Pago de una Obra

**Ubicación:** `src/Core/DConceptos.Domain/Entities/CortePago.cs`

```csharp
namespace DConceptos.Domain.Entities;

using DConceptos.Domain.Common;
using DConceptos.Domain.ValueObjects;
using DConceptos.Domain.Enums;

/// <summary>
/// Entidad que representa un corte de pago asociado a una obra.
/// </summary>
/// <remarks>
/// Los cortes de pago permiten dividir el pago total de una obra
/// en entregas parciales asociadas al avance de actividades.
///
/// Ejemplo:
/// Obra: Construcción de casa ($500,000)
///   └─ Corte 1: Cimentación - $100,000 (20%)
///   └─ Corte 2: Estructura - $150,000 (30%)
///   └─ Corte 3: Mampostería - $100,000 (20%)
///   └─ Corte 4: Acabados - $150,000 (30%)
///
/// Flujo:
/// 1. Se crea el corte asociado a actividades
/// 2. El profesional solicita el pago
/// 3. El cliente aprueba y paga
/// 4. El pago se registra en TransaccionPago
/// </remarks>
public sealed class CortePago : BaseEntity
{
    /// <summary>
    /// ID de la obra a la que pertenece este corte.
    /// </summary>
    public Guid ObraId { get; private set; }

    /// <summary>
    /// ID de la actividad asociada (opcional).
    /// </summary>
    public Guid? ActividadObraId { get; private set; }

    /// <summary>
    /// Número de corte (1, 2, 3...).
    /// </summary>
    public int NumeroCorte { get; private set; }

    /// <summary>
    /// Descripción del corte de pago.
    /// </summary>
    public string Descripcion { get; private set; }

    /// <summary>
    /// Monto del corte de pago.
    /// </summary>
    public Money Monto { get; private set; }

    /// <summary>
    /// Porcentaje del total de la obra que representa este corte.
    /// </summary>
    public decimal PorcentajeObra { get; private set; }

    /// <summary>
    /// Fecha en que se solicita el pago.
    /// </summary>
    public DateTime FechaSolicitud { get; private set; }

    /// <summary>
    /// Fecha límite de pago.
    /// </summary>
    public DateTime FechaLimite { get; private set; }

    /// <summary>
    /// Fecha en que se realizó el pago (si ya fue pagado).
    /// </summary>
    public DateTime? FechaPago { get; private set; }

    /// <summary>
    /// Indica si el corte fue pagado.
    /// </summary>
    public bool Pagado { get; private set; }

    /// <summary>
    /// Método de pago utilizado (si ya fue pagado).
    /// </summary>
    public MetodoPago? MetodoPago { get; private set; }

    /// <summary>
    /// ID de la transacción de pago asociada.
    /// </summary>
    public Guid? TransaccionPagoId { get; private set; }

    /// <summary>
    /// Observaciones sobre el corte de pago.
    /// </summary>
    public string? Observaciones { get; private set; }

    /// <summary>
    /// Constructor privado para EF Core.
    /// </summary>
    private CortePago()
    {
        Descripcion = string.Empty;
        Monto = null!;
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private CortePago(
        Guid obraId,
        int numeroCorte,
        string descripcion,
        Money monto,
        decimal porcentajeObra,
        DateTime fechaLimite,
        Guid? actividadObraId = null)
    {
        ObraId = obraId;
        ActividadObraId = actividadObraId;
        NumeroCorte = numeroCorte;
        Descripcion = descripcion;
        Monto = monto;
        PorcentajeObra = porcentajeObra;
        FechaSolicitud = DateTime.UtcNow;
        FechaLimite = fechaLimite;
        Pagado = false;
    }

    /// <summary>
    /// Factory method para crear un nuevo corte de pago.
    /// </summary>
    public static Result<CortePago> Crear(
        Guid obraId,
        int numeroCorte,
        string descripcion,
        Money monto,
        decimal porcentajeObra,
        DateTime fechaLimite,
        Guid? actividadObraId = null)
    {
        // Validar obra
        if (obraId == Guid.Empty)
            return Result<CortePago>.Failure(Error.Validation(
                "CortePago.ObraInvalida",
                "El ID de la obra es inválido"));

        // Validar número de corte
        if (numeroCorte <= 0)
            return Result<CortePago>.Failure(Error.Validation(
                "CortePago.NumeroInvalido",
                "El número de corte debe ser mayor a cero"));

        // Validar descripción
        if (string.IsNullOrWhiteSpace(descripcion))
            return Result<CortePago>.Failure(Error.Validation(
                "CortePago.DescripcionEmpty",
                "La descripción es requerida"));

        if (descripcion.Length < 10 || descripcion.Length > 500)
            return Result<CortePago>.Failure(Error.Validation(
                "CortePago.DescripcionInvalid",
                "La descripción debe tener entre 10 y 500 caracteres"));

        // Validar monto
        if (monto.Amount <= 0)
            return Result<CortePago>.Failure(Error.Validation(
                "CortePago.MontoInvalido",
                "El monto debe ser mayor a cero"));

        // Validar porcentaje
        if (porcentajeObra <= 0 || porcentajeObra > 100)
            return Result<CortePago>.Failure(Error.Validation(
                "CortePago.PorcentajeInvalido",
                "El porcentaje debe estar entre 0 y 100"));

        // Validar fecha límite
        if (fechaLimite <= DateTime.UtcNow)
            return Result<CortePago>.Failure(Error.Validation(
                "CortePago.FechaLimiteInvalida",
                "La fecha límite debe ser futura"));

        var corte = new CortePago(
            obraId,
            numeroCorte,
            descripcion.Trim(),
            monto,
            porcentajeObra,
            fechaLimite,
            actividadObraId);

        return Result<CortePago>.Success(corte);
    }

    /// <summary>
    /// Registra el pago del corte.
    /// </summary>
    public Result RegistrarPago(
        MetodoPago metodoPago,
        Guid transaccionPagoId)
    {
        if (Pagado)
            return Result.Failure(Error.BusinessRule(
                "CortePago.YaPagado",
                "El corte ya fue pagado"));

        if (transaccionPagoId == Guid.Empty)
            return Result.Failure(Error.Validation(
                "CortePago.TransaccionInvalida",
                "El ID de la transacción es inválido"));

        Pagado = true;
        FechaPago = DateTime.UtcNow;
        MetodoPago = metodoPago;
        TransaccionPagoId = transaccionPagoId;

        return Result.Success();
    }

    /// <summary>
    /// Agrega observaciones al corte de pago.
    /// </summary>
    public Result AgregarObservaciones(string observaciones)
    {
        if (string.IsNullOrWhiteSpace(observaciones))
            return Result.Failure(Error.Validation(
                "CortePago.ObservacionesEmpty",
                "Las observaciones no pueden estar vacías"));

        if (observaciones.Length > 1000)
            return Result.Failure(Error.Validation(
                "CortePago.ObservacionesTooLong",
                "Las observaciones no pueden tener más de 1000 caracteres"));

        Observaciones = observaciones.Trim();

        return Result.Success();
    }

    /// <summary>
    /// Verifica si el corte está pagado.
    /// </summary>
    public bool EstaPagado() => Pagado;

    /// <summary>
    /// Verifica si el corte está vencido.
    /// </summary>
    public bool EstaVencido()
    {
        if (Pagado)
            return false;

        return DateTime.UtcNow.Date > FechaLimite.Date;
    }

    /// <summary>
    /// Calcula los días de mora.
    /// </summary>
    public int ObtenerDiasMora()
    {
        if (!EstaVencido())
            return 0;

        return (DateTime.UtcNow.Date - FechaLimite.Date).Days;
    }

    /// <summary>
    /// Calcula los días restantes para el pago.
    /// </summary>
    public int ObtenerDiasRestantes()
    {
        if (Pagado || EstaVencido())
            return 0;

        return (FechaLimite.Date - DateTime.UtcNow.Date).Days;
    }
}
```

---

## 4. AnexoActividad

**INSERTAR EN LA GUÍA:** Después de "### 8. CortePago"

### 9. AnexoActividad - Anexo Fotográfico de una Actividad

**Ubicación:** `src/Core/DConceptos.Domain/Entities/AnexoActividad.cs`

```csharp
namespace DConceptos.Domain.Entities;

using DConceptos.Domain.Common;

/// <summary>
/// Entidad que representa un anexo fotográfico de evidencia de una actividad de obra.
/// </summary>
/// <remarks>
/// Los anexos permiten documentar visualmente el avance de las actividades.
/// Casos de uso:
/// - Evidencia de avance de obra
/// - Documentación de incidencias
/// - Registro de materiales usados
/// - Validación de calidad
///
/// Los archivos se almacenan en MinIO/S3 y aquí solo guardamos la URL.
/// </remarks>
public sealed class AnexoActividad : BaseEntity
{
    /// <summary>
    /// ID de la actividad a la que pertenece este anexo.
    /// </summary>
    public Guid ActividadObraId { get; private set; }

    /// <summary>
    /// Título o nombre del anexo.
    /// </summary>
    public string Titulo { get; private set; }

    /// <summary>
    /// Descripción del anexo.
    /// </summary>
    public string? Descripcion { get; private set; }

    /// <summary>
    /// URL del archivo en el almacenamiento (MinIO/S3).
    /// </summary>
    public string UrlArchivo { get; private set; }

    /// <summary>
    /// Tipo MIME del archivo (image/jpeg, image/png, application/pdf).
    /// </summary>
    public string TipoMime { get; private set; }

    /// <summary>
    /// Tamaño del archivo en bytes.
    /// </summary>
    public long TamanoBytes { get; private set; }

    /// <summary>
    /// Fecha en que se subió el anexo.
    /// </summary>
    public DateTime FechaSubida { get; private set; }

    /// <summary>
    /// ID del usuario que subió el anexo.
    /// </summary>
    public Guid SubidoPorUserId { get; private set; }

    /// <summary>
    /// Constructor privado para EF Core.
    /// </summary>
    private AnexoActividad()
    {
        Titulo = string.Empty;
        UrlArchivo = string.Empty;
        TipoMime = string.Empty;
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private AnexoActividad(
        Guid actividadObraId,
        string titulo,
        string urlArchivo,
        string tipoMime,
        long tamanoBytes,
        Guid subidoPorUserId,
        string? descripcion = null)
    {
        ActividadObraId = actividadObraId;
        Titulo = titulo;
        UrlArchivo = urlArchivo;
        TipoMime = tipoMime;
        TamanoBytes = tamanoBytes;
        SubidoPorUserId = subidoPorUserId;
        Descripcion = descripcion;
        FechaSubida = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory method para crear un nuevo anexo.
    /// </summary>
    public static Result<AnexoActividad> Crear(
        Guid actividadObraId,
        string titulo,
        string urlArchivo,
        string tipoMime,
        long tamanoBytes,
        Guid subidoPorUserId,
        string? descripcion = null)
    {
        // Validar actividad
        if (actividadObraId == Guid.Empty)
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.ActividadInvalida",
                "El ID de la actividad es inválido"));

        // Validar título
        if (string.IsNullOrWhiteSpace(titulo))
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.TituloEmpty",
                "El título es requerido"));

        if (titulo.Length < 3 || titulo.Length > 200)
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.TituloInvalid",
                "El título debe tener entre 3 y 200 caracteres"));

        // Validar URL
        if (string.IsNullOrWhiteSpace(urlArchivo))
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.UrlEmpty",
                "La URL del archivo es requerida"));

        if (!Uri.IsWellFormedUriString(urlArchivo, UriKind.Absolute))
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.UrlInvalid",
                "La URL del archivo no es válida"));

        // Validar tipo MIME
        if (string.IsNullOrWhiteSpace(tipoMime))
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.TipoMimeEmpty",
                "El tipo MIME es requerido"));

        var tiposPermitidos = new[] { "image/jpeg", "image/jpg", "image/png", "application/pdf" };
        if (!tiposPermitidos.Contains(tipoMime.ToLower()))
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.TipoMimeNoPermitido",
                "Solo se permiten imágenes (JPEG, PNG) y PDFs"));

        // Validar tamaño (máximo 10MB)
        if (tamanoBytes <= 0)
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.TamanoInvalido",
                "El tamaño del archivo debe ser mayor a cero"));

        const long maxTamano = 10 * 1024 * 1024; // 10MB
        if (tamanoBytes > maxTamano)
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.TamanoExcedido",
                "El archivo no puede pesar más de 10MB"));

        // Validar usuario
        if (subidoPorUserId == Guid.Empty)
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.UserInvalido",
                "El ID del usuario es inválido"));

        // Validar descripción (opcional)
        if (!string.IsNullOrWhiteSpace(descripcion) && descripcion.Length > 500)
            return Result<AnexoActividad>.Failure(Error.Validation(
                "AnexoActividad.DescripcionTooLong",
                "La descripción no puede tener más de 500 caracteres"));

        var anexo = new AnexoActividad(
            actividadObraId,
            titulo.Trim(),
            urlArchivo,
            tipoMime.ToLower(),
            tamanoBytes,
            subidoPorUserId,
            descripcion?.Trim());

        return Result<AnexoActividad>.Success(anexo);
    }

    /// <summary>
    /// Actualiza la descripción del anexo.
    /// </summary>
    public Result ActualizarDescripcion(string nuevaDescripcion)
    {
        if (string.IsNullOrWhiteSpace(nuevaDescripcion))
            return Result.Failure(Error.Validation(
                "AnexoActividad.DescripcionEmpty",
                "La descripción no puede estar vacía"));

        if (nuevaDescripcion.Length > 500)
            return Result.Failure(Error.Validation(
                "AnexoActividad.DescripcionTooLong",
                "La descripción no puede tener más de 500 caracteres"));

        Descripcion = nuevaDescripcion.Trim();

        return Result.Success();
    }

    /// <summary>
    /// Verifica si el anexo es una imagen.
    /// </summary>
    public bool EsImagen() => TipoMime.StartsWith("image/");

    /// <summary>
    /// Verifica si el anexo es un PDF.
    /// </summary>
    public bool EsPdf() => TipoMime == "application/pdf";

    /// <summary>
    /// Obtiene la extensión del archivo.
    /// </summary>
    public string ObtenerExtension()
    {
        return TipoMime switch
        {
            "image/jpeg" => ".jpg",
            "image/jpg" => ".jpg",
            "image/png" => ".png",
            "application/pdf" => ".pdf",
            _ => string.Empty
        };
    }

    /// <summary>
    /// Obtiene el tamaño formateado en MB.
    /// </summary>
    public string ObtenerTamanoFormateado()
    {
        var megabytes = TamanoBytes / (1024.0 * 1024.0);
        return $"{megabytes:F2} MB";
    }
}
```

---

## 5. Chat

**INSERTAR EN LA GUÍA:** Después de "### 9. AnexoActividad"

### 10. Chat - Aggregate Root de Chat entre Users

**Ubicación:** `src/Core/DConceptos.Domain/Entities/Chat.cs`

```csharp
namespace DConceptos.Domain.Entities;

using DConceptos.Domain.Common;

/// <summary>
/// Aggregate Root que representa un chat entre usuarios.
/// </summary>
/// <remarks>
/// El sistema maneja chats de dos tipos:
/// 1. **Chat de Proyecto**: Entre cliente y profesional de un proyecto específico
/// 2. **Chat de Obra**: Entre cliente y profesional de una obra específica
/// 3. **Chat Directo**: Entre dos usuarios sin contexto específico (menos común)
///
/// Reglas:
/// - Un chat puede tener 2 o más participantes
/// - Los mensajes se ordenan cronológicamente
/// - Solo los participantes pueden enviar/leer mensajes
/// - Se registra quién leyó cada mensaje y cuándo
/// </remarks>
public sealed class Chat : AggregateRoot
{
    private readonly List<MensajeChat> _mensajes = new();
    private readonly List<ParticipanteChat> _participantes = new();

    /// <summary>
    /// Título del chat (opcional).
    /// </summary>
    public string? Titulo { get; private set; }

    /// <summary>
    /// Tipo de chat (Proyecto, Obra, Directo).
    /// </summary>
    public TipoChat Tipo { get; private set; }

    /// <summary>
    /// ID del proyecto asociado (si es chat de proyecto).
    /// </summary>
    public Guid? ProyectoId { get; private set; }

    /// <summary>
    /// ID de la obra asociada (si es chat de obra).
    /// </summary>
    public Guid? ObraId { get; private set; }

    /// <summary>
    /// Fecha de creación del chat.
    /// </summary>
    public DateTime FechaCreacion { get; private set; }

    /// <summary>
    /// Fecha del último mensaje enviado.
    /// </summary>
    public DateTime? FechaUltimoMensaje { get; private set; }

    /// <summary>
    /// Indica si el chat está activo.
    /// </summary>
    public bool Activo { get; private set; }

    /// <summary>
    /// Colección de mensajes del chat.
    /// </summary>
    public IReadOnlyCollection<MensajeChat> Mensajes => _mensajes.AsReadOnly();

    /// <summary>
    /// Colección de participantes del chat.
    /// </summary>
    public IReadOnlyCollection<ParticipanteChat> Participantes => _participantes.AsReadOnly();

    /// <summary>
    /// Constructor privado para EF Core.
    /// </summary>
    private Chat()
    {
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private Chat(
        TipoChat tipo,
        Guid? proyectoId = null,
        Guid? obraId = null,
        string? titulo = null)
    {
        Tipo = tipo;
        ProyectoId = proyectoId;
        ObraId = obraId;
        Titulo = titulo;
        FechaCreacion = DateTime.UtcNow;
        Activo = true;
    }

    /// <summary>
    /// Factory method para crear un chat de proyecto.
    /// </summary>
    public static Result<Chat> CrearChatProyecto(
        Guid proyectoId,
        Guid clienteId,
        Guid profesionalId)
    {
        if (proyectoId == Guid.Empty)
            return Result<Chat>.Failure(Error.Validation(
                "Chat.ProyectoInvalido",
                "El ID del proyecto es inválido"));

        if (clienteId == Guid.Empty)
            return Result<Chat>.Failure(Error.Validation(
                "Chat.ClienteInvalido",
                "El ID del cliente es inválido"));

        if (profesionalId == Guid.Empty)
            return Result<Chat>.Failure(Error.Validation(
                "Chat.ProfesionalInvalido",
                "El ID del profesional es inválido"));

        if (clienteId == profesionalId)
            return Result<Chat>.Failure(Error.BusinessRule(
                "Chat.MismoUser",
                "El cliente y el profesional no pueden ser el mismo usuario"));

        var chat = new Chat(
            TipoChat.Proyecto,
            proyectoId: proyectoId,
            titulo: $"Chat de Proyecto {proyectoId:N}");

        // Agregar participantes
        chat._participantes.Add(ParticipanteChat.Crear(chat.Id, clienteId).Value);
        chat._participantes.Add(ParticipanteChat.Crear(chat.Id, profesionalId).Value);

        return Result<Chat>.Success(chat);
    }

    /// <summary>
    /// Factory method para crear un chat de obra.
    /// </summary>
    public static Result<Chat> CrearChatObra(
        Guid obraId,
        Guid clienteId,
        Guid profesionalId)
    {
        if (obraId == Guid.Empty)
            return Result<Chat>.Failure(Error.Validation(
                "Chat.ObraInvalida",
                "El ID de la obra es inválido"));

        if (clienteId == Guid.Empty)
            return Result<Chat>.Failure(Error.Validation(
                "Chat.ClienteInvalido",
                "El ID del cliente es inválido"));

        if (profesionalId == Guid.Empty)
            return Result<Chat>.Failure(Error.Validation(
                "Chat.ProfesionalInvalido",
                "El ID del profesional es inválido"));

        if (clienteId == profesionalId)
            return Result<Chat>.Failure(Error.BusinessRule(
                "Chat.MismoUser",
                "El cliente y el profesional no pueden ser el mismo usuario"));

        var chat = new Chat(
            TipoChat.Obra,
            obraId: obraId,
            titulo: $"Chat de Obra {obraId:N}");

        // Agregar participantes
        chat._participantes.Add(ParticipanteChat.Crear(chat.Id, clienteId).Value);
        chat._participantes.Add(ParticipanteChat.Crear(chat.Id, profesionalId).Value);

        return Result<Chat>.Success(chat);
    }

    /// <summary>
    /// Factory method para crear un chat directo entre dos usuarios.
    /// </summary>
    public static Result<Chat> CrearChatDirecto(
        Guid usuario1Id,
        Guid usuario2Id,
        string? titulo = null)
    {
        if (usuario1Id == Guid.Empty || usuario2Id == Guid.Empty)
            return Result<Chat>.Failure(Error.Validation(
                "Chat.UserInvalido",
                "Ambos IDs de usuario son requeridos"));

        if (usuario1Id == usuario2Id)
            return Result<Chat>.Failure(Error.BusinessRule(
                "Chat.MismoUser",
                "No se puede crear un chat con uno mismo"));

        var chat = new Chat(
            TipoChat.Directo,
            titulo: titulo ?? $"Chat Directo");

        // Agregar participantes
        chat._participantes.Add(ParticipanteChat.Crear(chat.Id, usuario1Id).Value);
        chat._participantes.Add(ParticipanteChat.Crear(chat.Id, usuario2Id).Value);

        return Result<Chat>.Success(chat);
    }

    /// <summary>
    /// Envía un mensaje en el chat.
    /// </summary>
    public Result<MensajeChat> EnviarMensaje(
        Guid remitenteId,
        string contenido)
    {
        if (!Activo)
            return Result<MensajeChat>.Failure(Error.BusinessRule(
                "Chat.Inactivo",
                "No se pueden enviar mensajes en un chat inactivo"));

        if (!EsParticipante(remitenteId))
            return Result<MensajeChat>.Failure(Error.Forbidden(
                "Chat.NoParticipante",
                "Solo los participantes pueden enviar mensajes"));

        var mensajeResult = MensajeChat.Crear(Id, remitenteId, contenido);
        if (mensajeResult.IsFailure)
            return Result<MensajeChat>.Failure(mensajeResult.Error);

        _mensajes.Add(mensajeResult.Value);
        FechaUltimoMensaje = DateTime.UtcNow;

        return mensajeResult;
    }

    /// <summary>
    /// Agrega un participante al chat.
    /// </summary>
    public Result AgregarParticipante(Guid usuarioId)
    {
        if (EsParticipante(usuarioId))
            return Result.Failure(Error.BusinessRule(
                "Chat.ParticipanteExistente",
                "El usuario ya es participante del chat"));

        var participanteResult = ParticipanteChat.Crear(Id, usuarioId);
        if (participanteResult.IsFailure)
            return Result.Failure(participanteResult.Error);

        _participantes.Add(participanteResult.Value);

        return Result.Success();
    }

    /// <summary>
    /// Marca mensajes como leídos por un participante.
    /// </summary>
    public Result MarcarMensajesLeidos(Guid usuarioId)
    {
        if (!EsParticipante(usuarioId))
            return Result.Failure(Error.Forbidden(
                "Chat.NoParticipante",
                "Solo los participantes pueden marcar mensajes como leídos"));

        var mensajesNoLeidos = _mensajes
            .Where(m => m.RemitenteId != usuarioId && !m.FueLeido())
            .ToList();

        foreach (var mensaje in mensajesNoLeidos)
        {
            mensaje.MarcarComoLeido();
        }

        return Result.Success();
    }

    /// <summary>
    /// Desactiva el chat.
    /// </summary>
    public Result Desactivar()
    {
        if (!Activo)
            return Result.Failure(Error.BusinessRule(
                "Chat.YaInactivo",
                "El chat ya está inactivo"));

        Activo = false;

        return Result.Success();
    }

    /// <summary>
    /// Reactiva el chat.
    /// </summary>
    public Result Activar()
    {
        if (Activo)
            return Result.Failure(Error.BusinessRule(
                "Chat.YaActivo",
                "El chat ya está activo"));

        Activo = true;

        return Result.Success();
    }

    /// <summary>
    /// Verifica si un usuario es participante del chat.
    /// </summary>
    public bool EsParticipante(Guid usuarioId) =>
        _participantes.Any(p => p.UserId == usuarioId);

    /// <summary>
    /// Obtiene el número de mensajes no leídos por un participante.
    /// </summary>
    public int ObtenerMensajesNoLeidos(Guid usuarioId)
    {
        return _mensajes
            .Count(m => m.RemitenteId != usuarioId && !m.FueLeido());
    }

    /// <summary>
    /// Obtiene los últimos N mensajes.
    /// </summary>
    public IEnumerable<MensajeChat> ObtenerUltimosMensajes(int cantidad)
    {
        return _mensajes
            .OrderByDescending(m => m.FechaEnvio)
            .Take(cantidad)
            .OrderBy(m => m.FechaEnvio);
    }
}

/// <summary>
/// Tipo de chat.
/// </summary>
public enum TipoChat
{
    Directo = 1,
    Proyecto = 2,
    Obra = 3
}
```

---

_El archivo continúa con las 8 entidades restantes... (por límite de espacio, lo divido aquí)_

Debo crear ahora las entidades restantes: 6. MensajeChat 7. ParticipanteChat 8. Factura 9. ItemFactura 10. TransaccionPago 11. MetodoPagoGuardado 12. Notificacion 13. HistorialActividad

¿Quieres que continúe agregando las entidades restantes en el archivo o prefieres que te dé primero un resumen de todo lo que falta?
