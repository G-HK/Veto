# Veto auth.md

## Audience

AI agents acting for a person who wants information about Veto.

## Registration

None. Agents do not register and receive no credentials. Everything offered to
agents is public, read-only and anonymous:

- MCP server: https://veto.blackpanda.be/mcp (streamable HTTP, no authentication).
  Card: https://veto.blackpanda.be/.well-known/mcp/server-card.json
- Site search: https://veto.blackpanda.be/.well-known/search?q={query}
- Overview: https://veto.blackpanda.be/llms.txt
- Agent skills: https://veto.blackpanda.be/.well-known/agent-skills/index.json

## Supported methods

- Anonymous access only. There is no OAuth authorization server.

## Credential use

No credentials are issued or accepted. The site has no user accounts.
