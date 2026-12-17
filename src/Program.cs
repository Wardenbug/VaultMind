using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VaultMind.MCP.Graph;
using VaultMind.MCP.Indexing;
using VaultMind.MCP.Notes;
using VaultMind.MCP.Tools;

var builder = Host.CreateApplicationBuilder(args);

var vault = builder.Configuration["vault"]
            ?? throw new InvalidOperationException("Missing --vault");

var notes = NoteReader.ReadAll(vault);
var vaultIndex = new VaultIndex(notes);
var linkGraph = new LinkGraph(notes, vaultIndex);

builder.Services.AddSingleton<VaultIndex>(vaultIndex);
builder.Services.AddSingleton<LinkGraph>(linkGraph);

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Add the MCP services: the transport to use (stdio) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<VaultTools>()
    .WithTools<NoteTools>()
    .WithTools<GraphTools>();

await builder.Build().RunAsync();
