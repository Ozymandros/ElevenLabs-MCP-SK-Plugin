using System.Text.Json;
using System.Text.Json.Serialization;
using ElevenLabs.McpClient.Protocol;
using ElevenLabs.McpClient.Transport;

namespace ElevenLabs.McpClient;

/// <summary>
/// Thin MCP JSON-RPC client that sits on top of any <see cref="IMcpStdioTransport"/>.
/// Handles the MCP initialization handshake automatically and exposes
/// <see cref="CallToolAsync{TArguments}"/> for tool invocations.
/// </summary>
public sealed class McpStdioClient : IAsyncDisposable
{
    private readonly IMcpStdioTransport _transport;
    private readonly JsonSerializerOptions _json;
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    private bool _initialized;

    /// <param name="transport">The underlying stdio transport (process or in-memory fake for tests).</param>
    /// <param name="jsonOptions">
    /// Optional custom serializer options.  Defaults to camelCase, null-ignore, and enum-as-string.
    /// </param>
    public McpStdioClient(IMcpStdioTransport transport, JsonSerializerOptions? jsonOptions = null)
    {
        _transport = transport;
        _json = jsonOptions ?? CreateDefaultOptions();
    }

    // ─── Public API ──────────────────────────────────────────────────────────

    /// <summary>
    /// Calls an ElevenLabs MCP tool by name.
    /// Performs the MCP <c>initialize</c> handshake on the first invocation.
    /// </summary>
    /// <typeparam name="TArguments">Strongly-typed tool input.</typeparam>
    /// <param name="toolName">MCP tool name, e.g. <c>text_to_speech</c>.</param>
    /// <param name="arguments">Tool arguments.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The raw <see cref="McpCallToolResult"/> from the server.</returns>
    /// <exception cref="McpException">
    /// Thrown if the server returns a JSON-RPC error or if <c>isError</c> is true in the result.
    /// </exception>
    public async Task<McpCallToolResult> CallToolAsync<TArguments>(
        string toolName,
        TArguments arguments,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);

        var @params = new McpCallToolParams<TArguments>
        {
            Name = toolName,
            Arguments = arguments,
        };

        var result = await SendAsync<McpCallToolParams<TArguments>, McpCallToolResult>(
            method: "tools/call",
            @params: @params,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        if (result.IsError)
        {
            var errorText = result.Content.FirstOrDefault(c => c.Type == "text")?.Text
                            ?? "Tool returned an error with no message.";
            throw new McpException(errorText);
        }

        return result;
    }

    /// <summary>
    /// Low-level generic JSON-RPC send, exposed for unit testing and advanced scenarios.
    /// Does NOT perform the MCP initialization handshake.
    /// </summary>
    public async Task<TResult> SendAsync<TParams, TResult>(
        string method,
        TParams @params,
        CancellationToken cancellationToken = default)
    {
        var requestId = Guid.NewGuid().ToString("N");
        var request = new JsonRpcRequest<TParams>
        {
            Method = method,
            Params = @params,
            Id = requestId,
        };

        var line = JsonSerializer.Serialize(request, _json);

        // Serialize concurrent callers — the stdio channel is not multiplexed.
        await _sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await _transport.WriteLineAsync(line, cancellationToken).ConfigureAwait(false);
            return await ReadMatchingResponseAsync<TResult>(requestId, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    /// <inheritdoc/>
    public ValueTask DisposeAsync() => _transport.DisposeAsync();

    // ─── MCP initialization ──────────────────────────────────────────────────

    private async Task EnsureInitializedAsync(CancellationToken cancellationToken)
    {
        if (_initialized) return;

        await _sendLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_initialized) return; // Double-checked locking.

            await PerformInitializeAsync(cancellationToken).ConfigureAwait(false);
            _initialized = true;
        }
        finally
        {
            _sendLock.Release();
        }
    }

    private async Task PerformInitializeAsync(CancellationToken cancellationToken)
    {
        // 1. Send initialize request.
        var initId = Guid.NewGuid().ToString("N");
        var initRequest = new JsonRpcRequest<McpInitializeParams>
        {
            Method = "initialize",
            Params = new McpInitializeParams(),
            Id = initId,
        };
        var initLine = JsonSerializer.Serialize(initRequest, _json);
        await _transport.WriteLineAsync(initLine, cancellationToken).ConfigureAwait(false);

        // 2. Read the initialize response (may skip notification lines).
        await ReadMatchingResponseAsync<McpInitializeResult>(initId, cancellationToken)
            .ConfigureAwait(false);

        // 3. Send initialized notification (no response expected).
        var notificationLine = JsonSerializer.Serialize(
            new JsonRpcNotification<object>
            {
                Method = "notifications/initialized",
                Params = new { },
            },
            _json);
        await _transport.WriteLineAsync(notificationLine, cancellationToken).ConfigureAwait(false);
    }

    // ─── Read loop ───────────────────────────────────────────────────────────

    /// <summary>
    /// Reads lines from the transport until a JSON-RPC response with the matching <paramref name="requestId"/> is found.
    /// Notification lines (no "id" field) are silently discarded.
    /// </summary>
    private async Task<TResult> ReadMatchingResponseAsync<TResult>(
        string requestId,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            var responseLine = await _transport.ReadLineAsync(cancellationToken).ConfigureAwait(false);

            if (responseLine is null)
                throw new IOException("MCP server closed the stdio stream.");

            // Skip empty lines.
            if (string.IsNullOrWhiteSpace(responseLine))
                continue;

            // Peek at the "id" field cheaply.
            using var doc = JsonDocument.Parse(responseLine);
            if (!doc.RootElement.TryGetProperty("id", out var idElement))
                continue; // notification — skip.

            var id = idElement.GetString();
            if (id != requestId)
                continue; // response for a different request — skip.

            var response = JsonSerializer.Deserialize<JsonRpcResponse<TResult>>(responseLine, _json)
                           ?? throw new InvalidOperationException("Deserialized a null JSON-RPC response.");

            if (response.Error is not null)
                throw new McpException(response.Error.Code, response.Error.Message);

            if (response.Result is null)
                throw new InvalidOperationException("JSON-RPC response has a null result.");

            return response.Result;
        }
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private static JsonSerializerOptions CreateDefaultOptions() => new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };
}
