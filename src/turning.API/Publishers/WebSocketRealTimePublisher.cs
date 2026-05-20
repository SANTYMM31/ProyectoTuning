using System.Text.Json;
using Turning.API.WebSockets;
using Turning.Application.DTOs;
using Turning.Application.Interfaces;

namespace Turning.API.Publishers;

/// <summary>
/// Publicador en tiempo real que retransmite mensajes enriquecidos a través de WebSockets.
/// </summary>
public sealed class WebSocketRealTimePublisher : IRealTimePublisher
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private readonly EnrichedConversationWebSocketManager _webSocketManager;

    public WebSocketRealTimePublisher(EnrichedConversationWebSocketManager webSocketManager)
    {
        _webSocketManager = webSocketManager;
    }

    public Task PublishAsync(EnrichedConversationMessage message, CancellationToken cancellationToken = default)
    {
        var payload = JsonSerializer.Serialize(message, JsonOptions);
        return _webSocketManager.BroadcastAsync(payload, cancellationToken);
    }
}
