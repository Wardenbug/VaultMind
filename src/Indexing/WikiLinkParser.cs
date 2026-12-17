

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

        for (int i = contentStart; i < slice.End; i++)
        {
            if (text[i] != ']' || text[i + 1] != ']') continue;

            var target = text[contentStart..i];
            string? alias = null;
            string? heading = null;

            var pipe = target.IndexOf('|');
            if (pipe >= 0)
            {
                alias = target[(pipe + 1)..].Trim();
                target = target[..pipe].TrimEnd('\\');
            }

            var hash = target.IndexOf('#');
            if (hash >= 0)
            {
                heading = target[(hash + 1)..].Trim();
                target = target[..hash];
            }

            processor.Inline = new WikiLinkInline
            {
                Content = target.Trim(),
                IsEmbed = isEmbed,
                Alias = alias,
                Heading = heading,
                Span = new Markdig.Syntax.SourceSpan(
                    processor.GetSourcePosition(start, out int line, out int column),
                    processor.GetSourcePosition(i + 1, out _, out _)),
                Line = line,
                Column = column,
            };

            slice.Start = i + 2;
            return true;
        }


        return false;
    }
}
