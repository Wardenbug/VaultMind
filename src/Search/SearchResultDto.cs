namespace VaultMind.MCP.Search;

internal sealed record SearchResultDto(string Path, MatchType MatchedIn, string Snippet, string? Heading = null);

