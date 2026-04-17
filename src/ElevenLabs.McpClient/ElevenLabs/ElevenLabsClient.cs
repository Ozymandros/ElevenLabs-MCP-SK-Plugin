using System.Text.Json;
using ElevenLabs.McpClient.ElevenLabs.Models;
using ElevenLabs.McpClient.Protocol;

namespace ElevenLabs.McpClient.ElevenLabs;

/// <summary>
/// High-level, strongly-typed client for every ElevenLabs MCP tool.
/// Each public method maps 1:1 to a tool exposed by <c>elevenlabs-mcp</c>.
/// </summary>
public sealed class ElevenLabsClient : IElevenLabsClient
{
    private readonly McpStdioClient _rpc;

    public ElevenLabsClient(McpStdioClient rpc) => _rpc = rpc;

    // ─── Audio generation ─────────────────────────────────────────────────────

    /// <summary>
    /// Convert text to speech.
    /// Returns file path(s) or base-64 audio depending on the server's output mode.
    /// </summary>
    public async Task<AudioFileResult> TextToSpeechAsync(
        TextToSpeechRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.TextToSpeech, request, cancellationToken).ConfigureAwait(false);
        return ParseAudioResult(result);
    }

    /// <summary>Transcribe speech from an audio file.</summary>
    public async Task<TextResult> SpeechToTextAsync(
        SpeechToTextRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.SpeechToText, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>Generate a sound effect from a text description.</summary>
    public async Task<AudioFileResult> TextToSoundEffectsAsync(
        TextToSoundEffectsRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.TextToSoundEffects, request, cancellationToken).ConfigureAwait(false);
        return ParseAudioResult(result);
    }

    /// <summary>Transform audio from one voice to another.</summary>
    public async Task<AudioFileResult> SpeechToSpeechAsync(
        SpeechToSpeechRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.SpeechToSpeech, request, cancellationToken).ConfigureAwait(false);
        return ParseAudioResult(result);
    }

    /// <summary>Isolate (remove background noise from) audio.</summary>
    public async Task<AudioFileResult> IsolateAudioAsync(
        IsolateAudioRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.IsolateAudio, request, cancellationToken).ConfigureAwait(false);
        return ParseAudioResult(result);
    }

    /// <summary>Compose music from a text prompt or composition plan.</summary>
    public async Task<AudioFileResult> ComposeMusicAsync(
        ComposeMusicRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.ComposeMusic, request, cancellationToken).ConfigureAwait(false);
        return ParseAudioResult(result);
    }

    /// <summary>
    /// Create a structured composition plan for music generation.
    /// Free of charge; subject to rate limits.
    /// </summary>
    public async Task<TextResult> CreateCompositionPlanAsync(
        CreateCompositionPlanRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.CreateCompositionPlan, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>Play an audio file on the server. Supports WAV and MP3.</summary>
    public async Task<TextResult> PlayAudioAsync(
        PlayAudioRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.PlayAudio, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    // ─── Voice management ─────────────────────────────────────────────────────

    /// <summary>Search voices already in the user's ElevenLabs voice library.</summary>
    public async Task<IReadOnlyList<VoiceInfo>> SearchVoicesAsync(
        SearchVoicesRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.SearchVoices, request, cancellationToken).ConfigureAwait(false);
        return ParseJsonList<VoiceInfo>(result);
    }

    /// <summary>Get details of a specific voice by ID.</summary>
    public async Task<VoiceInfo> GetVoiceAsync(
        GetVoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.GetVoice, request, cancellationToken).ConfigureAwait(false);
        return ParseJsonObject<VoiceInfo>(result);
    }

    /// <summary>Create an instant voice clone from audio sample files.</summary>
    public async Task<TextResult> VoiceCloneAsync(
        VoiceCloneRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.VoiceClone, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>
    /// Generate three voice previews from a text description.
    /// Returns a list of audio results (one per preview).
    /// </summary>
    public async Task<IReadOnlyList<AudioFileResult>> TextToVoiceAsync(
        TextToVoiceRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.TextToVoice, request, cancellationToken).ConfigureAwait(false);

        // Each preview produces one content item.
        return result.Content
            .Select(c => new AudioFileResult
            {
                Text = c.Text ?? string.Empty,
                Base64Data = c.Data,
                MimeType = c.MimeType,
            })
            .ToList();
    }

    /// <summary>Add a generated voice preview to the voice library.</summary>
    public async Task<TextResult> CreateVoiceFromPreviewAsync(
        CreateVoiceFromPreviewRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.CreateVoiceFromPreview, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>Search across the entire ElevenLabs shared voice library.</summary>
    public async Task<TextResult> SearchVoiceLibraryAsync(
        SearchVoiceLibraryRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.SearchVoiceLibrary, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    // ─── Models ───────────────────────────────────────────────────────────────

    /// <summary>List all available ElevenLabs synthesis models.</summary>
    public async Task<TextResult> ListModelsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.ListModels, new { }, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    // ─── Account ──────────────────────────────────────────────────────────────

    /// <summary>Check current subscription status and usage.</summary>
    public async Task<TextResult> CheckSubscriptionAsync(CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.CheckSubscription, new { }, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    // ─── Conversational AI agents ─────────────────────────────────────────────

    /// <summary>Create a new conversational AI agent.</summary>
    public async Task<TextResult> CreateAgentAsync(
        CreateAgentRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.CreateAgent, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>List all conversational AI agents in the account.</summary>
    public async Task<TextResult> ListAgentsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.ListAgents, new { }, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>Get details about a specific conversational AI agent.</summary>
    public async Task<TextResult> GetAgentAsync(
        GetAgentRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.GetAgent, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>Add a knowledge-base document to an agent.</summary>
    public async Task<TextResult> AddKnowledgeBaseToAgentAsync(
        AddKnowledgeBaseToAgentRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.AddKnowledgeBaseToAgent, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>Get a conversation with its full transcript.</summary>
    public async Task<TextResult> GetConversationAsync(
        GetConversationRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.GetConversation, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>List agent conversations with optional filters.</summary>
    public async Task<TextResult> ListConversationsAsync(
        ListConversationsRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.ListConversations, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    // ─── Telephony ────────────────────────────────────────────────────────────

    /// <summary>Make an outbound call using an ElevenLabs agent (Twilio or SIP trunk).</summary>
    public async Task<TextResult> MakeOutboundCallAsync(
        MakeOutboundCallRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.MakeOutboundCall, request, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    /// <summary>List all phone numbers associated with the account.</summary>
    public async Task<TextResult> ListPhoneNumbersAsync(CancellationToken cancellationToken = default)
    {
        var result = await _rpc.CallToolAsync(
            ElevenLabsToolNames.ListPhoneNumbers, new { }, cancellationToken).ConfigureAwait(false);
        return new TextResult { Text = GetFirstText(result) };
    }

    // ─── Private helpers ──────────────────────────────────────────────────────

    private static string GetFirstText(McpCallToolResult result)
    {
        var text = result.Content.FirstOrDefault(c => c.Type == "text")?.Text;
        return text ?? string.Empty;
    }

    private static AudioFileResult ParseAudioResult(McpCallToolResult result)
    {
        // Prefer a resource (binary) content item; fall back to text.
        var resource = result.Content.FirstOrDefault(c => c.Type == "resource" || c.Data is not null);
        if (resource is not null)
        {
            return new AudioFileResult
            {
                Text = resource.Text ?? string.Empty,
                Base64Data = resource.Data,
                MimeType = resource.MimeType,
            };
        }

        return new AudioFileResult { Text = GetFirstText(result) };
    }

    private static T ParseJsonObject<T>(McpCallToolResult result)
    {
        var json = GetFirstText(result);
        return JsonSerializer.Deserialize<T>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
               ?? throw new InvalidOperationException($"Failed to deserialize {typeof(T).Name} from: {json}");
    }

    private static IReadOnlyList<T> ParseJsonList<T>(McpCallToolResult result)
    {
        var json = GetFirstText(result);
        if (string.IsNullOrWhiteSpace(json)) return Array.Empty<T>();

        return JsonSerializer.Deserialize<T[]>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
               ?? Array.Empty<T>();
    }
}
