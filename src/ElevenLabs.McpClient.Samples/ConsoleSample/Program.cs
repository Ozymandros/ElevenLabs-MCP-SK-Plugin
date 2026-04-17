// ─── ElevenLabs MCP Client — Console Sample ──────────────────────────────────
// Demonstrates: spawn elevenlabs-mcp via uvx → TTS → save WAV → exit.
//
// Requirements:
//   • uvx installed:           https://github.com/astral-sh/uv
//   • ELEVENLABS_API_KEY env var set
//
// Run:
//   ELEVENLABS_API_KEY=sk-... dotnet run --project src/ElevenLabs.McpClient.Samples/ConsoleSample

using ElevenLabs.McpClient;
using ElevenLabs.McpClient.ElevenLabs;
using ElevenLabs.McpClient.ElevenLabs.Models;
using ElevenLabs.McpClient.Transport;

var apiKey = Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY")
    ?? throw new InvalidOperationException("Set the ELEVENLABS_API_KEY environment variable.");

Console.WriteLine("Connecting to elevenlabs-mcp via uvx…");

await using var transport = new McpStdioProcessTransport(
    fileName: "uvx",
    arguments: "elevenlabs-mcp",
    environment: new Dictionary<string, string>
    {
        ["ELEVENLABS_API_KEY"] = apiKey,
        // Uncomment to get base-64 audio back instead of server-side files:
        // ["ELEVENLABS_MCP_OUTPUT_MODE"] = "resources",
    });

var rpc = new McpStdioClient(transport);
var eleven = new ElevenLabsClient(rpc);

// ── 1. Check subscription ────────────────────────────────────────────────────
Console.WriteLine("\n── Subscription status ─────────────────────────────────");
var sub = await eleven.CheckSubscriptionAsync();
Console.WriteLine(sub.Text);

// ── 2. Search voices ─────────────────────────────────────────────────────────
Console.WriteLine("\n── Available voices matching 'Adam' ────────────────────");
var voices = await eleven.SearchVoicesAsync(new SearchVoicesRequest { Search = "Adam" });
foreach (var v in voices)
    Console.WriteLine($"  {v.Name} ({v.Id}) – {v.Category}");

// ── 3. Text-to-speech ────────────────────────────────────────────────────────
Console.WriteLine("\n── Text-to-speech ──────────────────────────────────────");

var ttsResult = await eleven.TextToSpeechAsync(new TextToSpeechRequest
{
    Text = "Hola Andreu, això ve d'un client MCP tipat en punt NET.",
    Language = "es",
    OutputFormat = "mp3_44100_128",
});

Console.WriteLine($"Result: {ttsResult.Text}");

// If the server returned base-64 audio (resources mode), save it locally.
if (ttsResult.Base64Data is not null)
{
    var bytes = Convert.FromBase64String(ttsResult.Base64Data);
    const string outFile = "output.mp3";
    await File.WriteAllBytesAsync(outFile, bytes);
    Console.WriteLine($"Audio saved to: {outFile}");
}

Console.WriteLine("\nDone.");
