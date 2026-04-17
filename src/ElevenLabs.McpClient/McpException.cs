namespace ElevenLabs.McpClient;

/// <summary>
/// Thrown when the MCP server returns a JSON-RPC error response,
/// or when a <c>tools/call</c> result has <c>isError: true</c>.
/// </summary>
public sealed class McpException : Exception
{
    /// <summary>JSON-RPC error code, or <c>-1</c> for tool-level errors.</summary>
    public int Code { get; }

    public McpException(int code, string message) : base(message)
        => Code = code;

    public McpException(string message) : base(message)
        => Code = -1;
}
