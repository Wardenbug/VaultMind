using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VaultMind.MCP.Domain.Note;
using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Notes;

internal sealed class NoteTools(VaultIndex vaultIndex)
{
    [McpServerTool]
    [Description("Get random note from obsidian vault")]
    public NoteResponseDto GetRandomNote()
    {
        var notes = vaultIndex.GetNotes();

        var random = new Random();
        var randomIndex = random.Next(notes.Count);

        return NoteResponseDto.From(notes[randomIndex]);
    }

    [McpServerTool]
    [Description("Get full note by path e.g. \"DevOps/Docker.md\"")]
    public NoteResponseDto GetNoteByPath(string path)
    {
        var note = vaultIndex.FindNoteByPath(path) ??
                throw new McpException($"Note {path} was not found. Try another path e.g. \"DevOps/Docker.md\"");

        return NoteResponseDto.From(note);
    }

    [McpServerTool]
    [Description("Get notes by name without extension e.g. Docker insted of Docker.md")]
    public List<NoteResponseDto> GetNoteByName(string name)
    {
        var key = name.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ? name[..^3] : name;

        var notes = vaultIndex.FindNotesByName(key) ??
          throw new McpException($"Note {name} was not found. Try another name e.g. \"Docker\"");

        return notes.Select(NoteResponseDto.From)
          .ToList();
    }
}
