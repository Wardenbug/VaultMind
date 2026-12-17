using Markdig.Extensions.Tables;

namespace VaultMind.MCP.Domain.Note;

public sealed class Note
{
    public string Name { get; init; }
    public string Path { get; init; }
    public string Folder { get; init; }
    public string Content { get; init; }
    public string RawContent { get; init; }
    // public IReadOnlyList<string> Headings { get; init; }
    public IReadOnlyDictionary<string, string> FrontMatter { get; init; }
    public IReadOnlyList<string> Tags { get; init; }
    public IReadOnlyList<string> Aliases { get; init; }
    public IReadOnlyList<WikiLink> Links { get; init; }
    public DateTime ModifiedAtUtc { get; init; }
}
