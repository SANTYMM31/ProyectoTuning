using Turning.Application.DTOs;

namespace Turning.Application.Interfaces;

/// <summary>
/// Adapter de emociones que simula la consulta a una fuente externa.
/// </summary>
public interface IEmotionAdapter
{
    /// <summary>
    /// Obtiene la emoción asociada a un texto.
    /// </summary>
    Task<EmotionResult> GetEmotionAsync(string message, CancellationToken cancellationToken = default);
}
