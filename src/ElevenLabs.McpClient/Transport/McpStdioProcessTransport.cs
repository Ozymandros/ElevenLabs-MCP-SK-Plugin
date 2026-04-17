using System.Diagnostics;

namespace ElevenLabs.McpClient.Transport;

/// <summary>
/// Spawns a child process and exposes its stdin / stdout as an <see cref="IMcpStdioTransport"/>.
/// Works identically for <c>uvx elevenlabs-mcp</c> and
/// <c>docker run --rm -i … elevenlabs/elevenlabs-mcp</c>.
/// </summary>
public sealed class McpStdioProcessTransport : IMcpStdioTransport
{
    private readonly Process _process;
    private readonly StreamWriter _stdin;
    private readonly StreamReader _stdout;
    private readonly StreamReader _stderr;
    private readonly CancellationTokenSource _stderrPumpCts = new();
    private readonly Task _stderrPumpTask;
    private readonly List<string> _stderrLines = [];
    private readonly object _stderrLock = new();
    private bool _disposed;

    /// <param name="fileName">Executable to launch (e.g. <c>uvx</c>, <c>docker</c>).</param>
    /// <param name="arguments">Command-line arguments as a single string.</param>
    /// <param name="environment">Extra environment variables merged into the child's environment.</param>
    /// <param name="workingDirectory">Working directory; defaults to <see cref="Environment.CurrentDirectory"/>.</param>
    public McpStdioProcessTransport(
        string fileName,
        string arguments,
        IReadOnlyDictionary<string, string>? environment = null,
        string? workingDirectory = null)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            WorkingDirectory = workingDirectory ?? Environment.CurrentDirectory,
        };

        if (environment is not null)
        {
            foreach (var (key, value) in environment)
                psi.Environment[key] = value;
        }

        _process = new Process { StartInfo = psi };
        _process.Start();

        _stdin = _process.StandardInput;
        _stdout = _process.StandardOutput;
        _stderr = _process.StandardError;
        _stderrPumpTask = PumpStderrAsync(_stderrPumpCts.Token);
    }

    /// <inheritdoc/>
    public Task WriteLineAsync(string line, CancellationToken cancellationToken = default)
        => _stdin.WriteLineAsync(line.AsMemory(), cancellationToken);

    /// <inheritdoc/>
    public Task<string?> ReadLineAsync(CancellationToken cancellationToken = default)
        => _stdout.ReadLineAsync(cancellationToken).AsTask();

    /// <summary>
    /// Captured stderr output from the child process (best effort, newest 200 lines).
    /// Useful for diagnostics when process startup or tool calls fail.
    /// </summary>
    public string StderrText
    {
        get
        {
            lock (_stderrLock)
            {
                return string.Join(Environment.NewLine, _stderrLines);
            }
        }
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        try
        {
            _stderrPumpCts.Cancel();
            _stdin.Close();
            if (!_process.HasExited)
                _process.Kill(entireProcessTree: true);
        }
        catch
        {
            // Best-effort cleanup — swallow all errors.
        }

        await _process.WaitForExitAsync().ConfigureAwait(false);
        await _stderrPumpTask.ConfigureAwait(false);
        _stderrPumpCts.Dispose();
        _process.Dispose();
    }

    private async Task PumpStderrAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var line = await _stderr.ReadLineAsync(cancellationToken).ConfigureAwait(false);
                if (line is null)
                {
                    break;
                }

                lock (_stderrLock)
                {
                    _stderrLines.Add(line);
                    if (_stderrLines.Count > 200)
                    {
                        _stderrLines.RemoveAt(0);
                    }
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected during disposal.
        }
    }
}
