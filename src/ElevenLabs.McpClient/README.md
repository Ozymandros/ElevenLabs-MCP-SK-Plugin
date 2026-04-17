# ElevenLabs.McpClient

Strongly typed .NET client for calling `elevenlabs-mcp` tools over stdio.

## Install

```powershell
dotnet add package ElevenLabs.McpClient
```

## Quickstart

```csharp
using ElevenLabs.McpClient;
using ElevenLabs.McpClient.ElevenLabs;
using ElevenLabs.McpClient.ElevenLabs.Models;
using ElevenLabs.McpClient.Transport;

await using var transport = new McpStdioProcessTransport(
    fileName: "uvx",
    arguments: "elevenlabs-mcp",
    environment: new Dictionary<string, string>
    {
        ["ELEVENLABS_API_KEY"] = Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY") ?? string.Empty,
    });

var rpc = new McpStdioClient(transport);
IElevenLabsClient eleven = new ElevenLabsClient(rpc);

var result = await eleven.TextToSpeechAsync(new TextToSpeechRequest
{
    Text = "Hello from ElevenLabs MCP client.",
});
Console.WriteLine(result.Text);
```

## Hosting Modes

- Local: `uvx elevenlabs-mcp`
- Docker: `docker run --rm -i -e ELEVENLABS_API_KEY=... elevenlabs/elevenlabs-mcp`

Environment variables supported by the server:

- `ELEVENLABS_API_KEY` (required)
- `ELEVENLABS_MCP_OUTPUT_MODE` (`files`, `resources`, `both`)
- `ELEVENLABS_MCP_BASE_PATH`
- `ELEVENLABS_API_RESIDENCY`

## API Surface

The client exposes typed methods for all currently modeled tools:

- Audio: text-to-speech, speech-to-text, sound effects, speech-to-speech, isolation, composition.
- Voice: search/get/clone/create from preview/library search.
- Account and models: subscription, models listing.
- Agents and telephony: agents CRUD-related calls, conversations, outbound calls, phone numbers.

## Testing

```powershell
dotnet test tests/ElevenLabs.McpClient.Tests/ElevenLabs.McpClient.Tests.csproj
dotnet test tests/ElevenLabs.McpClient.IntegrationTests/ElevenLabs.McpClient.IntegrationTests.csproj --filter "Category=Integration"
```

## Codegen

Tool constants are generated deterministically:

```powershell
dotnet run --project tools/ElevenLabs.McpClient.Codegen -- generate
dotnet run --project tools/ElevenLabs.McpClient.Codegen -- verify
```
