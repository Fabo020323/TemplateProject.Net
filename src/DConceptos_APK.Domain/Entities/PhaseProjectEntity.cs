using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.ValueObjects;

namespace DConceptos_APK.Domain.Entities;

public class PhaseProjectEntity: BaseEntity
{
    public Guid ProjectId { get; private set; }
    public ProjectPhase ProjectPhase { get; private set; }
    public string? Description { get; private set; }
    public EstadoFase PhaseState { get; private set; }
    public bool IsVisibleToClient { get; private set; }
    private List<PhaseProjectEntity> _subPhases = new();
    public IReadOnlyCollection<PhaseProjectEntity> SubPhases => _subPhases.AsReadOnly();
    public DateTime? AproximateStartDate { get; private set; }
    public DateTime? StartDate {get; private set;}
    public DateTime? AproximateEndDate { get; private set; }
    public DateTime? EndDate {get; private set;}
    public string? ExplicationUrl { get; private set; }
    public Chat? Chat { get; private set; }
    public FileReference? FileReference { get; private set; }
    public ImageReference? ImageReference { get; private set; }
    



    public PhaseProjectEntity()
    {
        PhaseState = EstadoFase.Pendiente;
        IsVisibleToClient = false; // Por defecto invisible
    }

    private PhaseProjectEntity(  Guid projectId, ProjectPhase projectPhase )
    {
        ProjectId = projectId;
        ProjectPhase = projectPhase;
        PhaseState = EstadoFase.Pendiente;
        IsVisibleToClient = false; // Por defecto invisible
    }
    
    public static PhaseProjectEntity Create(ProjectPhase projectPhase, Guid projectId)
    {
        return new PhaseProjectEntity(projectId, projectPhase);
    }

    internal void AddSubPhase(PhaseProjectEntity subPhase)
    {
        if(subPhase == null)
            throw new ArgumentNullException(nameof(subPhase));
        if(subPhase.ProjectPhase == this.ProjectPhase)
            throw new InvalidOperationException("La subfase no puede ser igual a la fase principal");
        if(_subPhases.Any(p => p.ProjectPhase == subPhase.ProjectPhase))
            throw new InvalidOperationException("La subfase ya existe en la fase principal");
        _subPhases.Add(subPhase);
    }

    private bool SubPhaseInStateComplete()
    {
        bool result = true;
        foreach (var subphase in _subPhases)
        {
            if(subphase.PhaseState != EstadoFase.Completada)
            {
               result = false;
            }
        }
        return result;
    }

    private bool ValidateCompleteSubPhase(PhaseProjectEntity subphase)
    {
        int indexSubPhase = _subPhases.FindIndex(sp => sp.Id == subphase.Id);
        if(indexSubPhase == -1)
        {
            throw new InvalidOperationException("La subfase especificada no pertenece a esta fase");
        }
        
        if(indexSubPhase > 0)
        {
            if(_subPhases[indexSubPhase - 1].PhaseState != EstadoFase.Completada)
            {
                throw new BusinessRuleViolationException("PHASE_SUBPHASE_NOT_POSIBLE_COMPLETE",
                    "La subfase no se puede completar porque las subfases que le preceden aún no han sido completadas");
            }
        }
        
        return true;        
    }
    
    public void SetCompletePhase(bool isFather, PhaseProjectEntity? father, PhaseProjectEntity phaseToComplete)
    {
        if(phaseToComplete.PhaseState == EstadoFase.Completada)
            throw new BusinessRuleViolationException("PROJECT_PHASE_ALREADY_COMPLETED","La fase especificada ya ha sido completada");
        if(phaseToComplete.PhaseState == EstadoFase.Pendiente)
            throw new BusinessRuleViolationException("PROJECT_PHASE_NOT_READY_YET","La fase aún se encuentra en estado pendiente");
        if(isFather)
            if(!phaseToComplete.SubPhaseInStateComplete())
            throw new BusinessRuleViolationException("PROJECT_PHASE_SUBPHASE_NOT_COMPLETE","Las subfases de la fase principal no han sido completadas aún");
        else    
            if(father != null && !father.ValidateCompleteSubPhase(phaseToComplete))
                throw new BusinessRuleViolationException("PROJECT_PHASE_SUBPHASE_NOT_COMPLETE","Las subfases anteriores a la subfase no han sido completadas aún");
        phaseToComplete.PhaseState = EstadoFase.Completada;
    }

    /// <summary>
    /// Cambia la visibilidad de la fase para el cliente.
    /// Retorna tuple (CanToggle, ErrorMessage) para validación en capa Application.
    /// </summary>
    public (bool CanToggle, string? ErrorMessage) ValidateToggleVisibility(bool newVisibility)
    {
        // Validar que no sea el mismo estado
        if (IsVisibleToClient == newVisibility)
        {
            var action = newVisibility ? "visible" : "invisible";
            return (false, $"La fase ya está {action} para el cliente");
        }

        return (true, null);
    }

    /// <summary>
    /// Cambia la visibilidad de la fase para el cliente.
    /// Debe llamarse después de ValidateToggleVisibility().
    /// </summary>
    public void ToggleVisibility(bool isVisible)
    {
        IsVisibleToClient = isVisible;
    }
    
}