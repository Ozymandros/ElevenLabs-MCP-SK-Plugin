using System.Text.Json;
using ElevenLabs.McpClient.Protocol;
using ElevenLabs.McpClient.Tests.Fakes;
using Xunit;

namespace ElevenLabs.McpClient.Tests;

/// <summary>
/// Unit tests for <see cref="McpStdioClient"/>:
/// JSON-RPC serialization, error handling, initialization handshake, ID matching.
/// </summary>
public sealed class McpStdioClientTests
{
    // ─── Helpers ─────────────────────────────────────────────────────────────

    private static (FakeMcpStdioTransport transport, McpStdioClient client) CreatePair()
    {
        var transport = new FakeMcpStdioTransport();
        var client = new McpStdioClient(transport);
        return (transport, client);
    }

    private static McpCallToolResult OkResult(string text) => new()
    {
        Content = new[] { new McpContent { Type = "text", Text = text } },
        IsError = false,
    };

    // ─── Initialization ───────────────────────────────────────────────────────

    [Fact]
    public async Task CallToolAsync_PerformsInitializeHandshakeOnFirstCall()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake()
                 .EnqueueResponse(OkResult("ok"));

        await client.CallToolAsync("any_tool", new { });

        // First written line must be the initialize request.
        var firstLine = transport.WrittenLines[0];
        Assert.Contains("\"method\":\"initialize\"", firstLine);
    }

    [Fact]
    public async Task CallToolAsync_SendsInitializedNotificationAfterHandshake()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake()
                 .EnqueueResponse(OkResult("ok"));

        await client.CallToolAsync("any_tool", new { });

        // Second written line (after initialize request) must be the notification.
        Assert.Contains(transport.WrittenLines,
            l => l.Contains("\"method\":\"notifications/initialized\""));
    }

    [Fact]
    public async Task CallToolAsync_DoesNotRepeatHandshakeOnSubsequentCalls()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake()
                 .EnqueueResponse(OkResult("first"))
                 .EnqueueResponse(OkResult("second"));

        // Enqueue would fail silently if initialize tried again — so two calls must succeed.
        await client.CallToolAsync("tool", new { });
        await client.CallToolAsync("tool", new { });

        var initCount = transport.WrittenLines.Count(l => l.Contains("\"method\":\"initialize\""));
        Assert.Equal(1, initCount);
    }

    // ─── Tool call serialization ──────────────────────────────────────────────

    [Fact]
    public async Task CallToolAsync_WritesToolsCallMethod()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake()
                 .EnqueueResponse(OkResult("ok"));

        await client.CallToolAsync("text_to_speech", new { text = "hello" });

        Assert.Contains(transport.WrittenLines,
            l => l.Contains("\"method\":\"tools/call\""));
    }

    [Fact]
    public async Task CallToolAsync_WritesCorrectToolName()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake()
                 .EnqueueResponse(OkResult("ok"));

        await client.CallToolAsync("text_to_speech", new { });

        var toolCallLine = transport.WrittenLines.First(l => l.Contains("\"tools/call\""));
        Assert.Contains("\"name\":\"text_to_speech\"", toolCallLine);
    }

    [Fact]
    public async Task CallToolAsync_PassesArgumentsCorrectly()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake()
                 .EnqueueResponse(OkResult("ok"));

        await client.CallToolAsync("text_to_speech", new { text = "Hello, world!" });

        var toolCallLine = transport.WrittenLines.First(l => l.Contains("\"tools/call\""));
        Assert.Contains("Hello, world!", toolCallLine);
    }

    [Fact]
    public async Task CallToolAsync_ReturnsResultContent()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake()
                 .EnqueueResponse(OkResult("Success. File saved as: /tmp/tts.mp3"));

        var result = await client.CallToolAsync("text_to_speech", new { });

        Assert.Single(result.Content);
        Assert.Equal("text", result.Content[0].Type);
        Assert.Equal("Success. File saved as: /tmp/tts.mp3", result.Content[0].Text);
    }

    // ─── Error handling ───────────────────────────────────────────────────────

    [Fact]
    public async Task CallToolAsync_ThrowsMcpException_OnJsonRpcError()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake();
        transport.EnqueueError(-32601, "Method not found");

        await Assert.ThrowsAsync<McpException>(
            () => client.CallToolAsync("nonexistent_tool", new { }));
    }

    [Fact]
    public async Task CallToolAsync_ThrowsMcpException_WhenIsErrorTrue()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake();

        var errorResult = new McpCallToolResult
        {
            Content = new[] { new McpContent { Type = "text", Text = "Voice not found." } },
            IsError = true,
        };
        transport.EnqueueResponse(errorResult);

        var ex = await Assert.ThrowsAsync<McpException>(
            () => client.CallToolAsync("text_to_speech", new { }));
        Assert.Contains("Voice not found", ex.Message);
    }

    [Fact]
    public async Task CallToolAsync_ThrowsIOException_WhenStreamClosed()
    {
        var (transport, client) = CreatePair();
        transport.WithInitializeHandshake();
        // No tool response enqueued — stream "closes" returning null.

        await Assert.ThrowsAsync<IOException>(
            () => client.CallToolAsync("text_to_speech", new { }));
    }

    // ─── JSON-RPC low-level ───────────────────────────────────────────────────

    [Fact]
    public async Task SendAsync_IncludesJsonRpc20InRequest()
    {
        var (transport, client) = CreatePair();
        transport.EnqueueResponse(new McpInitializeResult { ProtocolVersion = "2024-11-05" });

        await client.SendAsync<object, McpInitializeResult>("initialize", new { });

        var line = transport.WrittenLines[0];
        Assert.Contains("\"jsonrpc\":\"2.0\"", line);
    }

    [Fact]
    public async Task SendAsync_IncludesUniqueIdInRequest()
    {
        var (transport, client) = CreatePair();
        transport.EnqueueResponse(new McpInitializeResult { ProtocolVersion = "2024-11-05" });
        transport.EnqueueResponse(new McpInitializeResult { ProtocolVersion = "2024-11-05" });

        await client.SendAsync<object, McpInitializeResult>("initialize", new { });
        await client.SendAsync<object, McpInitializeResult>("initialize", new { });

        // Extract ids.
        var ids = transport.WrittenLines
            .Where(l => l.Contains("\"method\":\"initialize\""))
            .Select(l =>
            {
                using var doc = JsonDocument.Parse(l);
                return doc.RootElement.GetProperty("id").GetString();
            })
            .ToList();

        Assert.Equal(2, ids.Count);
        Assert.NotEqual(ids[0], ids[1]);
    }
}
