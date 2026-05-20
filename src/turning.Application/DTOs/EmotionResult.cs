namespace Turning.Application.DTOs;

/// <summary>
/// Resultado de la detección de emoción para un mensaje.
/// </summary>
public sealed class EmotionResult
{
    /// <summary>
    /// Identificador de emoción (joy|sadness|anger|neutral).
    /// </summary>
    public required string EmotionId { get; init; }

    /// <summary>
    /// Confianza en el resultado de emoción, entre 0 y 1.
    /// </summary>
    public double Confidence { get; init; }
}
