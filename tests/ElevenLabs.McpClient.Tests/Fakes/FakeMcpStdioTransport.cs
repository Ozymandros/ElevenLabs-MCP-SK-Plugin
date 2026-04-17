using System.Text.Json;
using ElevenLabs.McpClient.Protocol;
using ElevenLabs.McpClient.Transport;

namespace ElevenLabs.McpClient.Tests.Fakes;

/// <summary>
/// In-memory fake transport for unit tests.
///
/// Design: two queues.
/// <list type="bullet">
/// <item><term>_pending</term><description>
///   Responses waiting to be paired with an incoming request.
///   Each request line popped from here, gets its "id":"auto" replaced with
///   the real request id, and is moved to _ready.
/// </description></item>
/// <item><term>_ready</term><description>
///   Responses whose ids have been fixed and are ready for <see cref="ReadLineAsync"/>.
/// </description></item>
/// </list>
/// This ensures that the init handshake response and subsequent tool responses
/// are always delivered in the correct 1:1 request→response order.
/// </summary>
public sealed class FakeMcpStdioTransport : IMcpStdioTransport
{
    private readonly Queue<string> _pending = new();
    private readonly Queue<string> _ready   = new();
    private readonly List<string>  _written = new();

    // ─── Inspection API ───────────────────────────────────────────────────────

    /// <summary>Every line written by the client, in order.</summary>
    public IReadOnlyList<string> WrittenLines => _written;

    /// <summary>The most recently written line.</summary>
    public string LastWrittenLine => _written.Count > 0
        ? _written[^1]
        : throw new InvalidOperationException("No lines have been written yet.");

    // ─── Enqueue API (fluent) ─────────────────────────────────────────────────

    /// <summary>
    /// Enqueue a raw JSON string to be returned for the next request.
    /// If the string contains <c>"id":"auto"</c> it will be replaced with the
    /// actual request id when matched.
    /// </summary>
    public FakeMcpStdioTransport EnqueueRawResponse(string json)
    {
        _pending.Enqueue(json);
        return this;
    }

    /// <summary>
    /// Enqueue a typed <see cref="JsonRpcResponse{TResult}"/>.
    /// Pass <c>id = "auto"</c> (default) to have the id auto-matched to the request.
    /// </summary>
    public FakeMcpStdioTransport EnqueueResponse<TResult>(TResult result, string id = "auto")
    {
        var envelope = new JsonRpcResponse<TResult> { Id = id, Result = result };
        _pending.Enqueue(JsonSerializer.Serialize(envelope,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
        return this;
    }

    /// <summary>Enqueue a JSON-RPC error response.</summary>
    public FakeMcpStdioTransport EnqueueError(int code, string message, string id = "auto")
    {
        _pending.Enqueue(JsonSerializer.Serialize(new
        {
            jsonrpc = "2.0",
            id,
            error  = new { code, message },
        }));
        return this;
    }

    // ─── IMcpStdioTransport ───────────────────────────────────────────────────

    /// <inheritdoc/>
    public Task WriteLineAsync(string line, CancellationToken cancellationToken = default)
    {
        _written.Add(line);

        // Only requests carry an "id" — notifications don't.
        // When a request comes in, pair it with the next pending response.
        try
        {
            using var doc = JsonDocument.Parse(line);
            if (!doc.RootElement.TryGetProperty("id", out var idElement)) return Task.CompletedTask;

            var actualId = idElement.GetString() ?? string.Empty;

            if (_pending.Count > 0)
            {
                var pending = _pending.Dequeue();

                // Replace the placeholder id with the real request id.
                var fixed_response = pending.Contains("\"id\":\"auto\"")
                    ? pending.Replace("\"id\":\"auto\"", $"\"id\":\"{actualId}\"")
                    : pending;

                _ready.Enqueue(fixed_response);
            }
        }
        catch (JsonException)
        {
            // Malformed lines in tests are ignored.
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<string?> ReadLineAsync(CancellationToken cancellationToken = default)
    {
        if (_ready.TryDequeue(out var line))
            return Task.FromResult<string?>(line);

        return Task.FromResult<string?>(null); // Stream closed.
    }

    /// <inheritdoc/>
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
