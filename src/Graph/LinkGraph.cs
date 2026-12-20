using VaultMind.MCP.Domain.Note;
using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Graph;

internal sealed class LinkGraph
{
    private readonly VaultIndex _index;
    public Dictionary<string, HashSet<string>> Outgoing { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, HashSet<string>> Backlinks { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<(string From, string Target)> BrokenLinks { get; } = [];

    private static readonly string[] NonNoteExt = [".png", ".jpg", ".jpeg", ".gif", ".svg", ".pdf", ".webp"];

    public LinkGraph(IReadOnlyList<Note> notes, VaultIndex vaultIndex)
    {
        _index = vaultIndex;

        foreach (var note in notes)
            foreach (var link in note.Links)
            {
                if (string.IsNullOrEmpty(link.Target)) continue;

                if (NonNoteExt.Any(e => link.Target.EndsWith(e, StringComparison.OrdinalIgnoreCase))) continue;

                var target = Resolve(link.Target, note);

                if (target is null)
                {
                    BrokenLinks.Add((note.Path, link.Target));
                    continue;
                }

                Add(Outgoing, note.Path, target.Path);
                Add(Backlinks, target.Path, note.Path);
            }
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
            return _index.FindNoteByPath(target.TrimEnd('/'));
        }

        var candidates = _index.FindNotesByName(target);

        if (candidates is null) return null;

        if (candidates.Count == 1) return candidates[0];

        return candidates.FirstOrDefault(c => c.Folder == from.Folder) ?? candidates.MinBy(c => c.Path.Length);
    }

}
