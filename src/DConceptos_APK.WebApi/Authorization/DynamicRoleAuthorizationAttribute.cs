namespace DConceptos_APK.WebApi.Authorization;

using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Attribute personalizado para aplicar autorización dinámica basada en roles.
/// Se aplica a nivel de Action en controllers.
/// </summary>
/// <remarks>
/// Este attribute utiliza DynamicRoleAuthorizationFilter para validar
/// que el usuario tenga permisos según el parámetro 'role' de la request.
/// 
/// EJEMPLO DE USO:
/// ```csharp
/// [HttpGet]
/// [DynamicRoleAuthorization]
/// public async Task&lt;IActionResult&gt; GetAll([FromQuery] GetAllProjectsQuery query) 
/// { 
///     // ...
/// }
/// ```
/// 
/// El filtro valida automáticamente antes de ejecutar el action.
/// </remarks>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class DynamicRoleAuthorizationAttribute : TypeFilterAttribute
{
    public DynamicRoleAuthorizationAttribute() 
        : base(typeof(DynamicRoleAuthorizationFilter))
    {
    }
}
