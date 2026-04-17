// ─── ElevenLabs MCP Client — Semantic Kernel Sample ─────────────────────────
// Demonstrates: expose ElevenLabsClient methods as SK KernelFunctions,
// then let the LLM pick the right tool automatically.
//
// Requirements:
//   • ELEVENLABS_API_KEY and OPENAI_API_KEY env vars set
//   • uvx on PATH

using ElevenLabs.McpClient;
using ElevenLabs.McpClient.ElevenLabs;
using ElevenLabs.McpClient.SkAdapter;
using ElevenLabs.McpClient.Transport;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

var apiKey   = Environment.GetEnvironmentVariable("ELEVENLABS_API_KEY")   ?? throw new InvalidOperationException("Set ELEVENLABS_API_KEY.");
var openAiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")      ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");

// ── Build the ElevenLabs client ───────────────────────────────────────────────
await using var transport = new McpStdioProcessTransport(
    fileName: "uvx",
    arguments: "elevenlabs-mcp",
    environment: new Dictionary<string, string> { ["ELEVENLABS_API_KEY"] = apiKey });

var rpc    = new McpStdioClient(transport);
var eleven = new ElevenLabsClient(rpc);
var plugin = new ElevenLabsKernelPlugin(eleven);

// ── Register as SK functions ──────────────────────────────────────────────────
var builder = Kernel.CreateBuilder()
    .AddOpenAIChatCompletion("gpt-4o-mini", openAiKey);

builder.Plugins.AddFromObject(plugin, "ElevenLabs");

var kernel = builder.Build();

var settings = new OpenAIPromptExecutionSettings
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
};

Console.WriteLine("Asking the model to check subscription and speak a sentence…\n");

var result = await kernel.InvokePromptAsync(
    "How many ElevenLabs credits do I have left? Then say 'Hello from Semantic Kernel'.",
    new KernelArguments(settings));

Console.WriteLine(result);
