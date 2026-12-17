using VaultMind.MCP.Domain.Note;
using VaultMind.MCP.Parsing;

namespace VaultMind.MCP.Notes;


internal static class NoteReader
{
    public static IReadOnlyList<Note> ReadAll(string vaultPath)
    {
        var notes = new List<Note>();

        var files = Directory.EnumerateFiles(vaultPath, "*.md", SearchOption.AllDirectories);

        foreach (var file in files)
        {
            var fileContent = File.ReadAllText(file);

            var relPath = Path.GetRelativePath(vaultPath, file).Replace('\\', '/');
            var modifiedAtUtc = File.GetLastWriteTimeUtc(file);

            var note = NoteParser.Parse(relPath, fileContent, modifiedAtUtc);

            notes.Add(note);

        }

        return notes;
    }
}
