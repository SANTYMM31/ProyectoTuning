using Turning.Application.DTOs;
using Turning.Application.Interfaces;

namespace Turning.Infrastructure.AI;

/// <summary>
/// Publicador de mensajes en tiempo real que no hace nada.
/// Permite ejecutar la aplicación cuando no hay un transporte WebSocket registrado.
/// </summary>
public sealed class NoOpRealTimePublisher : IRealTimePublisher
{
    /// <inheritdoc />
    public Task PublishAsync(EnrichedConversationMessage message, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
