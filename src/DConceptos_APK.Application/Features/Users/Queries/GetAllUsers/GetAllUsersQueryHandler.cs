namespace DConceptos_APK.Application.Features.Users.Queries.GetAllUsers;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar la consulta de todos los usuarios con paginación.
/// </summary>
public sealed class GetAllUsersQueryHandler 
    : IRequestHandler<GetAllUsersQuery, Result<PaginatedList<UserListDto>>>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetAllUsersQueryHandler(
        IUserRepository userRepository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<Result<PaginatedList<UserListDto>>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Obtener usuarios paginados desde el repositorio
            var (users, totalCount) = await _userRepository.GetPaginatedAsync(
                request.Page,
                request.PageSize,
                request.SearchTerm,
                request.Role,
                request.IsActive,
                request.CreatedFrom,
                request.CreatedTo,
                request.SortBy,
                request.SortDescending,
                cancellationToken);

            // Mapear entidades a DTOs
            var userDtos = _mapper.Map<List<UserListDto>>(users);

            // Calcular total de páginas
            var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

            // Crear resultado paginado
            var paginatedResult = new PaginatedList<UserListDto>(
                userDtos,
                totalCount,
                request.Page,
                totalPages);

            return Result<PaginatedList<UserListDto>>.Success(paginatedResult);
        }
        catch (Exception ex)
        {
            return Result<PaginatedList<UserListDto>>.Failure(
                Error.Validation(
                    "USERS_RETRIEVAL_ERROR",
                    $"Error al obtener los usuarios: {ex.Message}"));
        }
    }
}
