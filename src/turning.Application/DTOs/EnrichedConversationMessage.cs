using System.Text.Json.Serialization;

namespace Turning.Application.DTOs;

/// <summary>
/// Payload enriquecido de un mensaje conversacional transmitido al frontend.
/// </summary>
public sealed class EnrichedConversationMessage
{
    [JsonPropertyName("sessionId")]
    public Guid SessionId { get; init; }

    [JsonPropertyName("messageText")]
    public required string MessageText { get; init; }

    [JsonPropertyName("emotionId")]
    public required string EmotionId { get; init; }

    [JsonPropertyName("emotionConfidence")]
    public double EmotionConfidence { get; init; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; init; }

    [JsonPropertyName("source")]
    public required string Source { get; init; }

    [JsonPropertyName("messageType")]
    public string MessageType { get; init; } = "text_response";
}
