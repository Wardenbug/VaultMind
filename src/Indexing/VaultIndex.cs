using VaultMind.MCP.Domain.Note;

namespace VaultMind.MCP.Indexing;

public sealed class VaultIndex
{
    public IReadOnlyList<Note> Notes { get; }
    public Dictionary<string, Note> ByPath { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<Note>> ByName { get; } = new(StringComparer.OrdinalIgnoreCase);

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

    public List<Note> FindAllByTerm(string term)
    {
        return [];
    }


    public IReadOnlyList<Note> GetNotes()
    {
        return [.. Notes];
    }
}
