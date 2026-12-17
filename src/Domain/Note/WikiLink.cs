namespace VaultMind.MCP.Domain.Note;

public sealed record WikiLink(string Target, string? Alias, string? Heading, bool IsEmbed);
