# VaultMind

MCP server (stdio, C#) over my Obsidian vault.

## Links

- [MCP specification](https://modelcontextprotocol.io/specification/latest)
- [Microsoft: build an MCP server in .NET](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/build-mcp-server)
- [MCP C# SDK](https://csharp.sdk.modelcontextprotocol.io/)
- [MCP Inspector](https://github.com/modelcontextprotocol/inspector)

## Test with Inspector

```sh
dotnet build src
npx @modelcontextprotocol/inspector dotnet run --no-build --project src -- --vault /path/to/vault
```

## Add to Claude Code

```sh
claude mcp add vaultmind -- dotnet run --project /path/to/VaultMind/src -- --vault /path/to/vault
```

Check it with `claude mcp list`, or `/mcp` inside Claude.
