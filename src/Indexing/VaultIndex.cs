using Markdig;
using Markdig.Extensions.Yaml;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using YamlDotNet.Serialization;
using VaultMind.MCP.Domain.Note;

namespace VaultMind.MCP.Indexing;

public sealed class VaultIndex
{
    public IList<Note> Notes { get; set; }
    public Dictionary<string, Note> ByPath { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, List<Note>> ByName { get; } = new(StringComparer.OrdinalIgnoreCase);

    private static readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
        .UseYamlFrontMatter()
        .Use<WikiLinkExtension>()
        .Build();

    public VaultIndex(string vaultPath)
    {
        Notes = [];

        var files = Directory.EnumerateFiles(vaultPath, "*.md", SearchOption.AllDirectories);
        foreach (var file in files)
        {
            var fileContent = File.ReadAllText(file);

            // TODO: Extract #tags from markdown, create TagInlineExtension

            var document = Markdown.Parse(fileContent, pipeline);

            var relPath = Path.GetRelativePath(vaultPath, file).Replace('\\', '/');
            var folder = Path.GetDirectoryName(relPath)?.Replace('\\', '/') ?? "";

            var yamlBlock = document.Descendants<YamlFrontMatterBlock>()
                .FirstOrDefault();

            var body = yamlBlock is null ? fileContent : fileContent[(yamlBlock.Span.End + 1)..].TrimStart();

            var wikiLinks = document.Descendants<WikiLinkInline>()
                .Select(wl => new WikiLink(wl.Content ?? "", wl.Alias, wl.Heading, wl.IsEmbed));

            var (frontMatter, tags, aliases) = ParseFrontMatter(yamlBlock);
            var modifiedAtUtc = File.GetLastWriteTimeUtc(file);

            var note = new Note
            {
                Path = relPath,
                Folder = folder,
                Aliases = aliases,
                FrontMatter = frontMatter.ToDictionary(),
                RawContent = fileContent,
                Content = body,
                Tags = tags,
                Name = Path.GetFileNameWithoutExtension(file),
                Links = [.. wikiLinks],
                ModifiedAtUtc = modifiedAtUtc
            };
            Console.Error.WriteLine($"FILE PATH: {file}");
            Console.Error.WriteLine($"Plain text withour FrontMatter: {body} \n");
            Notes.Add(note);


            foreach (var n in Notes)
            {
                ByPath[n.Path[..^3]] = n;


                if (ByName.TryGetValue(n.Name, out var names))
                {
                    names.Add(n);
                }
                else
                {
                    ByName[n.Name] = new([n]);
                }
            }
        }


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
                        List<object> list => [.. list.Select(x => x?.ToString() ?? "")],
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

    public IReadOnlyList<Note> GetNotes()
    {
        return [.. Notes];
    }
}
