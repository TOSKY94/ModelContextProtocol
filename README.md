# ModelContextProtocol

A hands-on MCP lab using the official C# SDK: a small incident desk server, exposed over stdio and HTTP, with a test client.

## Projects

| Project | Purpose |
| --- | --- |
| `src/McpLab.Tools` | Shared incident store, tools, resources and prompts |
| `src/McpLab.Stdio` | MCP server over stdio (tools) |
| `src/McpLab.Http` | MCP server over HTTP (tools, resources, prompts) |
| `src/McpLab.Client` | Console client for both transports |

## Prerequisites

- .NET 10 SDK
- Node.js (for the MCP Inspector)

## Build

Run all commands from the repo root.

```powershell
dotnet build
```

## Test

### Stdio server with the MCP Inspector

```powershell
npx @modelcontextprotocol/inspector dotnet run --project src/McpLab.Stdio --no-build
```

### Client over stdio

The client starts the server itself.

```powershell
dotnet run --project src/McpLab.Client --no-build -- --stdio
```

### Client over HTTP

Start the server in one terminal and leave it running:

```powershell
dotnet run --project src/McpLab.Http --no-build
```

Then run the client in a second terminal:

```powershell
dotnet run --project src/McpLab.Client --no-build
```

The server listens on `http://localhost:3001/mcp`. It has no authentication, so keep it on localhost.

> Stop running servers before rebuilding, or the build may fail on locked files.