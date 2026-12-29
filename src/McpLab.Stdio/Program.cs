using McpLab.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(consoleLogOptions =>
{
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddSingleton<IncidentStore>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<IncidentTools>()
    .WithResources<IncidentResources>()
    .WithPrompts<IncidentPrompts>();

await builder.Build().RunAsync();
