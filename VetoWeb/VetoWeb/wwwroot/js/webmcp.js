// WebMCP (https://webmachinelearning.github.io/webmcp/): read-only tools that
// let a browser AI agent look up this site without scraping the page.
// Older Chrome builds expose the API on navigator instead of document.
(() => {
    const mc = document.modelContext || navigator.modelContext;
    if (!mc?.registerTool) return;

    const text = async (url) => {
        const res = await fetch(url);
        return { content: [{ type: "text", text: await res.text() }] };
    };

    mc.registerTool({
        name: "get_overview",
        description: "Get the Veto overview: what the library is, how to install and set it up, and every package with a one-line summary.",
        inputSchema: { type: "object", properties: {} },
        execute: () => text("/llms.txt"),
    });

    mc.registerTool({
        name: "search_site",
        description: "Search the Veto packages by keywords. Returns matching packages as Markdown.",
        inputSchema: {
            type: "object",
            properties: { query: { type: "string", description: "Keywords." } },
            required: ["query"],
        },
        execute: ({ query }) => text("/.well-known/search?q=" + encodeURIComponent(query)),
    });
})();
