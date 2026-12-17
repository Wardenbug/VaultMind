using Markdig.Syntax.Inlines;

namespace VaultMind.MCP.Parsing;

internal sealed class WikiLinkInline : LeafInline
{
    public string? Content { get; set; }
    public string? Heading { get; set; }
    public string? Alias { get; set; }
    public bool IsEmbed { get; set; } = false;
}
