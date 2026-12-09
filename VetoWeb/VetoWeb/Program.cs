using Veto;
using VetoWeb;
using VetoWeb.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Also registered here so Veto components resolve their services while prerendering.
builder.Services.AddVeto();

// AI agent discovery: MCP server, Markdown for Agents, /.well-known/* (AgentReadiness.cs).
builder.Services.AddAgentReadiness();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseAgentReadiness();

// MapStaticAssets (not UseStaticFiles) is what serves the _framework/* payload the
// WebAssembly runtime boots from, and it must run before the WebAssembly render mode
// is mapped below.
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(VetoWeb.Client._Imports).Assembly);

app.Run();