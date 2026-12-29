using McpLab.Tools;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IncidentStore>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport(o => o.Stateless = true)
    .WithTools<IncidentTools>()
    .WithResources<IncidentResources>()
    .WithPrompts<IncidentPrompts>();

var app = builder.Build();

app.MapMcp("/mcp");

app.Run("http://localhost:3001");