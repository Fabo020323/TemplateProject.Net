using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.Events.RequestQuote;

namespace DConceptos_APK.Domain.Entities;

public sealed class RequestQuote: BaseEntity
{
    public Topic Topic { get; private set; }
    public Places Place { get; private set; }
    public Locals Local { get; private set; }
    public Space Space { get; private set; }
    public Ubication Ubication { get; private set; }
    public ArchitecturalStyle ArchitecturalStyle { get; private set; }
    private readonly List<SpecialityToBeHired> _specialities = new();
    public IReadOnlyCollection<SpecialityToBeHired> Specialities => _specialities.AsReadOnly();

    private readonly List<ProjectPhase> _phases = new();
    public IReadOnlyCollection<ProjectPhase> Phases => _phases.AsReadOnly();

    public string? ReferenceImage { get; private set; }
    public double Price { get; private set; }
    public User Cliente { get; private set; }
    public User? Technical { get; private set; }
    public RequestState RequestState { get; private set; }
    public string ReferenceNumber { get; private set; } = string.Empty;
    public string? RejectionReason { get; private set; }
    public DateTime? RejectedAt { get; private set; }
    public DateTime? ApprovedAt { get; private set; }

    public bool InspectedByTechnician { get; private set; }

    /// <summary>
    /// Constructor privado sin parámetros para Entity Framework Core.
    /// EF Core usa este constructor para hidratar entidades desde la base de datos.
    /// </summary>
    private RequestQuote()
    {
        // Inicializar propiedades requeridas con valores por defecto
        // EF Core las sobrescribirá al leer de la BD
        Cliente = null!;
        Technical = null!;
        ReferenceNumber = string.Empty;
        InspectedByTechnician = false;
    }

    /// <summary>
    /// Constructor privado con parámetros para la lógica de negocio.
    /// Solo se usa desde el método Create() (Factory Method).
    /// </summary>
    private RequestQuote(Topic topic, 
    double price, Places place, Locals local, Space space, Ubication ubicacion, 
    ArchitecturalStyle architecturalStyle, IEnumerable<SpecialityToBeHired> specialities, 
    IEnumerable<ProjectPhase> phases, string? referenceImage, User client, string referenceNumber)
    {
        Topic = topic;
        Price = price;
        Place = place;
        Local = local;
        Space = space;
        Ubication = ubicacion;
        ArchitecturalStyle = architecturalStyle;
        _specialities.AddRange(specialities);
        _phases.AddRange(phases);
        ReferenceImage = referenceImage;
        Cliente = client;
        ReferenceNumber = referenceNumber;
        RequestState = RequestState.Pendiente;
        InspectedByTechnician = false;
    }

    public static RequestQuote 
    Create(Topic topic, Places place, Locals local, Space space, Ubication ubicacion,
     ArchitecturalStyle architecturalStyle, IEnumerable<SpecialityToBeHired> specialities,
      IEnumerable<ProjectPhase> phases, double price, string? referenceImage, User client)
    {
         if (!string.IsNullOrWhiteSpace(referenceImage) && referenceImage.Length > 500)
            throw new InvalidValueException("REQUEST_QUOTE_REFERENCE_IMAGE_TOO_LONG",
                "La URL de la imagen de referencia no puede tener más de 500 caracteres");
        if (client == null)
            throw new InvalidValueException("REQUEST_QUOTE_USER_REQUIRED",
                "El usuario es obligatorio para crear una solicitud de cotización");
        if(!client.IsActive)
            throw new InvalidValueException("REQUEST_QUOTE_USER_INACTIVE",
                "El usuario proporcionado no está activo y no puede crear una solicitud de cotización");
        if (price <= 0)
            throw new InvalidValueException("REQUEST_QUOTE_INVALID_PRICE", "El precio debe ser mayor a 0");
        
        if (specialities == null || !specialities.Any())
            throw new InvalidValueException("REQUEST_QUOTE_NO_SPECIALITIES", 
                "Debe seleccionar al menos una especialidad");
        
        if (phases == null || !phases.Any())
            throw new InvalidValueException("REQUEST_QUOTE_NO_PHASES", 
                "Debe seleccionar al menos una fase del proyecto");
        
        // Validar que Space corresponda al Topic
        if (!RequestQuoteEnumExtensions.IsValidSpaceForTopic(topic, space))
            throw new InvalidValueException("REQUEST_QUOTE_INVALID_SPACE_FOR_TOPIC",
                $"El espacio seleccionado no corresponde al tema {topic}");
        
        // Validar que Local corresponda al Topic
        if (!RequestQuoteEnumExtensions.IsValidLocalForTopic(topic, local))
            throw new InvalidValueException("REQUEST_QUOTE_INVALID_LOCAL_FOR_TOPIC",
                $"El rango de locales seleccionado no corresponde al tema {topic}");
        
        var referenceNumber = GenerateReferenceNumber();
        var requestQuote = new RequestQuote(topic, price, place, local, space, ubicacion, 
            architecturalStyle, specialities, phases, referenceImage, client, referenceNumber);
        
        requestQuote.AddDomainEvent(new RequestQuoteCreatedEvent(requestQuote.Id, client.Id, price));
        
        return requestQuote;
    }

    /// <summary>
    /// Genera un número de referencia único para la solicitud.
    /// Formato: DC-YYYY-GUID
    /// </summary>
    private static string GenerateReferenceNumber()
    {
        var year = DateTime.UtcNow.Year;
        var uniqueId = Guid.NewGuid().ToString("N")[..8].ToUpper();
        return $"DC-{year}-{uniqueId}";
    }

    /// <summary>
    /// Marca la solicitud como "En Revisión".
    /// Solo puede realizarse desde estado Pendiente.
    /// </summary>
    public void MarkAsInReview()
    {
        if (RequestState != RequestState.Pendiente)
            throw new InvalidOperationException(
                $"No se puede marcar en revisión una solicitud en estado {RequestState}. Debe estar Pendiente.");
        
        RequestState = RequestState.EnRevision;
        AddDomainEvent(new RequestQuoteInReviewEvent(Id));
    }

    /// <summary>
    /// Aprueba la solicitud de cotización.
    /// Solo puede realizarse desde estado En Revisión.
    /// </summary>
    public void Approve()
    {
        if (RequestState != RequestState.EnRevision)
            throw new InvalidOperationException(
                $"No se puede aprobar una solicitud en estado {RequestState}. Debe estar En Revisión.");
        
        RequestState = RequestState.Aprobada;
        ApprovedAt = DateTime.UtcNow;
        AddDomainEvent(new RequestQuoteApprovedEvent(Id, Cliente.Id, Price));
    }

    /// <summary>
    /// Rechaza la solicitud de cotización con una razón específica.
    /// Puede realizarse desde cualquier estado excepto ya Rechazada.
    /// </summary>
    public void Reject(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidValueException("REQUEST_QUOTE_REJECTION_REASON_REQUIRED", 
                "Debe proporcionar una razón para el rechazo");
        
        if (reason.Length > 500)
            throw new InvalidValueException("REQUEST_QUOTE_REJECTION_REASON_TOO_LONG", 
                "La razón del rechazo no puede exceder los 500 caracteres");
        
        if (RequestState == RequestState.Rechazada)
            throw new InvalidOperationException("La solicitud ya está rechazada");
        
        RequestState = RequestState.Rechazada;
        RejectionReason = reason;
        RejectedAt = DateTime.UtcNow;
        AddDomainEvent(new RequestQuoteRejectedEvent(Id, Cliente.Id, reason));
    }

    /// <summary>
    /// Actualiza el precio de la solicitud.
    /// Solo puede realizarse en estado Pendiente o En Revisión.
    /// </summary>
    public void UpdatePrice(double newPrice)
    {
        if (RequestState != RequestState.Pendiente && RequestState != RequestState.EnRevision)
            throw new InvalidOperationException(
                "Solo se puede actualizar el precio en estado Pendiente o En Revisión");
        
        if (newPrice <= 0)
            throw new InvalidValueException("REQUEST_QUOTE_INVALID_PRICE", 
                "El precio debe ser mayor a 0");
        
        Price = newPrice;
    }

    /// <summary>
    /// Actualiza los datos principales de la solicitud.
    /// Solo puede realizarse en estado Pendiente o En Revisión.
    /// </summary>
    public void UpdateDetails(
        Topic? topic,
        Places? place,
        Locals? local,
        Space? space,
        Ubication? ubicacion,
        ArchitecturalStyle? architecturalStyle,
        bool inspectedByTechnician)
    {
        if (RequestState != RequestState.Pendiente && RequestState != RequestState.EnRevision)
            throw new InvalidOperationException(
                $"No se pueden actualizar los detalles en estado {RequestState}");
        if(topic == null && place == null && local == null && space == null && ubicacion == null && architecturalStyle == null)
            throw new InvalidValueException("REQUEST_QUOTE_NO_DETAILS",
                "Debe proporcionar al menos un detalle para actualizar la solicitud de cotización");
        if(topic.HasValue)
            Topic = topic.Value;
        if(place.HasValue)
            Place = place.Value;
        if(local.HasValue)
            Local = local.Value;
        if(space.HasValue)
            Space = space.Value;
        if(ubicacion.HasValue)
            Ubication = ubicacion.Value;
        if(architecturalStyle.HasValue)
            ArchitecturalStyle = architecturalStyle.Value;
        InspectedByTechnician = inspectedByTechnician;
    }

    /// <summary>
    /// Actualiza las especialidades seleccionadas.
    /// Solo en estado Pendiente o En Revisión, con al menos una especialidad.
    /// </summary>
    public void UpdateSpecialities(IEnumerable<SpecialityToBeHired> newSpecialities)
    {
        if (RequestState != RequestState.Pendiente && RequestState != RequestState.EnRevision)
            throw new InvalidOperationException(
                $"No se pueden actualizar las especialidades en estado {RequestState}");
        
        if (newSpecialities == null || !newSpecialities.Any())
            throw new InvalidValueException("REQUEST_QUOTE_NO_SPECIALITIES",
                "Debe seleccionar al menos una especialidad");
        
        _specialities.Clear();
        _specialities.AddRange(newSpecialities);
    }

    /// <summary>
    /// Actualiza las fases del proyecto.
    /// Solo en estado Pendiente o En Revisión, con al menos una fase.
    /// </summary>
    public void UpdatePhases(IEnumerable<ProjectPhase> newPhases)
    {
        if (RequestState != RequestState.Pendiente && RequestState != RequestState.EnRevision)
            throw new BusinessRuleViolationException("REQUEST_QUOTE_CANNOT_UPDATE_PHASES",
                $"No se pueden actualizar las fases en estado {RequestState}");
        
        if (newPhases == null || !newPhases.Any())
            throw new InvalidValueException("REQUEST_QUOTE_NO_PHASES",
                "Debe seleccionar al menos una fase del proyecto");
        
        _phases.Clear();
        _phases.AddRange(newPhases);
    }

    /// <summary>
    /// Actualiza la imagen de referencia.
    /// Solo puede realizarse en estado Pendiente o En Revisión.
    /// </summary>
    public void UpdateReferenceImage(string? newImageUrl)
    {
        if (RequestState != RequestState.Pendiente && RequestState != RequestState.EnRevision)
            throw new InvalidOperationException(
                $"No se puede actualizar la imagen en estado {RequestState}");
        
        if (!string.IsNullOrWhiteSpace(newImageUrl) && newImageUrl.Length > 500)
            throw new InvalidValueException("REQUEST_QUOTE_REFERENCE_IMAGE_TOO_LONG",
                "La URL de la imagen no puede tener más de 500 caracteres");
        
        ReferenceImage = newImageUrl;
    }
    /// <summary>
    /// Asigna un técnico profesional a la solicitud de cotización.
    /// </summary>
    /// <remarks>
    /// Reglas de negocio:
    /// - El técnico debe estar activo
    /// - El técnico debe tener rol de ProfesionalTecnico
    /// - Solo se puede asignar en estados Aprobada o EnRevision
    /// </remarks>
    public void AssignTechnician(User technician)
    {
        if (technician == null)
            throw new ArgumentNullException(nameof(technician));
        
        if (!technician.IsActive)
            throw new BusinessRuleViolationException(
                "REQUEST_QUOTE_TECHNICIAN_INACTIVE",
                "El técnico debe estar activo para ser asignado");
        
        if (technician.Rol != RolUser.ProfesionalTecnico)
            throw new BusinessRuleViolationException(
                "REQUEST_QUOTE_INVALID_TECHNICIAN_ROLE",
                "El usuario debe tener rol de ProfesionalTecnico");
        
        if (RequestState != RequestState.Aprobada && RequestState != RequestState.EnRevision)
            throw new InvalidOperationException(
                $"Solo se puede asignar técnico a solicitudes Aprobadas o En Revisión. Estado actual: {RequestState}");
        
        Technical = technician;
        
        AddDomainEvent(new RequestQuoteAssignTechnicianEvent(
            requestQuoteId: Id,
            referenceNumber: ReferenceNumber,
            technicianId: technician.Id,
            technicianEmail: technician.Email.Value,
            technicianName: technician.NombreCompleto.Value,
            clientId: Cliente.Id,
            clientEmail: Cliente.Email.Value,
            clientName: Cliente.NombreCompleto.Value));
    }

    public void UpdateEverithing(Topic? topic, 
    double? price, Places? place, Locals? local, Space? space, Ubication? ubicacion, 
    ArchitecturalStyle? architecturalStyle, IEnumerable<SpecialityToBeHired>? specialities, 
    IEnumerable<ProjectPhase>? phases, string? referenceImage, User? technician,  bool? inspectedByTechnician)
    {
        if(price.HasValue)
            UpdatePrice(price.Value);
        if(specialities != null)
            UpdateSpecialities(specialities);
        if(phases != null)
            UpdatePhases(phases);
        if(referenceImage != null)
            UpdateReferenceImage(referenceImage);
        if(technician != null)
            AssignTechnician(technician);
        if(topic.HasValue || place.HasValue || local.HasValue || space.HasValue || ubicacion.HasValue || architecturalStyle.HasValue || inspectedByTechnician.HasValue)
            UpdateDetails(topic, place, local, space, ubicacion, architecturalStyle, inspectedByTechnician ?? InspectedByTechnician);
    }

    /// <summary>
    /// Valida si la solicitud puede ser eliminada según su estado actual.
    /// </summary>
    /// <returns>
    /// Tupla con:
    /// - CanBeDeleted: Indica si el estado permite eliminación
    /// - RequiresProjectCheck: Si es true, Application debe verificar proyectos asociados
    /// - ErrorMessage: Mensaje de error si no se puede eliminar
    /// </returns>
    /// <remarks>
    /// REGLAS DE NEGOCIO:
    /// - Pendiente: Siempre se puede eliminar (no ha sido procesada)
    /// - EnRevision: Siempre se puede eliminar (en evaluación, no aprobada)
    /// - Rechazada: Siempre se puede eliminar (no generará proyecto)
    /// - Aprobada: Requiere verificación de proyectos asociados (delegado a Application)
    /// 
    /// Esta validación encapsula la lógica de negocio pura del dominio.
    /// La verificación de proyectos asociados es responsabilidad de Application (orquestación).
    /// </remarks>
    public (bool CanBeDeleted, bool RequiresProjectCheck, string? ErrorMessage) ValidateDeletion()
    {
        return RequestState switch
        {
            RequestState.Pendiente => (true, false, null),
            RequestState.EnRevision => (true, false, null),
            RequestState.Rechazada => (true, false, null),
            RequestState.Aprobada => (true, true, null), // Necesita verificación en Application
            _ => (false, false, $"No se puede eliminar una solicitud en estado {RequestState}")
        };
    }
    
}
