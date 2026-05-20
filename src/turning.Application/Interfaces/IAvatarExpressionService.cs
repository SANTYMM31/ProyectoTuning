using Turning.Application.DTOs;

namespace Turning.Application.Interfaces;

/// <summary>
/// Servicio que determina la emoción que debe mostrar el avatar.
/// </summary>
public interface IAvatarExpressionService
{
    /// <summary>
    /// Devuelve la emoción calculada para un texto de entrada.
    /// </summary>
    Task<EmotionResult> AnalyzeAsync(string message, CancellationToken cancellationToken = default);
}
