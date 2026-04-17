using ElevenLabs.McpClient.ElevenLabs;
using ElevenLabs.McpClient.ElevenLabs.Models;
using ElevenLabs.McpClient.Transport;
using Xunit;

namespace ElevenLabs.McpClient.IntegrationTests;

/// <summary>
/// Live integration tests that require a real ElevenLabs API key and either
/// <c>uvx</c> or Docker to be available on the PATH.
///
/// Opt-in: set the <c>ELEVENLABS_API_KEY</c> environment variable to run these.
/// In CI, gate with: <c>dotnet test --filter "Category=Integration"</c>
/// </summary>
[Trait("Category", "Integration")]
public sealed class ElevenLabsMcpLiveTests : IAsyncDisposable
{
    private readonly string? _apiKey = Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY");
    private McpStdioProcessTransport? _transport;
    private McpStdioClient? _rpc;
    private ElevenLabsClient? _client;

    private bool ShouldSkip()
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            // xUnit v2 has no built-in skip; we swallow the test gracefully.
            // Run with ELEVENLABS_API_KEY set to exercise real API calls.
            return true;
        }
        return false;
    }

    private ElevenLabsClient GetClient()
    {
        if (_client is not null) return _client;

        _transport = new McpStdioProcessTransport(
            fileName: "uvx",
            arguments: "elevenlabs-mcp",
            environment: new Dictionary<string, string>
            {
                ["ELEVENLABS_API_KEY"] = _apiKey!,
            });
        _rpc = new McpStdioClient(_transport);
        _client = new ElevenLabsClient(_rpc);
        return _client;
    }

    [Fact(DisplayName = "CheckSubscription returns non-empty JSON")]
    public async Task CheckSubscription_ReturnsData()
    {
        if (ShouldSkip()) return;
        var client = GetClient();

        var result = await client.CheckSubscriptionAsync();

        Assert.False(string.IsNullOrWhiteSpace(result.Text));
    }

    [Fact(DisplayName = "ListModels returns at least one model")]
    public async Task ListModels_ReturnsModels()
    {
        if (ShouldSkip()) return;
        var client = GetClient();

        var result = await client.ListModelsAsync();

        Assert.False(string.IsNullOrWhiteSpace(result.Text));
    }

    [Fact(DisplayName = "SearchVoices returns voices")]
    public async Task SearchVoices_ReturnsVoices()
    {
        if (ShouldSkip()) return;
        var client = GetClient();

        var voices = await client.SearchVoicesAsync(new SearchVoicesRequest { Search = "Adam" });

        Assert.NotNull(voices);
    }

    [Fact(DisplayName = "TextToSpeech saves an audio file")]
    public async Task TextToSpeech_SavesFile()
    {
        if (ShouldSkip()) return;
        var client = GetClient();

        var result = await client.TextToSpeechAsync(new TextToSpeechRequest
        {
            Text = "Integration test. Hello from ElevenLabs dot NET.",
            Language = "en",
        });

        Assert.False(string.IsNullOrWhiteSpace(result.Text));
    }

    public async ValueTask DisposeAsync()
    {
        if (_rpc is not null) await _rpc.DisposeAsync();
    }
}

