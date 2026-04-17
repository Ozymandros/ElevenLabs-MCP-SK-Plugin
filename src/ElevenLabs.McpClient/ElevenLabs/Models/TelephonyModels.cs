using System.Text.Json.Serialization;

namespace ElevenLabs.McpClient.ElevenLabs.Models;

// ─── make_outbound_call ──────────────────────────────────────────────────────

/// <summary>Arguments for the <c>make_outbound_call</c> tool.</summary>
public sealed class MakeOutboundCallRequest
{
    [JsonPropertyName("agent_id")]
    public required string AgentId { get; init; }

    [JsonPropertyName("agent_phone_number_id")]
    public required string AgentPhoneNumberId { get; init; }

    /// <summary>Destination phone number in E.164 format, e.g. <c>+15551234567</c>.</summary>
    [JsonPropertyName("to_number")]
    public required string ToNumber { get; init; }
}
