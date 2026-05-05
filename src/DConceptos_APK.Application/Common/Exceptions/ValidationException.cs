namespace DConceptos_APK.Application.Common.Exceptions;

using FluentValidation.Results;

/// <summary>
/// Excepción lanzada cuando falla la validación de FluentValidation.
/// Utilizada por ValidationBehavior para capturar errores de validación.
/// Capturada por ExceptionHandlingMiddleware para devolver respuestas HTTP 400.
/// </summary>
public class ValidationException : Exception
{
    /// <summary>
    /// Diccionario de errores agrupados por nombre de propiedad.
    /// </summary>
    /// <example>
    /// {
    ///     "Email": ["Email es requerido", "Formato de email inválido"],
    ///     "Password": ["Contraseña debe tener al menos 6 caracteres"]
    /// }
    /// </example>
    public IDictionary<string, string[]> Errors { get; }

    /// <summary>
    /// Constructor por defecto.
    /// </summary>
    public ValidationException()
        : base("Uno o más errores de validación ocurrieron.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    /// <summary>
    /// Constructor que recibe los errores de FluentValidation.
    /// </summary>
    /// <param name="failures">Lista de errores de validación de FluentValidation</param>
    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(
                failureGroup => failureGroup.Key,
                failureGroup => failureGroup.ToArray());
    }
}
