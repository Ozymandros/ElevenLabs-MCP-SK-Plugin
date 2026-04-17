using System.Text.Json;
using System.Text.Json.Serialization;

namespace ElevenLabs.McpClient.Protocol;

/// <summary>JSON-RPC 2.0 request envelope.</summary>
public sealed class JsonRpcRequest<TParams>
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; } = "2.0";

    [JsonPropertyName("id")]
    public string Id { get; init; } = Guid.NewGuid().ToString("N");

    [JsonPropertyName("method")]
    public required string Method { get; init; }

    [JsonPropertyName("params")]
    public TParams? Params { get; init; }
}

/// <summary>JSON-RPC 2.0 notification (no id, no response expected).</summary>
public sealed class JsonRpcNotification<TParams>
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; } = "2.0";

    [JsonPropertyName("method")]
    public required string Method { get; init; }

    [JsonPropertyName("params")]
    public TParams? Params { get; init; }
}

/// <summary>JSON-RPC 2.0 response envelope.</summary>
public sealed class JsonRpcResponse<TResult>
{
    [JsonPropertyName("jsonrpc")]
    public string JsonRpc { get; init; } = "2.0";

    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("result")]
    public TResult? Result { get; init; }

    [JsonPropertyName("error")]
    public JsonRpcError? Error { get; init; }
}

/// <summary>JSON-RPC 2.0 error object.</summary>
public sealed class JsonRpcError
{
    [JsonPropertyName("code")]
    public int Code { get; init; }

    [JsonPropertyName("message")]
    public required string Message { get; init; }

    [JsonPropertyName("data")]
    public JsonElement? Data { get; init; }
}
