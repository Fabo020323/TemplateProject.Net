namespace DConceptos_APK.Domain.Enums;


public enum SubPhaseType
{
    DescriptiveMemory = 1, //Memoria descriptiva
    FloorPlans = 2, //Planos
    Zoning = 3, //Zonificación
    Collage = 4,
    Render = 5
}
public static class SubPhaseTypeExtensions
{
    private static bool IsValidSubPhaseType(SubPhaseType subPhaseType, ProjectPhase projectPhase)
    {
        return projectPhase switch
        {
            ProjectPhase.Survey => subPhaseType <= SubPhaseType.FloorPlans && subPhaseType >= SubPhaseType.DescriptiveMemory,
            ProjectPhase.ConceptualIdea => subPhaseType >= SubPhaseType.Collage && subPhaseType <= SubPhaseType.Render,
            _=> false
        };
    }
    public static bool IsValidForProject(SubPhaseType subPhaseType, ProjectPhase projectPhase)
    {
        if(projectPhase == ProjectPhase.Survey || projectPhase == ProjectPhase.ConceptualIdea || projectPhase == ProjectPhase.ExecuteTechnicalProject)
            return IsValidSubPhaseType(subPhaseType, projectPhase);
        return false;
    }
}