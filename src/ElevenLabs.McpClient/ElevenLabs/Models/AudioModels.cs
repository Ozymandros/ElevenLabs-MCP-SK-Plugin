using System.Text.Json.Serialization;

namespace ElevenLabs.McpClient.ElevenLabs.Models;

// ─── text_to_speech ──────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>text_to_speech</c> tool.</summary>
public sealed class TextToSpeechRequest
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }

    /// <summary>Voice name to search for. Mutually exclusive with <see cref="VoiceId"/>.</summary>
    [JsonPropertyName("voice_name")]
    public string? VoiceName { get; init; }

    /// <summary>Explicit voice ID. Mutually exclusive with <see cref="VoiceName"/>.</summary>
    [JsonPropertyName("voice_id")]
    public string? VoiceId { get; init; }

    [JsonPropertyName("stability")]
    public float Stability { get; init; } = 0.5f;

    [JsonPropertyName("similarity_boost")]
    public float SimilarityBoost { get; init; } = 0.75f;

    [JsonPropertyName("style")]
    public float Style { get; init; } = 0f;

    [JsonPropertyName("use_speaker_boost")]
    public bool UseSpeakerBoost { get; init; } = true;

    [JsonPropertyName("speed")]
    public float Speed { get; init; } = 1.0f;

    [JsonPropertyName("language")]
    public string Language { get; init; } = "en";

    /// <summary>
    /// Output format, e.g. <c>mp3_44100_128</c>, <c>pcm_24000</c>, <c>opus_48000_128</c>.
    /// </summary>
    [JsonPropertyName("output_format")]
    public string OutputFormat { get; init; } = "mp3_44100_128";

    /// <summary>Optional ElevenLabs model ID override.</summary>
    [JsonPropertyName("model_id")]
    public string? ModelId { get; init; }

    /// <summary>Directory where the output file is saved (server-side, files mode).</summary>
    [JsonPropertyName("output_directory")]
    public string? OutputDirectory { get; init; }
}

// ─── speech_to_text ──────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>speech_to_text</c> tool.</summary>
public sealed class SpeechToTextRequest
{
    [JsonPropertyName("input_file_path")]
    public required string InputFilePath { get; init; }

    /// <summary>ISO 639-3 language code. <see langword="null"/> = auto-detect.</summary>
    [JsonPropertyName("language_code")]
    public string? LanguageCode { get; init; }

    /// <summary>Annotate which speaker is talking when <see langword="true"/>.</summary>
    [JsonPropertyName("diarize")]
    public bool Diarize { get; init; } = false;

    [JsonPropertyName("save_transcript_to_file")]
    public bool SaveTranscriptToFile { get; init; } = true;

    [JsonPropertyName("return_transcript_to_client_directly")]
    public bool ReturnTranscriptToClientDirectly { get; init; } = false;

    [JsonPropertyName("output_directory")]
    public string? OutputDirectory { get; init; }
}

// ─── text_to_sound_effects ───────────────────────────────────────────────────

/// <summary>Arguments for the <c>text_to_sound_effects</c> tool.</summary>
public sealed class TextToSoundEffectsRequest
{
    [JsonPropertyName("text")]
    public required string Text { get; init; }

    /// <summary>Duration in seconds (0.5 – 5).</summary>
    [JsonPropertyName("duration_seconds")]
    public float DurationSeconds { get; init; } = 2.0f;

    [JsonPropertyName("output_directory")]
    public string? OutputDirectory { get; init; }

    [JsonPropertyName("output_format")]
    public string OutputFormat { get; init; } = "mp3_44100_128";

    [JsonPropertyName("loop")]
    public bool Loop { get; init; } = false;
}

// ─── speech_to_speech ────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>speech_to_speech</c> tool.</summary>
public sealed class SpeechToSpeechRequest
{
    [JsonPropertyName("input_file_path")]
    public required string InputFilePath { get; init; }

    [JsonPropertyName("voice_name")]
    public string VoiceName { get; init; } = "Adam";

    [JsonPropertyName("output_directory")]
    public string? OutputDirectory { get; init; }
}

// ─── isolate_audio ───────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>isolate_audio</c> tool.</summary>
public sealed class IsolateAudioRequest
{
    [JsonPropertyName("input_file_path")]
    public required string InputFilePath { get; init; }

    [JsonPropertyName("output_directory")]
    public string? OutputDirectory { get; init; }
}

// ─── compose_music ───────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>compose_music</c> tool.</summary>
public sealed class ComposeMusicRequest
{
    /// <summary>Free-form text prompt. Mutually exclusive with <see cref="CompositionPlan"/>.</summary>
    [JsonPropertyName("prompt")]
    public string? Prompt { get; init; }

    [JsonPropertyName("output_directory")]
    public string? OutputDirectory { get; init; }

    /// <summary>Structured composition plan JSON object. Mutually exclusive with <see cref="Prompt"/>.</summary>
    [JsonPropertyName("composition_plan")]
    public object? CompositionPlan { get; init; }

    /// <summary>Music length in ms. Cannot be combined with <see cref="CompositionPlan"/>.</summary>
    [JsonPropertyName("music_length_ms")]
    public int? MusicLengthMs { get; init; }
}

// ─── create_composition_plan ─────────────────────────────────────────────────

/// <summary>Arguments for the <c>create_composition_plan</c> tool.</summary>
public sealed class CreateCompositionPlanRequest
{
    [JsonPropertyName("prompt")]
    public required string Prompt { get; init; }

    [JsonPropertyName("music_length_ms")]
    public int? MusicLengthMs { get; init; }

    [JsonPropertyName("source_composition_plan")]
    public object? SourceCompositionPlan { get; init; }
}

// ─── play_audio ──────────────────────────────────────────────────────────────

/// <summary>Arguments for the <c>play_audio</c> tool.</summary>
public sealed class PlayAudioRequest
{
    [JsonPropertyName("input_file_path")]
    public required string InputFilePath { get; init; }
}

// ─── Shared result types ─────────────────────────────────────────────────────

/// <summary>
/// Generic text result returned by tools whose server output is a plain success/info string
/// (e.g. file paths, status messages, formatted lists).
/// </summary>
public sealed class TextResult
{
    /// <summary>The raw text returned by the MCP server.</summary>
    public required string Text { get; init; }
}

/// <summary>
/// Result returned by audio-generation tools in <em>files</em> output mode.
/// The server saves the file to disk and returns its path.
/// </summary>
public sealed class AudioFileResult
{
    /// <summary>Server-side path to the generated audio file.</summary>
    public required string Text { get; init; }

    /// <summary>
    /// When the server operates in <em>resources</em> mode, the audio is returned as
    /// base-64 encoded binary data in this property instead of being saved to disk.
    /// </summary>
    public string? Base64Data { get; init; }

    /// <summary>MIME type when binary data is present (e.g. <c>audio/mpeg</c>).</summary>
    public string? MimeType { get; init; }
}
