using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VaultMind.MCP.Graph;
using VaultMind.MCP.Indexing;
using VaultMind.MCP.Notes;
using VaultMind.MCP.Search;

var builder = Host.CreateApplicationBuilder(args);

var vault = builder.Configuration["vault"]
            ?? throw new InvalidOperationException("Missing --vault");

var notes = NoteReader.ReadAll(vault);
var vaultIndex = new VaultIndex(notes);
var linkGraph = new LinkGraph(notes, vaultIndex);
var termIndex = new TermIndex(notes);

builder.Services.AddSingleton<VaultIndex>(vaultIndex);
builder.Services.AddSingleton<LinkGraph>(linkGraph);
builder.Services.AddSingleton<KeywordSearch>();

builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<NoteTools>()
    .WithTools<SearchTools>()
    .WithTools<GraphTools>();

await builder.Build().RunAsync();
