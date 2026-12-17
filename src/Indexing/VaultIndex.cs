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

    private readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder()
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
            var document = Markdown.Parse(fileContent, pipeline);

            var plain = Markdown.Normalize(fileContent, pipeline: pipeline);

            var yamlBlock = document.Descendants<YamlFrontMatterBlock>()
                .FirstOrDefault();


            var wikiLinks = document.Descendants<WikiLinkInline>()
                .Select(wl => new WikiLink(wl.Content, wl.Alias, wl.Heading, wl.IsEmbed));

            var (frontMatter, tags) = ParseFrontMatter(yamlBlock);

            var note = new Note
            {
                Path = file,
                FrontMatter = frontMatter.ToDictionary(),
                Content = plain,
                Tags = tags,
                Name = Path.GetFileNameWithoutExtension(file),
                Links = wikiLinks.ToList() 
            };
            Console.Error.WriteLine($"FILE PATH: {file}");
            Console.Error.WriteLine($"Plain text withour FrontMatter: {plain} \n");
            Notes.Add(note);
        }


    }
    private static (Dictionary<string, string>, List<string>) ParseFrontMatter(YamlFrontMatterBlock? yamlFrontMatterBlock)
    {
        var frontMatter = new Dictionary<string, string>();
        var tags = new List<string>();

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
                else
                {
                    frontMatter[key] = value is List<object> items ? 
                        string.Join(", ", items) : 
                        value?.ToString() ?? "";


                    Console.Error.WriteLine($"key: {key}, value: {frontMatter[key]}");
                }

            }
        }

        return (frontMatter, tags);
    }

    public IReadOnlyList<Note> GetNotes()
    {
        return [.. Notes];
    }
}
