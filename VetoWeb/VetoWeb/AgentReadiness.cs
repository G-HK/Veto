using System.ComponentModel;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.FileProviders;
using ModelContextProtocol.AspNetCore;
using ModelContextProtocol.Server;

namespace VetoWeb;

// Agent readiness (https://isitagentready.com): everything that lets AI agents
// find, read and use this site. Discovery files live in WellKnown/ and are served
// at /.well-known/; robots.txt, llms.txt and auth.md are in wwwroot/.
public static class AgentReadiness
{
    public const string BaseUrl = "https://veto.blackpanda.be";

    public static IServiceCollection AddAgentReadiness(this IServiceCollection services)
    {
        services.AddSingleton<AgentTools>();
        // Public, read-only MCP server at /mcp. Stateless: no sessions, nothing to sign in to.
        services.AddMcpServer()
            .WithHttpTransport(o => o.SessionMode = HttpServerSessionMode.Stateless)
            .WithTools<AgentTools>();
        return services;
    }

    public static WebApplication UseAgentReadiness(this WebApplication app)
    {
        // RFC 8288 Link headers on pages point agents at the machine-readable resources.
        app.Use((ctx, next) =>
        {
            if (!Path.HasExtension(ctx.Request.Path.Value))
                ctx.Response.Headers.Link =
                    "</llms.txt>; rel=\"describedby\"; type=\"text/plain\", " +
                    "</.well-known/agent-skills/index.json>; rel=\"describedby\"; type=\"application/json\", " +
                    "</.well-known/api-catalog>; rel=\"api-catalog\"";
            return next();
        });

        UseMarkdownForAgents(app);

        // /.well-known/* is served from WellKnown/, because the static-assets
        // pipeline skips dot-folders under wwwroot. All public discovery metadata,
        // so any origin may read it (ARD requires Access-Control-Allow-Origin: *).
        var wellKnown = Path.Combine(app.Environment.ContentRootPath, "WellKnown");
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(wellKnown),
            RequestPath = "/.well-known",
            OnPrepareResponse = ctx => ctx.Context.Response.Headers.AccessControlAllowOrigin = "*",
        });

        // RFC 9727 API catalog. Has no file extension, so static files can't type it.
        var apiCatalog = File.ReadAllText(Path.Combine(wellKnown, "api-catalog.json"));
        app.MapGet("/.well-known/api-catalog", () => Results.Text(apiCatalog, "application/linkset+json"));

        // Search for Agents: keyword search over llms.txt.
        app.MapGet("/.well-known/search", (string? q, AgentTools tools) =>
            string.IsNullOrWhiteSpace(q) || q.Length > 200
                ? Results.BadRequest("Pass a query as ?q=<keywords> (at most 200 characters).")
                : Results.Text(tools.SearchSite(q), "text/markdown; charset=utf-8"));

        // Agent Skills discovery index (v0.2.0), built from the SKILL.md files on
        // disk so the sha256 digests can never drift from the served content.
        var skillsJson = JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["$schema"] = "https://schemas.agentskills.io/discovery/0.2.0/schema.json",
            ["skills"] = Directory.GetFiles(Path.Combine(wellKnown, "agent-skills"), "SKILL.md", SearchOption.AllDirectories)
                .Select(file =>
                {
                    var name = Path.GetFileName(Path.GetDirectoryName(file))!;
                    return new
                    {
                        name,
                        type = "skill-md",
                        description = File.ReadLines(file).First(l => l.StartsWith("description:"))["description:".Length..].Trim(),
                        url = $"/.well-known/agent-skills/{name}/SKILL.md",
                        digest = "sha256:" + Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(file))),
                    };
                }).ToArray(),
        });
        app.MapGet("/.well-known/agent-skills/index.json", () => Results.Text(skillsJson, "application/json"));

        // Sitemap from the Razor @page routes, so new docs pages are listed automatically.
        var routes = new[] { typeof(Components.App).Assembly, typeof(VetoWeb.Client._Imports).Assembly }
            .SelectMany(a => a.GetTypes())
            .SelectMany(t => t.GetCustomAttributes<RouteAttribute>())
            .Select(r => r.Template)
            .Where(t => !t.Contains('{') && !t.Equals("/Error", StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order();
        var sitemap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">\n" +
            string.Concat(routes.Select(r => $"  <url><loc>{BaseUrl}{(r == "/" ? "/" : r)}</loc></url>\n")) + "</urlset>\n";
        app.MapGet("/sitemap.xml", () => Results.Text(sitemap, "application/xml; charset=utf-8"));

        app.MapMcp("/mcp");
        return app;
    }

    // Markdown for Agents: a page requested with "Accept: text/markdown" gets the
    // prerendered HTML converted to Markdown; browsers keep getting HTML.
    private static void UseMarkdownForAgents(WebApplication app)
    {
        var config = new ReverseMarkdown.Config();
        config.Tags.Unknown = ReverseMarkdown.Config.UnknownTagsOption.Bypass;
        config.Formatting.RemoveComments = true;
        config.Links.SmartHref = true;
        var converter = new ReverseMarkdown.Converter(config);

        app.Use(async (ctx, next) =>
        {
            if (!HttpMethods.IsGet(ctx.Request.Method) || Path.HasExtension(ctx.Request.Path.Value) ||
                !ctx.Request.Headers.Accept.ToString().Contains("text/markdown", StringComparison.OrdinalIgnoreCase))
            {
                await next();
                return;
            }

            ctx.Response.Headers.Vary = "Accept";
            var original = ctx.Response.Body;
            using var buffer = new MemoryStream();
            ctx.Response.Body = buffer;
            try { await next(); }
            finally { ctx.Response.Body = original; }

            buffer.Position = 0;
            if (ctx.Response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) != true)
            {
                await buffer.CopyToAsync(original);
                return;
            }

            var html = Encoding.UTF8.GetString(buffer.ToArray());
            var bodyStart = html.IndexOf("<body", StringComparison.OrdinalIgnoreCase);
            if (bodyStart >= 0) html = html[bodyStart..];
            html = Regex.Replace(html, @"<(script|style|svg|noscript|template)\b.*?</\1>", "",
                RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Front matter advertises the search endpoint, per Search for Agents.
            var md = $"""
                ---
                agent:
                  instructions: "Use this search API to find relevant content across this site with keywords or natural-language queries, instead of crawling individual pages. Results are returned in Markdown."
                  endpoint: "{BaseUrl}/.well-known/search?q={"{query}"}"
                  method: "GET"
                  documentation: "https://developers.cloudflare.com/ai-search/how-to/search-for-agents/"
                ---

                """ + converter.Convert(html).Trim() + "\n";

            ctx.Response.ContentType = "text/markdown; charset=utf-8";
            ctx.Response.ContentLength = null;
            ctx.Response.Headers["x-markdown-tokens"] = (md.Length / 4).ToString(); // ponytail: ~4 chars/token estimate
            await ctx.Response.WriteAsync(md);
        });
    }
}

// Read-only tools for AI agents: the MCP server (/mcp), Search for Agents and,
// in the browser, js/webmcp.js all use them. Everything comes from llms.txt and
// the per-package docs in wwwroot/llms/, so agents only see what the site publishes.
[McpServerToolType]
public sealed class AgentTools(IWebHostEnvironment env)
{
    [McpServerTool(Name = "get_overview", ReadOnly = true), Description(
        "Get the Veto overview: what the library is, how to install and set it up, and every package with a one-line summary.")]
    public string GetOverview() => Read("llms.txt") ?? "";

    [McpServerTool(Name = "get_package_docs", ReadOnly = true), Description(
        "Get the full usage docs for one Veto package: setup, namespaces, parameters and examples.")]
    public string GetPackageDocs([Description("The package id, e.g. 'Veto.Buttons' or 'Veto.Layout.Grid'.")] string package) =>
        // Only names that exist in wwwroot/llms/ are served, so the id can't be used to read other files.
        env.WebRootFileProvider.GetDirectoryContents("llms")
            .FirstOrDefault(f => f.Name.Equals(package.Trim() + ".md", StringComparison.OrdinalIgnoreCase)) is { } file
            ? Read("llms/" + file.Name)!
            : $"No package named '{package}'. Call get_overview for the list of packages.";

    [McpServerTool(Name = "search_site", ReadOnly = true), Description(
        "Search the Veto packages by keywords. Returns matching packages as Markdown.")]
    public string SearchSite([Description("Keywords, e.g. 'date picker' or 'grid'.")] string query)
    {
        var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(t => t.Length > 1).ToArray();
        var hits = (Read("llms.txt") ?? "").Split('\n')
            .Where(l => l.TrimStart().StartsWith("- "))
            .Select(l => (line: l.Trim(), score: terms.Count(t => l.Contains(t, StringComparison.OrdinalIgnoreCase))))
            .Where(h => h.score > 0)
            .OrderByDescending(h => h.score)
            .Take(8)
            .Select(h => h.line);

        return $"# Search results for: \"{query}\"\n\n" + string.Join("\n", hits) +
            $"\n\nFull overview: {AgentReadiness.BaseUrl}/llms.txt\n";
    }

    private string? Read(string path)
    {
        var file = env.WebRootFileProvider.GetFileInfo(path);
        if (!file.Exists) return null;
        using var reader = new StreamReader(file.CreateReadStream());
        return reader.ReadToEnd();
    }
}
