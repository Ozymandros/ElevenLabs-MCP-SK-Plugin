using ElevenLabs.McpClient.Protocol;

namespace ElevenLabs.McpClient.Tests.Fakes;

/// <summary>
/// Extension methods for <see cref="FakeMcpStdioTransport"/> that enqueue the
/// MCP initialize handshake responses automatically, so individual tests only
/// need to enqueue their tool-call response.
/// </summary>
public static class FakeTransportHelpers
{
    /// <summary>
    /// Enqueues an <c>initialize</c> response so the client's handshake succeeds.
    /// Call this before enqueuing tool responses.
    /// </summary>
    public static FakeMcpStdioTransport WithInitializeHandshake(this FakeMcpStdioTransport transport)
    {
        transport.EnqueueResponse(new McpInitializeResult
        {
            ProtocolVersion = "2024-11-05",
            ServerInfo = new McpServerInfo { Name = "ElevenLabs", Version = "0.9.1" },
        });
        return transport;
    }
}
