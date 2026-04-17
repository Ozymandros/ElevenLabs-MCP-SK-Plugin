using ElevenLabs.McpClient.ElevenLabs;
using ElevenLabs.McpClient.ElevenLabs.Models;
using ElevenLabs.McpClient.Protocol;
using ElevenLabs.McpClient.Tests.Fakes;
using System.Text.Json;
using Xunit;

namespace ElevenLabs.McpClient.Tests;

/// <summary>
/// Unit tests for <see cref="ElevenLabsClient"/>: verifies that each method
/// sends the correct tool name, serializes arguments, and maps results.
/// </summary>
public sealed class ElevenLabsClientTests
{
    // ─── Helpers ─────────────────────────────────────────────────────────────

    private static (FakeMcpStdioTransport transport, ElevenLabsClient client) Create()
    {
        var transport = new FakeMcpStdioTransport();
        transport.WithInitializeHandshake();
        var rpc = new McpStdioClient(transport);
        return (transport, new ElevenLabsClient(rpc));
    }

    private static McpCallToolResult TextOk(string text) => new()
    {
        Content = new[] { new McpContent { Type = "text", Text = text } },
        IsError = false,
    };

    private static string ToolCallLine(FakeMcpStdioTransport t)
        => t.WrittenLines.First(l => l.Contains("\"tools/call\""));

    // ─── text_to_speech ───────────────────────────────────────────────────────

    [Fact]
    public async Task TextToSpeechAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Success. File saved as: /tmp/tts.mp3"));

        await client.TextToSpeechAsync(new TextToSpeechRequest { Text = "hello" });

        Assert.Contains("\"name\":\"text_to_speech\"", ToolCallLine(t));
    }

    [Fact]
    public async Task TextToSpeechAsync_PassesTextArgument()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("ok"));

        await client.TextToSpeechAsync(new TextToSpeechRequest { Text = "Hola Andreu" });

        Assert.Contains("Hola Andreu", ToolCallLine(t));
    }

    [Fact]
    public async Task TextToSpeechAsync_ReturnsFilePath()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Success. File saved as: /home/user/Desktop/tts.mp3"));

        var result = await client.TextToSpeechAsync(new TextToSpeechRequest { Text = "hi" });

        Assert.Contains("tts.mp3", result.Text);
    }

    // ─── speech_to_text ───────────────────────────────────────────────────────

    [Fact]
    public async Task SpeechToTextAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Transcription text here."));

        await client.SpeechToTextAsync(new SpeechToTextRequest { InputFilePath = "/tmp/audio.mp3" });

        Assert.Contains("\"name\":\"speech_to_text\"", ToolCallLine(t));
    }

    [Fact]
    public async Task SpeechToTextAsync_ReturnsTranscription()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Hello, this is a test."));

        var result = await client.SpeechToTextAsync(
            new SpeechToTextRequest { InputFilePath = "/tmp/audio.mp3" });

        Assert.Equal("Hello, this is a test.", result.Text);
    }

    // ─── text_to_sound_effects ────────────────────────────────────────────────

    [Fact]
    public async Task TextToSoundEffectsAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("ok"));

        await client.TextToSoundEffectsAsync(
            new TextToSoundEffectsRequest { Text = "thunder clap" });

        Assert.Contains("\"name\":\"text_to_sound_effects\"", ToolCallLine(t));
    }

    // ─── search_voices ────────────────────────────────────────────────────────

    [Fact]
    public async Task SearchVoicesAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("[]"));

        await client.SearchVoicesAsync(new SearchVoicesRequest { Search = "Adam" });

        Assert.Contains("\"name\":\"search_voices\"", ToolCallLine(t));
    }

    [Fact]
    public async Task SearchVoicesAsync_PassesSearchTerm()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("[]"));

        await client.SearchVoicesAsync(new SearchVoicesRequest { Search = "Rachel" });

        Assert.Contains("Rachel", ToolCallLine(t));
    }

    // ─── list_models ──────────────────────────────────────────────────────────

    [Fact]
    public async Task ListModelsAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("model list"));

        await client.ListModelsAsync();

        Assert.Contains("\"name\":\"list_models\"", ToolCallLine(t));
    }

    // ─── check_subscription ───────────────────────────────────────────────────

    [Fact]
    public async Task CheckSubscriptionAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("{\"tier\":\"free\"}"));

        await client.CheckSubscriptionAsync();

        Assert.Contains("\"name\":\"check_subscription\"", ToolCallLine(t));
    }

    // ─── voice_clone ──────────────────────────────────────────────────────────

    [Fact]
    public async Task VoiceCloneAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Voice cloned successfully: Name: MyVoice"));

        await client.VoiceCloneAsync(new VoiceCloneRequest
        {
            Name = "MyVoice",
            Files = new[] { "/tmp/sample.mp3" },
        });

        Assert.Contains("\"name\":\"voice_clone\"", ToolCallLine(t));
    }

    [Fact]
    public async Task VoiceCloneAsync_ReturnsSuccessMessage()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Voice cloned successfully: Name: MyVoice ID: abc123"));

        var result = await client.VoiceCloneAsync(new VoiceCloneRequest
        {
            Name = "MyVoice",
            Files = new[] { "/tmp/sample.mp3" },
        });

        Assert.Contains("abc123", result.Text);
    }

    // ─── isolate_audio ────────────────────────────────────────────────────────

    [Fact]
    public async Task IsolateAudioAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("ok"));

        await client.IsolateAudioAsync(new IsolateAudioRequest { InputFilePath = "/tmp/a.mp3" });

        Assert.Contains("\"name\":\"isolate_audio\"", ToolCallLine(t));
    }

    // ─── speech_to_speech ────────────────────────────────────────────────────

    [Fact]
    public async Task SpeechToSpeechAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("ok"));

        await client.SpeechToSpeechAsync(new SpeechToSpeechRequest { InputFilePath = "/tmp/a.mp3" });

        Assert.Contains("\"name\":\"speech_to_speech\"", ToolCallLine(t));
    }

    // ─── text_to_voice ────────────────────────────────────────────────────────

    [Fact]
    public async Task TextToVoiceAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("preview1.mp3"));

        await client.TextToVoiceAsync(new TextToVoiceRequest { VoiceDescription = "A deep, calm male voice" });

        Assert.Contains("\"name\":\"text_to_voice\"", ToolCallLine(t));
    }

    // ─── create_agent ────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAgentAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Agent created successfully: Name: Bot, Agent ID: ag_001"));

        await client.CreateAgentAsync(new CreateAgentRequest
        {
            Name = "Bot",
            FirstMessage = "Hi!",
            SystemPrompt = "You are a helpful assistant.",
        });

        Assert.Contains("\"name\":\"create_agent\"", ToolCallLine(t));
    }

    // ─── make_outbound_call ───────────────────────────────────────────────────

    [Fact]
    public async Task MakeOutboundCallAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Outbound call initiated."));

        await client.MakeOutboundCallAsync(new MakeOutboundCallRequest
        {
            AgentId = "ag_001",
            AgentPhoneNumberId = "ph_001",
            ToNumber = "+15551234567",
        });

        Assert.Contains("\"name\":\"make_outbound_call\"", ToolCallLine(t));
    }

    [Fact]
    public async Task MakeOutboundCallAsync_PassesPhoneNumber()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("ok"));
        const string phone = "+34612345678";

        await client.MakeOutboundCallAsync(new MakeOutboundCallRequest
        {
            AgentId = "ag_001",
            AgentPhoneNumberId = "ph_001",
            ToNumber = phone,
        });

        using var doc = JsonDocument.Parse(ToolCallLine(t));
        var toNumber = doc.RootElement
            .GetProperty("params")
            .GetProperty("arguments")
            .GetProperty("to_number")
            .GetString();

        Assert.Equal(phone, toNumber);
    }

    // ─── list_agents ─────────────────────────────────────────────────────────

    [Fact]
    public async Task ListAgentsAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Available agents: Bot (ID: ag_001)"));

        await client.ListAgentsAsync();

        Assert.Contains("\"name\":\"list_agents\"", ToolCallLine(t));
    }

    // ─── list_phone_numbers ──────────────────────────────────────────────────

    [Fact]
    public async Task ListPhoneNumbersAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("Phone Numbers: +15551234567"));

        await client.ListPhoneNumbersAsync();

        Assert.Contains("\"name\":\"list_phone_numbers\"", ToolCallLine(t));
    }

    // ─── compose_music ────────────────────────────────────────────────────────

    [Fact]
    public async Task ComposeMusicAsync_SendsCorrectToolName()
    {
        var (t, client) = Create();
        t.EnqueueResponse(TextOk("ok"));

        await client.ComposeMusicAsync(new ComposeMusicRequest { Prompt = "Calm piano melody" });

        Assert.Contains("\"name\":\"compose_music\"", ToolCallLine(t));
    }
}
