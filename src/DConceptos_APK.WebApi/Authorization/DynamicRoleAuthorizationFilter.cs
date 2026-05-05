namespace DConceptos_APK.WebApi.Authorization;

using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

/// <summary>
/// Filtro de autorización dinámica basada en el parámetro 'role' de la query string.
/// Valida que el usuario autenticado tenga permisos según el rol solicitado.
/// </summary>
/// <remarks>
/// REGLAS DE AUTORIZACIÓN:
/// 
/// - Si role = "Cliente" o no se especifica:
///   → Permitido: Cliente, Admin, SuperAdmin
/// 
/// - Si role = "Tecnico":
///   → Permitido: Tecnico, Admin, SuperAdmin
/// 
/// - SuperAdmin siempre tiene acceso completo
/// 
/// USO:
/// [DynamicRoleAuthorization]
/// public async Task&lt;IActionResult&gt; GetAll([FromQuery] GetAllProjectsQuery query) { ... }
/// </remarks>
public class DynamicRoleAuthorizationFilter : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var httpContext = context.HttpContext;
        var user = httpContext.User;
        
        // Verificar que el usuario esté autenticado
        if (!user.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }
        
        // Obtener rol del usuario desde claims
        var userRole = user.FindFirst(ClaimTypes.Role)?.Value 
            ?? user.FindFirst("role")?.Value;
        
        if (string.IsNullOrEmpty(userRole))
        {
            context.Result = new ForbidResult();
            return;
        }
        
        // Obtener parámetro 'role' de la query string
        var requestedRole = httpContext.Request.Query["role"].ToString();
        
        // Si no se especifica role, default a "Admin" (solo Admin y SuperAdmin)
        if (string.IsNullOrWhiteSpace(requestedRole))
        {
            requestedRole = "Admin";
        }
        
        // Validación de autorización dinámica
        var isAuthorized = (requestedRole, userRole) switch
        {
            // SuperAdmin puede ver todo
            (_, "SuperAdmin") => true,
            
            // Para rol Cliente: Cliente, Admin y SuperAdmin
            ("Cliente", "Cliente" or "Admin") => true,
            
            // Para rol Tecnico: Tecnico, Admin y SuperAdmin
            ("Tecnico", "Tecnico" or "Admin") => true,
            
            // Para rol Admin o default: Solo Admin y SuperAdmin
            ("Admin", "Admin") => true,
            
            // Cualquier otro caso: no autorizado
            _ => false
        };
        
        if (!isAuthorized)
        {
            context.Result = new ForbidResult();
        }
        
        await Task.CompletedTask;
    }
}
