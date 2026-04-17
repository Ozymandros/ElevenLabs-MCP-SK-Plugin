using System.ComponentModel;
using ElevenLabs.McpClient.ElevenLabs;
using ElevenLabs.McpClient.ElevenLabs.Models;
using Microsoft.SemanticKernel;

namespace ElevenLabs.McpClient.SkAdapter;

/// <summary>
/// Semantic Kernel plugin wrapper around <see cref="IElevenLabsClient"/>.
/// </summary>
public sealed class ElevenLabsKernelPlugin
{
    private readonly IElevenLabsClient _client;

    public ElevenLabsKernelPlugin(IElevenLabsClient client)
    {
        _client = client;
    }

    [KernelFunction("text_to_speech")]
    [Description("Convert text to speech and return the server response message.")]
    public async Task<string> TextToSpeechAsync(
        [Description("Text to synthesize.")] string text,
        CancellationToken cancellationToken = default)
    {
        var result = await _client.TextToSpeechAsync(new TextToSpeechRequest
        {
            Text = text,
        }, cancellationToken).ConfigureAwait(false);

        return result.Text;
    }

    [KernelFunction("check_subscription")]
    [Description("Get current ElevenLabs account subscription and usage status.")]
    public async Task<string> CheckSubscriptionAsync(CancellationToken cancellationToken = default)
    {
        var result = await _client.CheckSubscriptionAsync(cancellationToken).ConfigureAwait(false);
        return result.Text;
    }

    [KernelFunction("list_models")]
    [Description("List available ElevenLabs synthesis models.")]
    public async Task<string> ListModelsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _client.ListModelsAsync(cancellationToken).ConfigureAwait(false);
        return result.Text;
    }

    [KernelFunction("search_voices")]
    [Description("Search voices in the current ElevenLabs account.")]
    public async Task<IReadOnlyList<VoiceInfo>> SearchVoicesAsync(
        [Description("Search term for voice names.")] string? search = null,
        CancellationToken cancellationToken = default)
    {
        return await _client.SearchVoicesAsync(new SearchVoicesRequest
        {
            Search = search,
        }, cancellationToken).ConfigureAwait(false);
    }
}
