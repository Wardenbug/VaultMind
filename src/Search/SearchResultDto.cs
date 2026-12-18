namespace VaultMind.MCP.Search;

internal sealed record SearchResultDto(string Path, string MatchedIn, string Snippet, string? Heading = null);

