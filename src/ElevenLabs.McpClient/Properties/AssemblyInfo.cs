using System.Runtime.CompilerServices;

// Allow the unit-test project to access internal protocol types
// (McpInitializeResult, McpServerInfo, etc.) needed for fake transport helpers.
[assembly: InternalsVisibleTo("ElevenLabs.McpClient.Tests")]
