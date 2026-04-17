using System.Text.Json.Serialization;

namespace ElevenLabs.McpClient.ElevenLabs.Models;

// ─── create_agent ────────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>create_agent</c> tool.</summary>
public sealed class CreateAgentRequest
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("first_message")]
    public required string FirstMessage { get; init; }

    [JsonPropertyName("system_prompt")]
    public required string SystemPrompt { get; init; }

    [JsonPropertyName("voice_id")]
    public string? VoiceId { get; init; }

    [JsonPropertyName("language")]
    public string Language { get; init; } = "en";

    [JsonPropertyName("llm")]
    public string Llm { get; init; } = "gemini-2.0-flash-001";

    [JsonPropertyName("temperature")]
    public float Temperature { get; init; } = 0.5f;

    [JsonPropertyName("max_tokens")]
    public int? MaxTokens { get; init; }

    [JsonPropertyName("asr_quality")]
    public string AsrQuality { get; init; } = "high";

    [JsonPropertyName("model_id")]
    public string ModelId { get; init; } = "eleven_turbo_v2";

    [JsonPropertyName("optimize_streaming_latency")]
    public int OptimizeStreamingLatency { get; init; } = 3;

    [JsonPropertyName("stability")]
    public float Stability { get; init; } = 0.5f;

    [JsonPropertyName("similarity_boost")]
    public float SimilarityBoost { get; init; } = 0.8f;

    [JsonPropertyName("turn_timeout")]
    public int TurnTimeout { get; init; } = 7;

    [JsonPropertyName("max_duration_seconds")]
    public int MaxDurationSeconds { get; init; } = 300;

    [JsonPropertyName("record_voice")]
    public bool RecordVoice { get; init; } = true;

    [JsonPropertyName("retention_days")]
    public int RetentionDays { get; init; } = 730;
}

// ─── get_agent ───────────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>get_agent</c> tool.</summary>
public sealed class GetAgentRequest
{
    [JsonPropertyName("agent_id")]
    public required string AgentId { get; init; }
}

// ─── add_knowledge_base_to_agent ─────────────────────────────────────────────

/// <summary>Arguments for the <c>add_knowledge_base_to_agent</c> tool.</summary>
public sealed class AddKnowledgeBaseToAgentRequest
{
    [JsonPropertyName("agent_id")]
    public required string AgentId { get; init; }

    [JsonPropertyName("knowledge_base_name")]
    public required string KnowledgeBaseName { get; init; }

    /// <summary>Public URL to scrape. Mutually exclusive with <see cref="InputFilePath"/> and <see cref="Text"/>.</summary>
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    /// <summary>Server-side file path. Mutually exclusive with <see cref="Url"/> and <see cref="Text"/>.</summary>
    [JsonPropertyName("input_file_path")]
    public string? InputFilePath { get; init; }

    /// <summary>Inline text content. Mutually exclusive with <see cref="Url"/> and <see cref="InputFilePath"/>.</summary>
    [JsonPropertyName("text")]
    public string? Text { get; init; }
}

// ─── get_conversation ────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>get_conversation</c> tool.</summary>
public sealed class GetConversationRequest
{
    [JsonPropertyName("conversation_id")]
    public required string ConversationId { get; init; }
}

// ─── list_conversations ──────────────────────────────────────────────────────

/// <summary>Arguments for the <c>list_conversations</c> tool.</summary>
public sealed class ListConversationsRequest
{
    [JsonPropertyName("agent_id")]
    public string? AgentId { get; init; }

    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }

    [JsonPropertyName("call_start_before_unix")]
    public long? CallStartBeforeUnix { get; init; }

    [JsonPropertyName("call_start_after_unix")]
    public long? CallStartAfterUnix { get; init; }

    [JsonPropertyName("page_size")]
    public int PageSize { get; init; } = 30;

    [JsonPropertyName("max_length")]
    public int MaxLength { get; init; } = 10000;
}
