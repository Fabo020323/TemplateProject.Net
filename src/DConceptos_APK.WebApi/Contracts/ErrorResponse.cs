namespace DConceptos_APK.WebApi.Contracts;

/// <summary>
/// Respuesta de error estándar para endpoints de la API.
/// Se usa en ProducesResponseType para documentar schemas de error en Swagger.
/// </summary>
public record ErrorResponse(string Error);
