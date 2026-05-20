using Turning.Application.DTOs;

namespace Turning.Application.Interfaces;

/// <summary>
/// Publicador de payloads en tiempo real hacia clientes conectados.
/// </summary>
public interface IRealTimePublisher
{
    /// <summary>
    /// Publica un mensaje enriquecido en tiempo real.
    /// </summary>
    Task PublishAsync(EnrichedConversationMessage message, CancellationToken cancellationToken = default);
}
