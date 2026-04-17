using ElevenLabs.McpClient.ElevenLabs.Models;

namespace ElevenLabs.McpClient.ElevenLabs;

/// <summary>
/// Contract for the strongly-typed ElevenLabs MCP tool client.
/// </summary>
public interface IElevenLabsClient
{
    Task<AudioFileResult> TextToSpeechAsync(TextToSpeechRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> SpeechToTextAsync(SpeechToTextRequest request, CancellationToken cancellationToken = default);
    Task<AudioFileResult> TextToSoundEffectsAsync(TextToSoundEffectsRequest request, CancellationToken cancellationToken = default);
    Task<AudioFileResult> SpeechToSpeechAsync(SpeechToSpeechRequest request, CancellationToken cancellationToken = default);
    Task<AudioFileResult> IsolateAudioAsync(IsolateAudioRequest request, CancellationToken cancellationToken = default);
    Task<AudioFileResult> ComposeMusicAsync(ComposeMusicRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> CreateCompositionPlanAsync(CreateCompositionPlanRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> PlayAudioAsync(PlayAudioRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VoiceInfo>> SearchVoicesAsync(SearchVoicesRequest request, CancellationToken cancellationToken = default);
    Task<VoiceInfo> GetVoiceAsync(GetVoiceRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> VoiceCloneAsync(VoiceCloneRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AudioFileResult>> TextToVoiceAsync(TextToVoiceRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> CreateVoiceFromPreviewAsync(CreateVoiceFromPreviewRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> SearchVoiceLibraryAsync(SearchVoiceLibraryRequest request, CancellationToken cancellationToken = default);

    Task<TextResult> ListModelsAsync(CancellationToken cancellationToken = default);
    Task<TextResult> CheckSubscriptionAsync(CancellationToken cancellationToken = default);

    Task<TextResult> CreateAgentAsync(CreateAgentRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> ListAgentsAsync(CancellationToken cancellationToken = default);
    Task<TextResult> GetAgentAsync(GetAgentRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> AddKnowledgeBaseToAgentAsync(AddKnowledgeBaseToAgentRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> GetConversationAsync(GetConversationRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> ListConversationsAsync(ListConversationsRequest request, CancellationToken cancellationToken = default);

    Task<TextResult> MakeOutboundCallAsync(MakeOutboundCallRequest request, CancellationToken cancellationToken = default);
    Task<TextResult> ListPhoneNumbersAsync(CancellationToken cancellationToken = default);
}
