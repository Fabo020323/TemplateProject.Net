namespace DConceptos_APK.Application.Common.Dtos;

/// <summary>
/// DTO para respuestas con mensaje simple.
/// </summary>
public sealed record MessageResponseDto
{
    public string Message { get; init; } = string.Empty;
}