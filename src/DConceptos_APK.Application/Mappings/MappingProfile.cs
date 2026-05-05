namespace DConceptos_APK.Application.Mappings;

using AutoMapper;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Entities;

/// <summary>
/// Perfil de AutoMapper para mapear entidades a DTOs.
/// Se registra automáticamente cuando se llama AddAutoMapper en DependencyInjection.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateUserMappings();
        CreateRequestQuoteMappings();
        CreatePriceConfigurationMappings();
        CreateProjectMappings();
    }

    /// <summary>
    /// Mappings para la entidad User.
    /// </summary>
    private void CreateUserMappings()
    {
        // User → UserListDto (para listados)
        CreateMap<User, UserListDto>()
            .ForMember(dest => dest.NombreCompleto,
                opt => opt.MapFrom(src => src.NombreCompleto.Value)) // ValueObject → string
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))  // ValueObject Email → string
            .ForMember(dest => dest.Activo,
                opt => opt.MapFrom(src => src.IsActive));  // IsActive → Activo

        // User → UserDetailDto (para detalle por ID)
        CreateMap<User, UserDetailDto>()
            .ForMember(dest => dest.NombreCompleto,
                opt => opt.MapFrom(src => src.NombreCompleto.Value)) // ValueObject → string
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))   // ValueObject Email → string
            .ForMember(dest => dest.Telefono,
                opt => opt.MapFrom(src => src.Telefono != null ? src.Telefono.Value : null)) // Nullable ValueObject → string
            .ForMember(dest => dest.AvatarUrl,
                opt => opt.MapFrom(src => src.AvatarUrl)) // Se mapea el objectName, luego se convierte a URL presignada
            .ForMember(dest => dest.FechaCreacion,
                opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.FechaUltimoAcceso,
                opt => opt.MapFrom(src => src.LastAccess));

        // Nota: No mapeamos LoginResponseDto porque se construye manualmente
        // en el LoginCommandHandler con valores calculados (ExpiresAt, Token).
        
        // Nota: No mapeamos CreateUserDto ni UpdateUserDto hacia User
        // porque esos son DTOs de entrada que se mapean manualmente en los Handlers
        // para tener control total sobre la creación y actualización (con validaciones de dominio).
    }

    /// <summary>
    /// Mappings para la entidad RequestQuote.
    /// </summary>
    private void CreateRequestQuoteMappings()
    {
        // RequestQuote → RequestQuoteDto (para consultas)
        CreateMap<RequestQuote, RequestQuoteDto>()
            .ForMember(dest => dest.Specialities,
                opt => opt.MapFrom(src => src.Specialities.ToList()))
            .ForMember(dest => dest.Phases,
                opt => opt.MapFrom(src => src.Phases.ToList()))
            .ForMember(dest => dest.Cliente,
                opt => opt.MapFrom(src => src.Cliente))  // Mapea a ClientInfoDto
            .ForMember(dest => dest.Technical,
                opt => opt.MapFrom(src => src.Technical)); // Mapea a TechnicalInfoDto (puede ser null)

        // User → ClientInfoDto
        CreateMap<User, ClientInfoDto>()
            .ForMember(dest => dest.NombreCompleto,
                opt => opt.MapFrom(src => src.NombreCompleto))
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.Telefono,
                opt => opt.MapFrom(src => src.Telefono != null ? src.Telefono.Value : null));

        // User → TechnicalInfoDto
        CreateMap<User, TechnicalInfoDto>()
            .ForMember(dest => dest.NombreCompleto,
                opt => opt.MapFrom(src => src.NombreCompleto))
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email.Value))
            .ForMember(dest => dest.Telefono,
                opt => opt.MapFrom(src => src.Telefono != null ? src.Telefono.Value : null));
    }

    /// <summary>
    /// Mappings para la entidad PriceConfiguration.
    /// </summary>
    private void CreatePriceConfigurationMappings()
    {
        // PriceConfiguration → PriceConfigurationDto
        CreateMap<PriceConfiguration, PriceConfigurationDto>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Price,
                opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.CreatedAt,
                opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt,
                opt => opt.MapFrom(src => src.UpdatedAt));
    }

    /// <summary>
    /// Mappings para la entidad Project.
    /// </summary>
    private void CreateProjectMappings()
    {
        // PhaseProjectEntity → PhaseProjectDto (recursivo para subfases)
        CreateMap<PhaseProjectEntity, PhaseProjectDto>()
            .ForMember(dest => dest.SubPhases,
                opt => opt.MapFrom(src => src.SubPhases));

        // Project → ProjectDto
        CreateMap<DConceptos_APK.Domain.Entities.Project, ProjectDto>()
            .ForMember(dest => dest.Phases,
                opt => opt.MapFrom(src => src.Phases));

        // Tuple (string, DateTime?, DateTime?) → TimeLinePhasesProjectDto
        CreateMap<(string NamePhaseEntity, DateTime? CreateOrStartAt, DateTime? EndDate), TimeLinePhasesProjectDto>()
            .ForMember(dest => dest.NamePhaseEntity, opt => opt.MapFrom(src => src.NamePhaseEntity))
            .ForMember(dest => dest.CreateOrStartAt, opt => opt.MapFrom(src => src.CreateOrStartAt))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate));
    }
}
