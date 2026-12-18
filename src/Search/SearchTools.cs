using System.ComponentModel;
using ModelContextProtocol.Server;
using VaultMind.MCP.Indexing;

namespace VaultMind.MCP.Search;


internal sealed class SearchTools(KeywordSearch keywordSearch)
{
    [McpServerTool]
    [Description("Search notes by keyword. Returns short snippets; use get_note_by_path to read a full note")]
    public SearchResponseDto FindNotesByKeyword(string keyword)
    {
        return new SearchResponseDto("keyword", keywordSearch.Search(keyword));
    }
}
