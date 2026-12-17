using Markdig.Extensions.Tables;

namespace VaultMind.MCP.Domain.Note;

public sealed class Note
{
    public string Name { get; set; }
    public string Path { get; set; }
    public string Content { get; set; }
    public IReadOnlyDictionary<string, string> FrontMatter { get; set; }
    public IReadOnlyList<string> Tags { get; set; }
    public IReadOnlyList<WikiLink> Links { get; set; }
}
