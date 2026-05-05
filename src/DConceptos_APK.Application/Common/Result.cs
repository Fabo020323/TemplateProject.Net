namespace DConceptos_APK.Application.Common;

public class Result
{
    /// <summary>
    /// Indica si la operación fue exitosa.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Indica si la operación falló.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Error que causó el fallo (null si IsSuccess = true).
    /// </summary>
    public Error? Error { get; }

    /// <summary>
    /// Constructor protegido. Usar métodos estáticos Success() o Failure().
    /// </summary>
    protected Result(bool isSuccess, Error? error)
    {
        // Validar invariante: Si falla, debe tener error
        if (!isSuccess && error == null)
            throw new InvalidOperationException(
                "Failed result must have an error");

        // Validar invariante: Si tiene éxito, no debe tener error
        if (isSuccess && error != null)
            throw new InvalidOperationException(
                "Successful result cannot have an error");

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    /// Crea un resultado exitoso.
    /// </summary>
    public static Result Success() => new(true, null);

    /// <summary>
    /// Crea un resultado fallido con un error.
    /// </summary>
    public static Result Failure(Error error) => new(false, error);
}

/// <summary>
/// Representa el resultado de una operación con valor de retorno.
/// </summary>
/// <typeparam name="TValue">Tipo del valor de retorno</typeparam>
public class Result<TValue> : Result
{
    private readonly TValue? _value;

    /// <summary>
    /// Valor resultado de la operación exitosa.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Si se accede cuando IsFailure = true
    /// </exception>
    public TValue Value
    {
        get
        {
            if (IsFailure)
                throw new InvalidOperationException(
                    "Cannot access Value of a failed result");

            return _value!;
        }
    }

    /// <summary>
    /// Constructor protegido.
    /// </summary>
    protected internal Result(TValue? value, bool isSuccess, Error? error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    /// <summary>
    /// Crea un resultado exitoso con un valor.
    /// </summary>
    public static Result<TValue> Success(TValue value)
    {
        return new Result<TValue>(value, true, null);
    }

    /// <summary>
    /// Crea un resultado fallido sin valor.
    /// </summary>
    public new static Result<TValue> Failure(Error error)
    {
        return new Result<TValue>(default, false, error);
    }
}

/// <summary>
/// Representa un error con código y mensaje.
/// </summary>
/// <param name="Code">Código único del error (ej: "PROYECTO_NO_ENCONTRADO")</param>
/// <param name="Message">Mensaje descriptivo del error</param>
public record Error(string Code, string Message)
{
    /// <summary>
    /// Error genérico para casos no específicos.
    /// </summary>
    public static readonly Error None = new(string.Empty, string.Empty);

    /// <summary>
    /// Crea un error de validación.
    /// </summary>
    public static Error Validation(string code, string message) => new(code, message);

    /// <summary>
    /// Crea un error de regla de negocio.
    /// </summary>
    public static Error BusinessRule(string code, string message) => new(code, message);

    /// <summary>
    /// Crea un error de acceso prohibido.
    /// </summary>
    public static Error Forbidden(string code, string message) => new(code, message);

    /// <summary>
    /// Crea un error de recurso no encontrado.
    /// </summary>
    public static Error NotFound(string code, string message) => new(code, message);

    public static Error Conflict(string code, string message) => new(code, message);
    public static Error Unauthorized(string code, string message) => new(code,message);
    public static Error Domain(string code, string message) => new(code, message);
    public static Error Unexpected(string code, string message) => new(code, message);
}
