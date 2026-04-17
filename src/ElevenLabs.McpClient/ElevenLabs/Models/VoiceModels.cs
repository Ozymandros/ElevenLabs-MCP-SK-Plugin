using System.Text.Json.Serialization;

namespace ElevenLabs.McpClient.ElevenLabs.Models;

// ─── search_voices ───────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>search_voices</c> tool.</summary>
public sealed class SearchVoicesRequest
{
    [JsonPropertyName("search")]
    public string? Search { get; init; }

    /// <summary><c>name</c> or <c>created_at_unix</c>.</summary>
    [JsonPropertyName("sort")]
    public string Sort { get; init; } = "name";

    /// <summary><c>asc</c> or <c>desc</c>.</summary>
    [JsonPropertyName("sort_direction")]
    public string SortDirection { get; init; } = "desc";
}

// ─── get_voice ───────────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>get_voice</c> tool.</summary>
public sealed class GetVoiceRequest
{
    [JsonPropertyName("voice_id")]
    public required string VoiceId { get; init; }
}

// ─── voice_clone ─────────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>voice_clone</c> tool.</summary>
public sealed class VoiceCloneRequest
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Absolute paths to audio sample files on the server.</summary>
    [JsonPropertyName("files")]
    public required IReadOnlyList<string> Files { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }
}

// ─── text_to_voice ───────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>text_to_voice</c> tool.</summary>
public sealed class TextToVoiceRequest
{
    [JsonPropertyName("voice_description")]
    public required string VoiceDescription { get; init; }

    /// <summary>Sample text used for the preview. <see langword="null"/> = auto-generate.</summary>
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonPropertyName("output_directory")]
    public string? OutputDirectory { get; init; }
}

// ─── create_voice_from_preview ───────────────────────────────────────────────

/// <summary>Arguments for the <c>create_voice_from_preview</c> tool.</summary>
public sealed class CreateVoiceFromPreviewRequest
{
    [JsonPropertyName("generated_voice_id")]
    public required string GeneratedVoiceId { get; init; }

    [JsonPropertyName("voice_name")]
    public required string VoiceName { get; init; }

    [JsonPropertyName("voice_description")]
    public required string VoiceDescription { get; init; }
}

// ─── search_voice_library ────────────────────────────────────────────────────

/// <summary>Arguments for the <c>search_voice_library</c> tool.</summary>
public sealed class SearchVoiceLibraryRequest
{
    [JsonPropertyName("page")]
    public int Page { get; init; } = 0;

    [JsonPropertyName("page_size")]
    public int PageSize { get; init; } = 10;

    [JsonPropertyName("search")]
    public string? Search { get; init; }
}

// ─── Voice result types ──────────────────────────────────────────────────────

/// <summary>A voice returned from <c>search_voices</c> or <c>get_voice</c>.</summary>
public sealed class VoiceInfo
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonPropertyName("fine_tuning_status")]
    public string? FineTuningStatus { get; init; }
}
