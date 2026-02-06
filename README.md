# MCP Server

This README was created using the C# MCP server project template.

See [aka.ms/nuget/mcp/guide](https://aka.ms/nuget/mcp/guide) for the full guide.

## Running

This project can be used by friend MCP client project *MCPSamplew" 
``` C#
// Create the MCP client
// Configure it to start and connect to your MCP server.
McpClient mcpClient = await McpClient.CreateAsync(
    new StdioClientTransport(new()
    {
        Command = "dotnet",
        Arguments = ["../MCPServer/bin/Debug/net8.0/linux-x64/MCPServer.dll"],
        Name = "Minimal MCP Server",
    }));
```

## More information

.NET MCP servers use the [ModelContextProtocol](https://www.nuget.org/packages/ModelContextProtocol) C# SDK. For more information about MCP:

- [Official Documentation](https://modelcontextprotocol.io/)
- [Protocol Specification](https://spec.modelcontextprotocol.io/)
- [GitHub Organization](https://github.com/modelcontextprotocol)
- [MCP C# SDK](https://modelcontextprotocol.github.io/csharp-sdk)
