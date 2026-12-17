
using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Graph;

internal sealed class GraphTools(LinkGraph linkGraph,
        VaultIndex vaultIndex)
{
    [McpServerTool]
    [Description("List all links pointing to notes that don't exist")]
    public object FindBrokenLinks()
    {
        return linkGraph.BrokenLinks.Select(b => new { b.From, b.Target });
    }

    [McpServerTool]
    [Description("Get all outgoing links and backlinks by path of the note, e.g. \"DevOps/Docker.md\"")]
    public object GetLinks(string path)
    {
        var note = vaultIndex.FindNoteByPath(path) ?? 
            throw new McpException($"Note {path} was not found. Try another path e.g. \"DevOps/Docker.md\"");

        return new
        {
            outgoing = linkGraph.Outgoing.GetValueOrDefault(note.Path) ?? [],
            backlinks = linkGraph.Backlinks.GetValueOrDefault(note.Path) ?? []
        };
    }

}
