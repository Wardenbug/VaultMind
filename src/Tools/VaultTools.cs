using System.ComponentModel;
using ModelContextProtocol.Server;
using VaultMind.MCP.Domain.Note;
using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Tools;

internal sealed class VaultTools(VaultIndex vaultIndex)
{
    [McpServerTool]
    [Description("Get random note from obsidian vault")]
    public Note GetRandomNote()
    {
        var notes = vaultIndex.GetNotes();

        var random = new Random();
        var randomIndex = random.Next(notes.Count);
        return notes[randomIndex];
    }

    [McpServerTool]
    [Description("Search notes by name, tags and content. Returns short snippets; use GetNote to read a full note")]
    public Note GetNotes(string key)
    {
        var notes = vaultIndex.GetNotes();

        const StringComparison ci = StringComparison.OrdinalIgnoreCase;
        return notes.FirstOrDefault(n => n.Name.Equals(key, ci))
               ?? notes.FirstOrDefault(n => n.Path.Contains(key, ci))
               ?? notes.FirstOrDefault(n => n.Content.Contains(key, ci));
    }

    [McpServerTool]
    [Description("Get full note")]
    public object GetNote(string term)
    {
        return new { };
    }

}
