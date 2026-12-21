using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Search;


internal sealed class KeywordSearch(VaultIndex vaultIndex)
{
    public List<SearchResultDto> Search(string keyword, int limit)
    {
        var notes = vaultIndex.GetNotes();
        var keywordSpan = keyword.AsSpan();

        List<SearchResultDto> result = [];

        foreach (var note in notes)
        {
            var nameSpan = note.Name.AsSpan();
            var contentSpan = note.Content.AsSpan();

            var keywordWithoutHash = keyword.TrimStart('#');
            
            var tags = note.Tags.Where(tag => string
                    .Equals(tag, keywordWithoutHash, 
                        StringComparison.OrdinalIgnoreCase));

            var nameStart = nameSpan.IndexOf(keywordSpan, StringComparison.OrdinalIgnoreCase);
            var contentStart = contentSpan.IndexOf(keywordSpan, StringComparison.OrdinalIgnoreCase);

            if (nameStart > -1)
            {
                string snippet = contentSpan[0..Math.Min(contentSpan.Length, 200)].ToString();

                result.Add(new SearchResultDto(
                      note.Path,
                      MatchType.Name,
                      snippet
                      ));
            }
            else if (tags.Any())
            {
                string snippet = contentSpan[0..Math.Min(contentSpan.Length, 200)].ToString();

                result.Add(new SearchResultDto(
                            note.Path,
                            MatchType.Tag,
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
                      MatchType.Content,
                      snippet
                      ));
            }

        }

        return result
            .OrderBy((sr) => sr.MatchedIn)
            .Take(limit).ToList();
    }
}
