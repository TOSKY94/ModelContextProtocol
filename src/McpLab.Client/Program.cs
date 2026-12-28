using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Create the MCP client.
var transport = new StdioClientTransport(new()
    {
        Command = "dotnet run",
        Arguments = ["--project", "src/McpLab.Stdio", "--no-build"],
        Name = "Minimal MCP Server",
    });

await using McpClient client = await McpClient.CreateAsync(transport);

// Print the server name and negotiated protocol version
Console.WriteLine($"Connected to server: {client.ServerInfo?.Name}");
Console.WriteLine($"Negotiated protocol version: {client.NegotiatedProtocolVersion}");

// List available tools
Console.WriteLine("Available tools:");
var tools = await client.ListToolsAsync();
foreach (var tool in tools) 
    Console.WriteLine($"{tool.Name}: {tool.Description} (ReadOnly: {tool.ProtocolTool.Annotations?.ReadOnlyHint})");

// Calls list_incidents with a severity filter, then get_incident with a good id and a bad one.
await CallAsync("list_incidents", new() { ["severity"] = "high" });
await CallAsync("get_incident", new() { ["id"] = "INC-001" });
await CallAsync("get_incident", new() { ["id"] = "nope" });

// Helper method to call a tool and print its result.
async Task CallAsync(string name, Dictionary<string, object?> arguments)
{
    var result = await client.CallToolAsync(name, arguments);

    Console.WriteLine($"\n{name} (IsError: {result.IsError ?? false})");
    foreach (var block in result.Content.OfType<TextContentBlock>())
    {
        Console.WriteLine(block.Text);
    }
}