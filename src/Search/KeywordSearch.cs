using VaultMind.MCP.Domain.Note;
using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Search;


internal sealed class KeywordSearch(VaultIndex vaultIndex)
{
    public List<SearchResultDto> Search(string keyword, int limit)
    {
        var notes = vaultIndex.GetNotes();

        List<SearchResultDto> result = [];

        foreach (var note in notes)
        {
            var keywordSpan = keyword.AsSpan();
            var nameSpan = note.Name.AsSpan();
            var contentSpan = note.Content.AsSpan();

            var nameStart = nameSpan.IndexOf(keywordSpan, StringComparison.OrdinalIgnoreCase);
            var contentStart = contentSpan.IndexOf(keywordSpan, StringComparison.OrdinalIgnoreCase);

            if (nameStart > -1)
            {
                int start = Math.Max(0, nameStart - 100);
                int end = Math.Min(nameSpan.Length, nameStart + 101);

                string snippet = nameSpan[start..end].ToString();


                result.Add(new SearchResultDto(
                      note.Path,
                      "name",
                      snippet
                      ));
            }
            else if (contentStart > -1)
            {
                int start = Math.Max(0, contentStart - 100);
                int end = Math.Min(contentSpan.Length, contentStart + 101);

                string snippet = contentSpan[start..end].ToString();

                result.Add(new SearchResultDto(
                      note.Path,
                      "content",
                      snippet
                      ));
            }

        }

        return result.Take(limit).ToList();
    }
}
