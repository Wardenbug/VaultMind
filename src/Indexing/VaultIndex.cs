using VaultMind.MCP.Domain.Note;

namespace VaultMind.MCP.Indexing;

public sealed class VaultIndex
{
    public IReadOnlyList<Note> Notes { get; }
    public Dictionary<string, Note> ByPath { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<Note>> ByName { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, HashSet<string>> Outgoing { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, HashSet<string>> Backlinks { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<(string From, string Target)> BrokenLinks { get; } = [];

    static readonly string[] NonNoteExt = [".png", ".jpg", ".jpeg", ".gif", ".svg", ".pdf", ".webp"];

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

        foreach (var nt in notes)
            foreach (var link in nt.Links)
            {
                if (string.IsNullOrEmpty(link.Target)) continue;

                if (NonNoteExt.Any(e => link.Target.EndsWith(e, StringComparison.OrdinalIgnoreCase))) continue;

                var target = Resolve(link.Target, nt);

                if (target is null)
                {
                    BrokenLinks.Add((nt.Path, link.Target));
                    continue;
                }

                Add(Outgoing, nt.Path, target.Path);
                Add(Backlinks, target.Path, nt.Path);
            }
    }

    public List<Note> FindAllByTerm(string term)
    {
        return [];
    }

    static void Add(Dictionary<string, HashSet<string>> d, string k, string v)
    {
        if (!d.TryGetValue(k, out var s)) d[k] = s = new(StringComparer.OrdinalIgnoreCase);
        s.Add(v);
    }

    private Note? Resolve(string target, Note from)
    {
        if (target.Contains('/'))
        {
            return ByPath.GetValueOrDefault(target.TrimEnd('/'));
        }

        if (!ByName.TryGetValue(target, out var candidates)) return null;

        if (candidates.Count == 1) return candidates[0];

        return candidates.FirstOrDefault(c => c.Folder == from.Folder) ?? candidates.MinBy(c => c.Path.Length);
    }

    public IReadOnlyList<Note> GetNotes()
    {
        return [.. Notes];
    }
}
