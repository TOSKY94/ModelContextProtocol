using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

// Determine which transport to use based on command-line arguments.
IClientTransport transport = args.Contains("--stdio")
    ? new StdioClientTransport(new()
    {
        Name = "McpLab",
        Command = "dotnet",
        Arguments = ["run", "--project", "src/McpLab.Stdio", "--no-build"],
    })
    : new HttpClientTransport(new()
    {
        Endpoint = new Uri("http://localhost:3001/mcp"),
    });

// Create the MCP client using the selected transport.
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

// List available resource templates and read a specific resource.
foreach (var template in await client.ListResourceTemplatesAsync())
    Console.WriteLine($"\nTemplate: {template.UriTemplate}");

// Read a specific resource and display its contents.
var resource = await client.ReadResourceAsync("incident://INC-001");
foreach (var content in resource.Contents.OfType<TextResourceContents>())
    Console.WriteLine(content.Text);

// Get a prompt for triaging an incident and display the messages.
var prompt = await client.GetPromptAsync("triage_incident",
    new Dictionary<string, object?> { ["id"] = "INC-001" });

// Display the messages from the prompt.
foreach (var message in prompt.Messages)
    if (message.Content is TextContentBlock text)
        Console.WriteLine($"{message.Role}: {text.Text}");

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