using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.Events.Project;

namespace DConceptos_APK.Domain.Entities;

public class Project: AggregateRoot
{
   // Identificación
    public string ReferenceIdProject { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    
    // Ubicación
    public string CompleteUbication { get; private set; } = string.Empty;
    public double AreaMetersSquared { get; private set; } // Corregido typo
    
    // Relaciones (FK en vez de navegación)
    public Guid RequestQuoteId { get; private set; }
    
    // Estado y fechas
    public EstadoProyecto Estado { get; private set; }
    public DateTime? EstimatedEndDate { get; private set; }
    public DateTime? ActualEndDate { get; private set; }
    
    // Archivado
    public bool IsArchived { get; private set; }
    public DateTime? ArchivedAt { get; private set; }
    public string? ArchiveReason { get; private set; }
    
    // Fases del proyecto
    private readonly List<PhaseProjectEntity> _phases = new(); // No nullable
    public IReadOnlyCollection<PhaseProjectEntity> Phases => _phases.AsReadOnly();
    
    // ========== CONSTRUCTORES ==========
    
    /// <summary>
    /// Constructor privado sin parámetros para Entity Framework Core.
    /// EF Core usa este constructor para hidratar entidades desde la base de datos.
    /// </summary>
    private Project()
    {
        IsArchived = false;
        Estado = EstadoProyecto.Activo;
    }
    
    /// <summary>
    /// Constructor privado con parámetros para la lógica de negocio.
    /// Solo se usa desde el método Create() (Factory Method).
    /// </summary>
    private Project(
        string referenceId,
        Guid requestQuoteId
       )
    {
        ReferenceIdProject = referenceId;
        Estado = EstadoProyecto.Activo;
        IsArchived = false;
        RequestQuoteId = requestQuoteId;
    }
    
    // ========== FACTORY METHOD ==========
    
    public static Project Create(
        RequestQuote requestQuote
        )
    {
        // VALIDACIONES
        if (requestQuote == null)
            throw new InvalidValueException("PROJECT_REQUEST_QUOTE_REQUIRED",
                "La solicitud de cotización es requerida");
        
        if (requestQuote.RequestState != RequestState.Aprobada)
            throw new InvalidOperationException(
                "Solo se pueden crear proyectos desde solicitudes aprobadas");

        var referenceId = GenerateReferenceId();
        
        var project = new Project(
            referenceId,
            requestQuote.Id);
        
        // Evento de dominio
        project.AddDomainEvent(new ProjectCreatedEvent(
            project.Id, 
            requestQuote.Cliente.Id));
        
        return project;
    }
     private static string GenerateReferenceId()
    {
        var year = DateTime.UtcNow.Year;
        var uniqueId = Guid.NewGuid().ToString("N")[..8].ToUpper();
        return $"PRJ-{year}-{uniqueId}";
    }
    
    /// <summary>
    /// Añade una nueva fase principal al proyecto.
    /// Valida que el proyecto no esté archivado y que la fase no exista ya.
    /// </summary>
    public void AddPhase(ProjectPhase projectPhase)
    {
        // Validar que la fase no sea ConstructionBudget (regla de negocio específica)
        if (projectPhase == ProjectPhase.ConstructionBudget)
            throw new BusinessRuleViolationException(
                "INVALID_PHASE",
                "No se puede asignar la fase de presupuesto de construcción a un proyecto, debe hacerlo en obra");
        
        // Validar que la fase no exista (ni como principal ni como subfase)
        var phaseExists = _phases.Any(phase => 
            phase.ProjectPhase == projectPhase ||
            phase.SubPhases.Any(subPhase => subPhase.ProjectPhase == projectPhase));
            
        if (phaseExists)
            throw new BusinessRuleViolationException(
                "PROJECT_PHASE_ALREADY_EXISTS",
                $"La fase '{projectPhase}' ya existe en el proyecto");
        
        // Crear y añadir la fase
        var newPhase = PhaseProjectEntity.Create(projectPhase, this.Id);
        _phases.Add(newPhase);
        
    
    }
    public void AddSubPhase(ProjectPhase parentPhase, ProjectPhase subPhase)
    {
        var parentPhaseEntity = _phases.FirstOrDefault(phase => phase.ProjectPhase == parentPhase);
        if (parentPhaseEntity == null)
            throw new BusinessRuleViolationException("PROJECT_PHASE_NOT_FOUND",
                "La fase principal no existe en el proyecto");
        var subPhaseEntity = PhaseProjectEntity.Create(subPhase, this.Id);
        var subPhaseExistsGlobally = _phases.Any(phase =>
        phase.ProjectPhase == subPhase ||
        phase.SubPhases.Any(sub => sub.ProjectPhase == subPhase));

    if (subPhaseExistsGlobally)
        throw new BusinessRuleViolationException(
            "PROJECT_PHASE_ALREADY_EXISTS",
            $"La fase '{subPhase}' ya existe en el proyecto");
        parentPhaseEntity.AddSubPhase(subPhaseEntity);
    }

    public void UpdateProject
    (	string? name,string? description,string? completeUbication,double? areaMetersSquared,  DateTime? estimatedEndDate, DateTime? actualEndDate)
    {
        if(!string.IsNullOrEmpty(name))
            Name = name;
        if(!string.IsNullOrEmpty(description))
            Description = description;
        if(!string.IsNullOrEmpty(completeUbication))
            CompleteUbication = completeUbication;
        if(areaMetersSquared.HasValue)
            AreaMetersSquared = areaMetersSquared.Value;
        if(estimatedEndDate.HasValue)
            EstimatedEndDate = estimatedEndDate.Value;
        if(actualEndDate.HasValue)
            ActualEndDate = actualEndDate.Value;
    }

    public void ArchiveOrDesarchiveProject(bool archive,string? reason)
    {
        if(archive == IsArchived)
            throw new BusinessRuleViolationException("PROJECT_OPERATION_NOT_POSIBLE","El proyecto ya se encuentra en ese estado");
        else
        {
            if (archive)
            {
                if(!string.IsNullOrEmpty(reason))
                    ArchiveProject(reason);
                else 
                    throw new BusinessRuleViolationException("PROJECT_REASON_IS_REQUITRED", "La razón es requerida para archivar el proyecto");
            }
            if(!archive)
                IsArchived = false;
        }
        
    }

    private void ArchiveProject(string reason)
    {
        if(IsArchived)
            throw new BusinessRuleViolationException("PROJECT_ALREADY_ARCHIVED",
                "El proyecto ya está archivado");
        if(string.IsNullOrEmpty(reason))
            throw new BusinessRuleViolationException("ARCHIVE_REASON_REQUIRED",
                "La razón de archivado es requerida");
        IsArchived = true;
        ArchivedAt = DateTime.UtcNow;
        ArchiveReason = reason;
    }
    /*
    Funcionalidad Cambiar Fase Actual del Proyecto:
        Descripción: Esta funcionalidad se va a encargar de completar la fase o subfase que se envíe , de este modo 
        aplicamos como abstracción que cerrar una fase o subfase equivale a pasar a la siguiente fase o subfase, 
        esto se hace para evitar que el cliente tenga que preocuparse por el orden de las fases y subfases, 
        y solo se encargue de cerrar la fase o subfase actual para pasar a la siguiente.
        -A partir del proyecto, entrar a la fase que se desea 
        - Validar que no esté completado ni archivado, ni cancelado
        - Revisar que la fase que se envía no haya sido completada ya
        -Validar que si es una fase principal, con subfases asignadas, sus subfases ya hayan sido completadas
    */
    public void ChangeCurrentPhase(PhaseProjectEntity phaseToComplete)
    {
        if(IsArchived || Estado == EstadoProyecto.Cancelado || Estado == EstadoProyecto.Completado )
            throw new BusinessRuleViolationException("PROJECT_PHASE_VIOLATION_BUSINESS_RULE"," Este proyecto no puede ser modificado");
        (bool isFather, PhaseProjectEntity? father, PhaseProjectEntity phaseFound)? phaseProjectExist = null;  
        foreach (var phase in _phases)
        {
            if(phase.Id == phaseToComplete.Id)
            {
                phaseProjectExist = (true, null, phase);
                break;
            }
            var subphase = phase.SubPhases.FirstOrDefault(sp => sp.Id == phaseToComplete.Id);
            if(subphase != null)
            {
                phaseProjectExist = (false, phase, subphase);
                break;
            }
        }
        if(phaseProjectExist == null)
            throw new NotFoundException("PROJECT_PHASE_NOT_FOUND","La fase especificada no existe en el proyecto");
        phaseToComplete.SetCompletePhase(phaseProjectExist.Value.isFather, phaseProjectExist.Value.father, phaseProjectExist.Value.phaseFound);
    }

    /// <summary>
    /// Valida si el proyecto puede ser eliminado según su estado actual.
    /// </summary>
    /// <returns>
    /// Tupla con:
    /// - CanBeDeleted: Indica si el estado permite eliminación
    /// - ErrorMessage: Mensaje de error si no se puede eliminar
    /// </returns>
    /// <remarks>
    /// REGLAS DE NEGOCIO:
    /// - NO se puede eliminar si está Completado (proyecto finalizado, debe preservarse)
    /// - SÍ se puede eliminar en cualquier otro estado (Activo, Cancelado, etc.)
    /// - Proyectos archivados SÍ pueden eliminarse (archivado != completado)
    /// 
    /// Esta validación encapsula la lógica de negocio pura del dominio.
    /// No requiere verificación de entidades relacionadas (las fases son parte del agregado).
    /// </remarks>
    public (bool CanBeDeleted, string? ErrorMessage) ValidateDeletion()
    {
        // No se puede eliminar un proyecto completado (regla de negocio)
        if (Estado == EstadoProyecto.Completado)
        {
            return (false, "No se puede eliminar un proyecto completado. " +
                          "Los proyectos completados deben preservarse por razones de auditoría e historial.");
        }

        // Se puede eliminar en cualquier otro estado
        return (true, null);
    }

    /// <summary>
    /// Cambia el estado del proyecto aplicando reglas de negocio estrictas.
    /// </summary>
    /// <param name="newState">Nuevo estado del proyecto</param>
    /// <returns>
    /// Tupla con:
    /// - CanChangeState: Indica si se puede cambiar de estado
    /// - RequiresDeletion: Si es true, el proyecto debe ser eliminado (estado Cancelado)
    /// - ErrorMessage: Mensaje de error si no se puede cambiar
    /// </returns>
    /// <remarks>
    /// REGLAS DE NEGOCIO:
    /// 1. INCREMENTAL: Solo se permite Activo(1) → Completado(2). No se puede retroceder.
    /// 2. CANCELADO: Si se cancela, se debe eliminar del sistema (no solo cambiar estado)
    /// 3. ARCHIVADO: Proyectos archivados no pueden cambiar de estado (usar desarchivar primero)
    /// 4. COMPLETADO: Todas las fases (principales y subfases) deben estar Completadas
    /// 5. MISMO ESTADO: No se puede cambiar al estado actual
    /// 
    /// Esta validación encapsula la lógica de negocio pura del dominio.
    /// Application se encargará de la orquestación (ej: eliminación si RequiresDeletion = true).
    /// </remarks>
    public (bool CanChangeState, bool RequiresDeletion, string? ErrorMessage) ValidateStateChange(EstadoProyecto newState)
    {
        // 1. No se puede cambiar estado si está archivado
        if (IsArchived)
        {
            return (false, false, 
                "No se puede cambiar el estado de un proyecto archivado. " +
                "Primero debe desarchivarlo.");
        }

        // 2. No se puede cambiar al mismo estado
        if (Estado == newState)
        {
            return (false, false, 
                $"El proyecto ya se encuentra en estado {newState}.");
        }

        // 3. Si el nuevo estado es Cancelado, indicar que requiere eliminación
        if (newState == EstadoProyecto.Cancelado)
        {
            return (true, true, null); // Permitir, pero requiere eliminación
        }

        // 4. Validar cambio incremental (solo avanzar, no retroceder)
        // Activo(1) → Completado(2) ✅
        // Completado(2) → Activo(1) ❌ (retroceso)
        if ((int)newState < (int)Estado)
        {
            return (false, false, 
                $"No se puede retroceder de estado {Estado} a {newState}. " +
                "Los cambios de estado solo pueden ser incrementales.");
        }

        // 5. Validar saltos de estado (solo permitir consecutivos)
        if ((int)newState - (int)Estado > 1)
        {
            return (false, false, 
                $"No se puede saltar directamente de {Estado} a {newState}. " +
                "Los cambios de estado deben ser consecutivos.");
        }

        // 6. Si cambia a Completado, validar que todas las fases estén completadas
        if (newState == EstadoProyecto.Completado)
        {
            if (!AreAllPhasesCompleted())
            {
                return (false, false, 
                    "No se puede marcar el proyecto como Completado porque no todas las fases " +
                    "y subfases están en estado Completada. Todas las fases deben completarse primero.");
            }
        }

        // Cambio de estado válido
        return (true, false, null);
    }

    /// <summary>
    /// Verifica si todas las fases principales y sus subfases están completadas.
    /// </summary>
    /// <returns>True si todas las fases están completadas, false en caso contrario</returns>
    private bool AreAllPhasesCompleted()
    {
        // Si no hay fases, no se puede completar
        if (!_phases.Any())
        {
            return false;
        }

        // Verificar que todas las fases principales estén completadas
        foreach (var phase in _phases)
        {
            // Si la fase principal no está completada, retornar false
            if (phase.PhaseState != EstadoFase.Completada)
            {
                return false;
            }

            // Si la fase tiene subfases, verificar que todas estén completadas
            if (phase.SubPhases.Any())
            {
                foreach (var subPhase in phase.SubPhases)
                {
                    if (subPhase.PhaseState != EstadoFase.Completada)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Ejecuta el cambio de estado después de validaciones.
    /// Solo debe llamarse después de ValidateStateChange().
    /// </summary>
    /// <param name="newState">Nuevo estado validado</param>
    public void ChangeState(EstadoProyecto newState)
    {
        Estado = newState;

        // Si se completa, registrar la fecha real de finalización
        if (newState == EstadoProyecto.Completado)
        {
            ActualEndDate = DateTime.UtcNow;
        }
    }
    public List<(string NamePhaseEntity, DateTime? CreateOrStartAt, DateTime? EndDate )> TimeLinePhases()
    {
        List<(string NamePhaseEntity, DateTime? CreateOrStartAt, DateTime? EndDate )> listDatePhases = new();

        foreach (var phase in _phases)
        {
            (string NamePhaseEntity, DateTime? CreateOrStartAt, DateTime? EndDate ) timePhase = (phase.ProjectPhase.ToString(), phase.StartDate, phase.EndDate);
            listDatePhases.Add(timePhase);
            foreach (var subphase in phase.SubPhases)
            {
                (string NamePhaseEntity, DateTime? CreateOrStartAt, DateTime? EndDate ) timeSubPhase = (subphase.ProjectPhase.ToString(), subphase.StartDate, subphase.EndDate);
                listDatePhases.Add(timeSubPhase);
            }
        }

        return listDatePhases;
    }
}
