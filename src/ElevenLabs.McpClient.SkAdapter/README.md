# ElevenLabs.McpClient.SkAdapter

Semantic Kernel adapter package for `ElevenLabs.McpClient`.

## Usage

```csharp
var rpc = new McpStdioClient(transport);
IElevenLabsClient client = new ElevenLabsClient(rpc);
var plugin = new ElevenLabsKernelPlugin(client);

var builder = Kernel.CreateBuilder();
builder.Plugins.AddFromObject(plugin, "ElevenLabs");
```

The adapter currently wraps high-value tools (`text_to_speech`, `search_voices`, `list_models`, `check_subscription`) and can be extended with additional SK-exposed methods.
