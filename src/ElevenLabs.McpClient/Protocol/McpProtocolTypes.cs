using System.Text.Json.Serialization;

namespace ElevenLabs.McpClient.Protocol;

// ─── MCP initialize ──────────────────────────────────────────────────────────

internal sealed class McpInitializeParams
{
    [JsonPropertyName("protocolVersion")]
    public string ProtocolVersion { get; init; } = "2024-11-05";

    [JsonPropertyName("capabilities")]
    public McpClientCapabilities Capabilities { get; init; } = new();

    [JsonPropertyName("clientInfo")]
    public McpClientInfo ClientInfo { get; init; } = new();
}

internal sealed class McpClientCapabilities
{
    // Intentionally empty — we don't advertise any capabilities.
}

internal sealed class McpClientInfo
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = "ElevenLabs.McpClient";

    [JsonPropertyName("version")]
    public string Version { get; init; } = "1.0.0";
}

internal sealed class McpInitializeResult
{
    [JsonPropertyName("protocolVersion")]
    public string ProtocolVersion { get; init; } = string.Empty;

    [JsonPropertyName("serverInfo")]
    public McpServerInfo? ServerInfo { get; init; }
}

internal sealed class McpServerInfo
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; init; } = string.Empty;
}

// ─── MCP tools/call ──────────────────────────────────────────────────────────

internal sealed class McpCallToolParams<TArguments>
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("arguments")]
    public TArguments? Arguments { get; init; }
}

/// <summary>
/// The raw result returned by <c>tools/call</c>.
/// Content items are always present; <see cref="IsError"/> signals server-side failure.
/// </summary>
public sealed class McpCallToolResult
{
    [JsonPropertyName("content")]
    public IReadOnlyList<McpContent> Content { get; init; } = Array.Empty<McpContent>();

    [JsonPropertyName("isError")]
    public bool IsError { get; init; }
}

/// <summary>A single content item inside an MCP tool call response.</summary>
public sealed class McpContent
{
    /// <summary>"text", "image", or "resource".</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = "text";

    /// <summary>Text payload for <c>type == "text"</c>.</summary>
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    /// <summary>Base-64 payload for binary resources.</summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>MIME type for resource/image content.</summary>
    [JsonPropertyName("mimeType")]
    public string? MimeType { get; init; }
}
