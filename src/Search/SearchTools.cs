using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace VaultMind.MCP.Search;


internal sealed class SearchTools(KeywordSearch keywordSearch)
{
    [McpServerTool]
    [Description("Search notes by keyword. Returns short snippets; use get_note_by_path to read a full note")]
    public SearchResponseDto FindNotesByKeyword(
            [Description("Word or phrase to search for, minimum length 2")] string keyword,
            [Description("Maximum number of results, default 10, maximum 100")] int limit = 10)
    {
        if (limit <= 0)
        {
            throw new McpException($"Limit must be between 1 and 100");
        }

        var term = keyword.Trim();

        if (term.Length < 2)
        {
            throw new McpException($"Keyword should have at least 2 symbols");
        }

        return new SearchResponseDto("keyword", keywordSearch.Search(term, Math.Min(limit, 100)));
    }
}
