using VaultMind.MCP.Domain.Note;

namespace VaultMind.MCP.Notes;

internal sealed record NoteResponseDto(string Path, string Content, DateTime ModifiedAtUtc)
{
    public static NoteResponseDto From(Note note) => new(note.Path, note.RawContent, note.ModifiedAtUtc);
};
