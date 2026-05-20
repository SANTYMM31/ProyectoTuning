using Turning.Application.DTOs;
using Turning.Application.Interfaces;

namespace Turning.Infrastructure.AI;

/// <summary>
/// Simula una fuente externa de emociones usando reglas simples de palabra clave.
/// </summary>
public sealed class MockEmotionAdapter : IEmotionAdapter
{
    private static readonly Dictionary<string, (string EmotionId, double Confidence)> EmotionMap = new()
    {
        ["joy"] = ("joy", 0.95),
        ["happy"] = ("joy", 0.90),
        ["alegre"] = ("joy", 0.88),
        ["sad"] = ("sadness", 0.92),
        ["triste"] = ("sadness", 0.89),
        ["anger"] = ("anger", 0.93),
        ["angry"] = ("anger", 0.90),
        ["furious"] = ("anger", 0.88),
        ["neutral"] = ("neutral", 0.75)
    };

    /// <inheritdoc />
    public Task<EmotionResult> GetEmotionAsync(string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return Task.FromResult(new EmotionResult
            {
                EmotionId = "neutral",
                Confidence = 0.75
            });
        }

        var normalized = message.Trim().ToLowerInvariant();

        foreach (var entry in EmotionMap)
        {
            if (normalized.Contains(entry.Key, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new EmotionResult
                {
                    EmotionId = entry.Value.EmotionId,
                    Confidence = entry.Value.Confidence
                });
            }
        }

        return Task.FromResult(new EmotionResult
        {
            EmotionId = "neutral",
            Confidence = 0.70
        });
    }
}
