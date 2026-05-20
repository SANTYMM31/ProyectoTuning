using System.Text.Json;
using FluentAssertions;
using Turning.Application.DTOs;
using Turning.Infrastructure.AI;
using Xunit;

namespace Turning.Application.Tests;

public class EnrichedConversationPayloadTests
{
    [Fact]
    public void EnrichedConversationMessage_SerializesToExpectedJsonContract()
    {
        var message = new EnrichedConversationMessage
        {
            SessionId = Guid.Parse("e7d3db24-9f4b-4f34-85b0-31d1bcb7f3c9"),
            MessageText = "Hola mundo",
            EmotionId = "joy",
            EmotionConfidence = 0.83,
            Timestamp = DateTime.Parse("2026-05-19T12:30:00Z").ToUniversalTime(),
            Source = "human",
            MessageType = "text_response"
        };

        var json = JsonSerializer.Serialize(message, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        using var document = JsonDocument.Parse(json);

        document.RootElement.GetProperty("sessionId").GetGuid().Should().Be(message.SessionId);
        document.RootElement.GetProperty("messageText").GetString().Should().Be(message.MessageText);
        document.RootElement.GetProperty("emotionId").GetString().Should().Be(message.EmotionId);
        document.RootElement.GetProperty("emotionConfidence").GetDouble().Should().BeApproximately(message.EmotionConfidence, 0.0001);
        document.RootElement.GetProperty("timestamp").GetString().Should().Be("2026-05-19T12:30:00Z");
        document.RootElement.GetProperty("source").GetString().Should().Be(message.Source);
        document.RootElement.GetProperty("messageType").GetString().Should().Be(message.MessageType);
    }

    [Theory]
    [InlineData("I am very happy today", "joy")]
    [InlineData("Estoy muy triste", "sadness")]
    [InlineData("This makes me angry", "anger")]
    [InlineData("Just a normal statement.", "neutral")]
    public async Task MockEmotionAdapter_ReturnsExpectedEmotion(string input, string expectedEmotion)
    {
        var adapter = new MockEmotionAdapter();
        var result = await adapter.GetEmotionAsync(input);

        result.EmotionId.Should().Be(expectedEmotion);
        result.Confidence.Should().BeGreaterThan(0);
    }
}
