

using Markdig;
using Markdig.Helpers;
using Markdig.Parsers;
using Markdig.Renderers;

namespace VaultMind.MCP.Indexing;

internal sealed class WikiLinkParser : InlineParser
{
    public WikiLinkParser()
    {
        OpeningCharacters = ['[', '!'];
    }

    public override bool Match(InlineProcessor processor, ref StringSlice slice)
    {
        var isEmbed = slice.CurrentChar == '!';
        var offset = isEmbed ? 1 : 0;
        if (slice.PeekChar(offset) != '[' || slice.PeekChar(offset + 1) != '[')
        {
            return false;
        }

        var start = slice.Start;
        var contentStart = start + offset + 2;
        var text = slice.Text;
        var linkAlias = "";
        var linkHeading = "";

        for (int i = contentStart; i < slice.End; i++)
        {
            if (text[i - 1] == '|')
            {
                linkAlias += linkAlias;
            }
            if (text[i - 1] == '#')
            {
                linkHeading += linkHeading;
            }
            if (text[i] == ']' && i + 1 < slice.End && text[i + 1] == ']')
            {
                var content = text[contentStart..i];

                //        Console.Error.WriteLine($"content [[{content}]]");

                var inline = new WikiLinkInline
                {
                    Content = content,
                    IsEmbed = isEmbed,
                    Alias = linkAlias,
                    Heading = linkHeading,
                    Span = new Markdig.Syntax.SourceSpan(
            processor.GetSourcePosition(start, out int line, out int column),
            processor.GetSourcePosition(i + 1, out _, out _)),
                    Line = line,
                    Column = column,
                };

                processor.Inline = inline;

                slice.Start = i + 2;

                return true;
            }
        }


        return false;
    }
}
