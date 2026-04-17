namespace ElevenLabs.McpClient.Transport;

/// <summary>
/// Abstraction over a bidirectional line-oriented byte stream (stdin / stdout of a child process).
/// </summary>
public interface IMcpStdioTransport : IAsyncDisposable
{
    /// <summary>Writes a single line followed by a newline to the underlying stream.</summary>
    Task WriteLineAsync(string line, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the next non-empty line from the underlying stream.
    /// Returns <see langword="null"/> when the stream is closed.
    /// </summary>
    Task<string?> ReadLineAsync(CancellationToken cancellationToken = default);
}
