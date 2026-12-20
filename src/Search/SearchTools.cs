using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Search;


internal sealed class SearchTools(KeywordSearch keywordSearch)
{
    [McpServerTool]
    [Description("Search notes by keyword. Returns short snippets; use get_note_by_path to read a full note")]
    public SearchResponseDto FindNotesByKeyword(
            [Description("Word or phrase to search for, minimum length 2")] string keyword,
            [Description("Maximum number of results, default 10, maximum 100")] int limit = 10)
    {
        if(limit < 0)
        {
            throw new McpException($"Limit cannot be less than zero.");
        }

        if(keyword.Length < 2)
        {
            throw new McpException($"Keyword should have at least 2 symbols");
        }

        return new SearchResponseDto("keyword", keywordSearch.Search(keyword, limit > 100 ? 100 : limit));
    }
}
