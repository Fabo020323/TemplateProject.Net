namespace DConceptos_APK.Domain.Enums;

using System.Runtime.Serialization;

public enum Topic
{
    OutdoorAreas = 1,
    Housing = 2,
    Gastronomy = 3,
    Educational = 4
}

public enum Places
{
    DetachedHouse = 1, //Casa independiente
    Apartment = 2, //Apartamento
    Studio = 3 //Estudio
}

/// <summary>
/// Rangos de cantidad de locales según el tipo de proyecto (Topic).
/// Cada Topic tiene sus propios rangos válidos.
/// </summary>
public enum Locals
{
    // Áreas Exteriores (OutdoorAreas)
    OutdoorAreas_UpTo2 = 1,
    OutdoorAreas_Between2And4 = 2,
    OutdoorAreas_MoreThan4 = 3,

    // Vivienda (Housing)
    Housing_UpTo5 = 10,
    Housing_Between5And7 = 11,
    Housing_Between7And9 = 12,
    Housing_MoreThan9 = 13,

    // Gastronomía (Gastronomy)
    Gastronomy_UpTo4 = 20,
    Gastronomy_Between4And6 = 21,
    Gastronomy_MoreThan6 = 22,

    // Docente (Educational)
    Educational_UpTo4 = 30,
    Educational_Between4And6 = 31,
    Educational_MoreThan6 = 32
}

/// <summary>
/// Rangos de espacios según el tipo de proyecto (Topic).
/// Cada Topic tiene sus propios rangos válidos.
/// Los valores EnumMember coinciden con los nombres en PriceConfiguration.
/// </summary>
public enum Space
{
    // Áreas Exteriores (OutdoorAreas)
    [EnumMember(Value = "Space_OutdoorAreas_LessThan25")]
    OutdoorAreas_LessThan25 = 1,
    
    [EnumMember(Value = "Space_OutdoorAreas_Between25And50")]
    OutdoorAreas_Between25And50 = 2,
    
    [EnumMember(Value = "Space_OutdoorAreas_Between50And100")]
    OutdoorAreas_Between50And100 = 3,
    
    [EnumMember(Value = "Space_OutdoorAreas_GreaterThan100")]
    OutdoorAreas_GreaterThan100 = 4,

    // Vivienda (Housing)
    [EnumMember(Value = "Space_Housing_LessThan60")]
    Housing_LessThan60 = 10,
    
    [EnumMember(Value = "Space_Housing_Between60And80")]
    Housing_Between60And80 = 11,
    
    [EnumMember(Value = "Space_Housing_Between80And100")]
    Housing_Between80And100 = 12,
    
    [EnumMember(Value = "Space_Housing_Between100And150")]
    Housing_Between100And150 = 13,
    
    [EnumMember(Value = "Space_Housing_GreaterThan150")]
    Housing_GreaterThan150 = 14,

    // Gastronomía (Gastronomy)
    [EnumMember(Value = "Space_Gastronomy_LessThan30")]
    Gastronomy_LessThan30 = 20,
    
    [EnumMember(Value = "Space_Gastronomy_Between30And70")]
    Gastronomy_Between30And70 = 21,
    
    [EnumMember(Value = "Space_Gastronomy_Between70And100")]
    Gastronomy_Between70And100 = 22,
    
    [EnumMember(Value = "Space_Gastronomy_GreaterThan100")]
    Gastronomy_GreaterThan100 = 23,

    // Docente (Educational)
    [EnumMember(Value = "Space_Educational_LessThan20")]
    Educational_LessThan20 = 30,
    
    [EnumMember(Value = "Space_Educational_Between20And60")]
    Educational_Between20And60 = 31,
    
    [EnumMember(Value = "Space_Educational_Between60And100")]
    Educational_Between60And100 = 32,
    
    [EnumMember(Value = "Space_Educational_GreaterThan100")]
    Educational_GreaterThan100 = 33
}
public enum Ubication
{
    [EnumMember(Value = "Ubicacion_CentroHabana")]
    CentroHabana = 1,
    
    [EnumMember(Value = "Ubicacion_HabanaDelEste")]
    HabanaEste = 2,
    
    [EnumMember(Value = "Ubicacion_OesteHabana")]
    OesteHabana = 3
}
public enum ArchitecturalStyle
{
    [EnumMember(Value = "Estilo_Colonial")]
    Colonial = 1,
    
    [EnumMember(Value = "Estilo_Moderno")]
    Modern = 2,
    
    [EnumMember(Value = "Estilo_Contemporaneo")]
    Contemporany = 3
}

public enum SpecialityToBeHired
{
    [EnumMember(Value = "Especialidad_DisenoInteriores")]
    InteriorDesign = 1,
    
    [EnumMember(Value = "Especialidad_Arquitectura")]
    Architecture = 2,
    
    [EnumMember(Value = "Especialidad_IngenieriaCivil")]
    CivilEngineering = 3,
    
    [EnumMember(Value = "Especialidad_IngenieriaHidraulicaSanitaria")]
    Hydraulic_SanitaryEngineering = 4,
    
    [EnumMember(Value = "Especialidad_IngenieriaElectrica")]
    ElectricalEngineering = 5,
    
    [EnumMember(Value = "Especialidad_Otros")]
    Other = 6
}

public enum ProjectPhase
{
    [EnumMember(Value = "Fase_Levantamiento")]
    Survey = 1, //Levantamiento
    
    [EnumMember(Value = "Fase_IdeaConceptual")]
    ConceptualIdea = 2, 
    
    [EnumMember(Value = "Fase_ProyectoTecnicoEjecutivo")]
    ExecuteTechnicalProject = 3, //Proyecto
    
    [EnumMember(Value = "Fase_PresupuestoDeObra")]
    ConstructionBudget = 4,
    
    [EnumMember(Value = "Fase_AsistenciaTecnica")]
    TechnicalAssistance = 5
}
public enum RequestState
{
    /// <summary>
    /// Solicitud pendiente de revisión inicial.
    /// </summary>
    Pendiente = 1,

    /// <summary>
    /// En revisión por profesional técnico.
    /// </summary>
    EnRevision = 2,

    /// <summary>
    /// Aprobada - se genera un proyecto automáticamente.
    /// </summary>
    Aprobada = 3,

    /// <summary>
    /// Rechazada - no se puede continuar con el proyecto.
    /// </summary>
    Rechazada = 4
}

/// <summary>
/// Clase estática con métodos de validación para enums de RequestQuote.
/// </summary>
public static class RequestQuoteEnumExtensions
{
    /// <summary>
    /// Valida que el Space seleccionado corresponda al Topic.
    /// </summary>
    public static bool IsValidSpaceForTopic(Topic topic, Space space)
    {
        return topic switch
        {
            Topic.OutdoorAreas => space >= Space.OutdoorAreas_LessThan25 && space <= Space.OutdoorAreas_GreaterThan100,
            Topic.Housing => space >= Space.Housing_LessThan60 && space <= Space.Housing_GreaterThan150,
            Topic.Gastronomy => space >= Space.Gastronomy_LessThan30 && space <= Space.Gastronomy_GreaterThan100,
            Topic.Educational => space >= Space.Educational_LessThan20 && space <= Space.Educational_GreaterThan100,
            _ => false
        };
    }

    /// <summary>
    /// Obtiene los espacios válidos para un Topic específico con sus valores promedio.
    /// </summary>
    public static IEnumerable<(Space Space, double AveragePrice)> GetSpacePricesForTopic(Topic topic)
    {
        return topic switch
        {
            Topic.OutdoorAreas => new (Space, double)[]
            {
                (Space.OutdoorAreas_LessThan25, 125),
                (Space.OutdoorAreas_Between25And50, 140),
                (Space.OutdoorAreas_Between50And100, 200),
                (Space.OutdoorAreas_GreaterThan100, 250)
            },
            Topic.Housing => new (Space, double)[]
            {
                (Space.Housing_LessThan60, 300),
                (Space.Housing_Between60And80, 350),
                (Space.Housing_Between80And100, 475),
                (Space.Housing_Between100And150, 575),
                (Space.Housing_GreaterThan150, 925) 
            },
            Topic.Gastronomy => new (Space, double)[]
            {
                (Space.Gastronomy_LessThan30, 150),
                (Space.Gastronomy_Between30And70, 275),
                (Space.Gastronomy_Between70And100, 475),
                (Space.Gastronomy_GreaterThan100, 900)
            },
            Topic.Educational => new (Space, double)[]
            {
                (Space.Educational_LessThan20, 115),
                (Space.Educational_Between20And60, 160),
                (Space.Educational_Between60And100, 320),
                (Space.Educational_GreaterThan100, 625)
            },
            _ => Array.Empty<(Space, double)>()
        };
    }

    /// <summary>
    /// Valida que el Local seleccionado corresponda al Topic.
    /// </summary>
    public static bool IsValidLocalForTopic(Topic topic, Locals local)
    {
        return topic switch
        {
            Topic.OutdoorAreas => local >= Locals.OutdoorAreas_UpTo2 && local <= Locals.OutdoorAreas_MoreThan4,
            Topic.Housing => local >= Locals.Housing_UpTo5 && local <= Locals.Housing_MoreThan9,
            Topic.Gastronomy => local >= Locals.Gastronomy_UpTo4 && local <= Locals.Gastronomy_MoreThan6,
            Topic.Educational => local >= Locals.Educational_UpTo4 && local <= Locals.Educational_MoreThan6,
            _ => false
        };
    }
}