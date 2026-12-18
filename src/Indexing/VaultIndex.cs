using VaultMind.MCP.Domain.Note;

namespace VaultMind.MCP.Indexing;

public sealed class VaultIndex
{
    public IReadOnlyList<Note> Notes { get; }
    private Dictionary<string, Note> ByPath { get; } = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, List<Note>> ByName { get; } = new(StringComparer.OrdinalIgnoreCase);

    public VaultIndex(IReadOnlyList<Note> notes)
    {
        Notes = notes;

        foreach (var note in notes)
        {
            ByPath[note.Path[..^3]] = note;


            if (ByName.TryGetValue(note.Name, out var names))
            {
                names.Add(note);
            }
            else
            {
                ByName[note.Name] = new([note]);
            }
        }

    }

    public Note? FindNoteByPath(string path)
    {
        var key = path.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ? path[..^3] : path;

        if (!ByPath.TryGetValue(key, out var note))
            return null;

        return note;
    }

    public List<Note>? FindNotesByName(string name)
    {
        if (!ByName.TryGetValue(name, out var notes))
        {
            return null;
        }

        return notes;
    }

    public List<Note> FindAllByTerm(string term)
    {
        return [];
    }


    public IReadOnlyList<Note> GetNotes()
    {
        return [.. Notes];
    }
}
