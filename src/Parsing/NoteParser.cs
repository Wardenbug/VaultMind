using Markdig;
using Markdig.Extensions.Yaml;
using Markdig.Syntax;
using VaultMind.MCP.Domain.Note;
using YamlDotNet.Serialization;

namespace VaultMind.MCP.Parsing;

internal static class NoteParser
{
    private static readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
      .UseYamlFrontMatter()
      .Use<WikiLinkExtension>()
      .Build();

    public static Note Parse(string path, string text, DateTime modifiedAtUtc)
    {
        // TODO: Extract #tags from markdown, create TagInlineExtension
        var document = Markdown.Parse(text, pipeline);

        var folder = Path.GetDirectoryName(path)?.Replace('\\', '/') ?? "";

        var yamlBlock = document.Descendants<YamlFrontMatterBlock>()
            .FirstOrDefault();

        var body = yamlBlock is null ? text : text[(yamlBlock.Span.End + 1)..].TrimStart();

        var wikiLinks = document.Descendants<WikiLinkInline>()
            .Select(wl => new WikiLink(wl.Content ?? "", wl.Alias, wl.Heading, wl.IsEmbed));

        var (frontMatter, tags, aliases) = ParseFrontMatter(yamlBlock);

        var note = new Note
        {
            Path = path,
            Folder = folder,
            Aliases = aliases,
            FrontMatter = frontMatter.ToDictionary(),
            RawContent = text,
            Content = body,
            Tags = tags,
            Name = Path.GetFileNameWithoutExtension(path),
            Links = [.. wikiLinks],
            ModifiedAtUtc = modifiedAtUtc
        };

        return note;
    }

    private static (Dictionary<string, string>, List<string>, List<string>) ParseFrontMatter(YamlFrontMatterBlock? yamlFrontMatterBlock)
    {
        var frontMatter = new Dictionary<string, string>();
        var tags = new List<string>();
        var aliases = new List<string>();

        if (yamlFrontMatterBlock is not null)
        {
            var yaml = yamlFrontMatterBlock.Lines.ToString();
            var deserialized = new DeserializerBuilder().Build();
            var metadata = deserialized.Deserialize<Dictionary<string, object?>?>(yaml);

            foreach (var (key, value) in metadata ?? [])
            {
                if (key.Equals("tags", StringComparison.OrdinalIgnoreCase))
                {
                    tags = value switch
                    {
                        null => [],
                        List<object> list => [.. list.Select(x => (x?.ToString() ?? "").TrimStart('#'))],
                        _ => [value.ToString()!]
                    };
                }
                else if (key.Equals("aliases", StringComparison.OrdinalIgnoreCase))
                {
                    aliases = value switch
                    {
                        null => [],
                        List<object> list => [.. list.Select(x => x?.ToString() ?? "")],
                        _ => [value.ToString()!]
                    };

                }
                else
                {
                    frontMatter[key] = value is List<object> items ?
                        string.Join(", ", items) :
                        value?.ToString() ?? "";

                    Console.Error.WriteLine($"key: {key}, value: {frontMatter[key]}");
                }

            }
        }

        return (frontMatter, tags, aliases);
    }

}
