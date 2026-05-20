using Turning.Application.DTOs;
using Turning.Application.Interfaces;

namespace Turning.Infrastructure.AI;

/// <summary>
/// Servicio que delega la detección de emoción a un adaptador externo.
/// </summary>
public sealed class AvatarExpressionService : IAvatarExpressionService
{
    private readonly IEmotionAdapter _emotionAdapter;

    public AvatarExpressionService(IEmotionAdapter emotionAdapter)
    {
        _emotionAdapter = emotionAdapter ?? throw new ArgumentNullException(nameof(emotionAdapter));
    }

    /// <inheritdoc />
    public Task<EmotionResult> AnalyzeAsync(string message, CancellationToken cancellationToken = default)
    {
        return _emotionAdapter.GetEmotionAsync(message, cancellationToken);
    }
}
