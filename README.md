# ElevenLabs MCP .NET Monorepo

Production-focused .NET monorepo for building against [`elevenlabs-mcp`](https://github.com/elevenlabs/elevenlabs-mcp) over stdio.

## Packages

- `src/ElevenLabs.McpClient`: strongly typed MCP stdio client.
- `src/ElevenLabs.McpClient.SkAdapter`: Semantic Kernel plugin adapter built on top of `IElevenLabsClient`.
- `src/ElevenLabs.McpClient.Samples/ConsoleSample`: local CLI sample.
- `src/ElevenLabs.McpClient.Samples/SkSample`: Semantic Kernel sample.

## Build And Test

```powershell
dotnet restore ElevenLabs.McpClient.sln
dotnet run --project tools/ElevenLabs.McpClient.Codegen -- verify
dotnet build ElevenLabs.McpClient.sln -c Release
dotnet test tests/ElevenLabs.McpClient.Tests/ElevenLabs.McpClient.Tests.csproj -c Release
```

Run live tests (requires `ELEVENLABS_API_KEY` and local `uvx` or Docker):

```powershell
dotnet test tests/ElevenLabs.McpClient.IntegrationTests/ElevenLabs.McpClient.IntegrationTests.csproj -c Release --filter "Category=Integration"
```

## Deterministic Tool Codegen

Source of truth files:

- `tools/elevenlabs-tools.json`: curated tool manifest used for generated constants.
- `tools/schema/server.json`: downloaded upstream server descriptor.

Commands:

```powershell
dotnet run --project tools/ElevenLabs.McpClient.Codegen -- generate
dotnet run --project tools/ElevenLabs.McpClient.Codegen -- verify
```

`generate` refreshes generated tool constants and stores the upstream `server.json` snapshot.

## CI And Release

- CI validates format, codegen freshness, build, and tests.
- Release packs both NuGet packages:
  - `ElevenLabs.McpClient`
  - `ElevenLabs.McpClient.SkAdapter`

## Migration Note

Legacy artifacts were removed from this repository. The canonical solution is now `ElevenLabs.McpClient.sln`.
