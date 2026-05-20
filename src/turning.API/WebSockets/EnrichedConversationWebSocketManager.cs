using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;

namespace Turning.API.WebSockets;

/// <summary>
/// Administra conexiones WebSocket para mensajes enriquecidos.
/// </summary>
public sealed class EnrichedConversationWebSocketManager
{
    private readonly ConcurrentDictionary<string, WebSocket> _sockets = new();

    /// <summary>
    /// Agrega un socket y mantiene el ciclo de recepción para limpiar desconexiones.
    /// </summary>
    public async Task AddSocketAsync(string id, WebSocket webSocket)
    {
        _sockets[id] = webSocket;

        var buffer = new byte[1024];

        while (webSocket.State == WebSocketState.Open)
        {
            var result = await webSocket.ReceiveAsync(buffer, CancellationToken.None);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                break;
            }
        }

        await RemoveSocketAsync(id);
    }

    /// <summary>
    /// Elimina un socket de la colección.
    /// </summary>
    public Task RemoveSocketAsync(string id)
    {
        if (_sockets.TryRemove(id, out var socket))
        {
            if (socket.State == WebSocketState.Open)
            {
                return socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Socket closed", CancellationToken.None);
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Envía un mensaje a todos los clientes conectados.
    /// </summary>
    public async Task BroadcastAsync(string payload, CancellationToken cancellationToken = default)
    {
        var messageBuffer = Encoding.UTF8.GetBytes(payload);
        var tasks = _sockets
            .Where(pair => pair.Value.State == WebSocketState.Open)
            .Select(async pair =>
            {
                try
                {
                    await pair.Value.SendAsync(messageBuffer, WebSocketMessageType.Text, true, cancellationToken);
                }
                catch
                {
                    await RemoveSocketAsync(pair.Key);
                }
            });

        await Task.WhenAll(tasks);
    }
}
