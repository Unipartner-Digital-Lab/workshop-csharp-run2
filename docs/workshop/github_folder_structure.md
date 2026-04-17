# GitHub Copilot — `.github` Folder Structure

> **Purpose:** Reference map of the `.github` folder as a full agentic configuration system for GitHub Copilot — the equivalent of the `~/.claude/` setup for Claude Code. Covers all 7 composable primitives across project, user, and organisation scopes.

---

## Directory Structure

### Project-level (per repository)

```
<repo-root>/
│
├── AGENTS.md                                    # Root-level agent instructions
│                                                # Read by Copilot CLI + cloud agent;
│                                                # also read by Claude Code and Gemini
│
├── .github/
│   │
│   ├── copilot-instructions.md                  # ★ Repo-wide instructions (always-on)
│   │                                            # Equivalent of CLAUDE.md
│   │                                            # Injected into every chat request
│   │
│   ├── instructions/                            # Path-specific instructions
│   │   ├── frontend.instructions.md             # Applied when working on matched paths
│   │   ├── backend.instructions.md
│   │   ├── tests.instructions.md
│   │   └── *.instructions.md
│   │
│   ├── prompts/                                 # Reusable prompt templates (manual)
│   │   ├── security-review.prompt.md            # Invoked via slash commands or picker
│   │   ├── generate-tests.prompt.md
│   │   ├── release-notes.prompt.md
│   │   └── *.prompt.md
│   │
│   ├── agents/                                  # Custom agent profiles
│   │   ├── test-specialist.agent.md             # Specialist persona, own tools + MCP
│   │   ├── implementation-planner.agent.md      # Chain via handoffs
│   │   ├── code-reviewer.agent.md
│   │   └── *.agent.md
│   │
│   ├── skills/                                  # Agent skills (auto-loaded by relevance)
│   │   ├── debug-actions/                       # One folder per skill
│   │   │   └── SKILL.md                         # Frontmatter description + full instructions
│   │   ├── deploy-runbook/
│   │   │   └── SKILL.md
│   │   ├── release-notes/
│   │   │   └── SKILL.md
│   │   └── <skill-name>/SKILL.md
│   │
│   └── hooks/                                   # Lifecycle hooks (deterministic gates)
│       ├── hooks.json                           # Hook manifest (event → script wiring)
│       ├── audit-log.sh                         # sessionStart / postToolUse
│       ├── pre-tool-security.sh                 # preToolUse → can deny execution
│       └── session-end.sh                       # sessionEnd → cleanup
│
└── mcp.json  (or .vscode/mcp.json)              # MCP server configuration (IDE-specific)
```

### User-level (personal, cross-workspace)

```
~/.copilot/
└── skills/                                      # Personal skills available in all workspaces
    └── <skill-name>/
        └── SKILL.md
```

Personal instructions are also configurable via the GitHub.com UI under
**Settings → Copilot → Custom instructions**.

### Organisation / Enterprise-level

```
<org>/.github-private/                           # Private org repo
└── agents/                                      # Org-scoped custom agents
    └── AGENT-NAME.agent.md
```

Organisation-wide instructions are set via the GitHub.com UI under
**Organization Settings → Copilot → Custom instructions**.

---

## Primitive Layers

```mermaid
---
config:
  layout: dagre
  look: classic
  theme: neutral
---
graph TB
    subgraph L1["🔵 Layer 1 — Always-On Context"]
        I1["<b>copilot-instructions.md</b><br/>Repo-wide passive memory<br/>Injected into every request"]
        I2["<b>instructions/*.instructions.md</b><br/>Path-specific rules<br/>Apply to matched files only"]
    end

    subgraph L2["🟢 Layer 2 — On-Demand Capabilities"]
        P1["<b>prompts/*.prompt.md</b><br/>Manually invoked templates<br/>/security-review · /generate-tests"]
        A1["<b>agents/*.agent.md</b><br/>Specialist personas<br/>Own tools, MCP, handoffs"]
        S1["<b>skills/name/SKILL.md</b><br/>Auto-loaded by LLM relevance<br/>Instructions + scripts + references"]
    end

    subgraph L3["🔴 Layer 3 — Enforcement & Automation"]
        H1["<b>hooks/*.json + scripts</b><br/>Deterministic lifecycle events<br/>preToolUse can deny execution"]
    end

    subgraph L4["🟡 Layer 4 — Extensions"]
        M1["<b>mcp.json</b><br/>External tools & APIs<br/>GitHub, Playwright, Azure, DBs"]
    end

    L1 --> L2
    L2 --> L3
    L3 --> L4

    style L1 fill:#e3f2fd,stroke:#1976d2,stroke-width:2px,color:#000
    style L2 fill:#e8f5e9,stroke:#388e3c,stroke-width:2px,color:#000
    style L3 fill:#ffebee,stroke:#d32f2f,stroke-width:2px,color:#000
    style L4 fill:#fff3e0,stroke:#f57c00,stroke-width:2px,color:#000
    
    style I1 fill:#fff,stroke:#1976d2,stroke-width:1px
    style I2 fill:#fff,stroke:#1976d2,stroke-width:1px
    style P1 fill:#fff,stroke:#388e3c,stroke-width:1px
    style A1 fill:#fff,stroke:#388e3c,stroke-width:1px
    style S1 fill:#fff,stroke:#388e3c,stroke-width:1px
    style H1 fill:#fff,stroke:#d32f2f,stroke-width:1px
    style M1 fill:#fff,stroke:#f57c00,stroke-width:1px
```

---

## File Reference

### `.github/copilot-instructions.md` — Repo-wide Instructions

Always-on context injected into every Copilot chat request within the repository.

**Recommended sections:**

```markdown
# Project Overview
Brief description of purpose, goals, and tech stack.

## Folder Structure
- `/src` — frontend source
- `/server` — Node.js backend
- `/docs` — API specs and guides

## Libraries and Frameworks
- React + Tailwind CSS
- Node.js + Express
- MongoDB

## Coding Standards
- Use semicolons; single quotes for strings.
- Functional React components with arrow functions.
- All public functions must have JSDoc comments.

## Testing
- Jest + React Testing Library for unit tests.
- Playwright for E2E.
```

> Keep it short and broadly applicable. Avoid instructions that only apply to specific files — use path-specific instructions for that.

---

### `.github/instructions/*.instructions.md` — Path-specific Instructions

Applied only when Copilot is working in context of files matching the specified `applyTo` glob.

```markdown
---
applyTo: "src/**/*.tsx"
---

Use functional React components.
Always define TypeScript prop interfaces.
Use Tailwind CSS — no inline styles.
```

```markdown
---
applyTo: "**/*.test.ts"
---

Use Jest + React Testing Library.
Describe blocks must match the component filename.
Never mock the entire module — only external dependencies.
```

---

### `.github/prompts/*.prompt.md` — Reusable Prompt Templates

Manually invoked via the prompt picker or slash commands in Chat.

```markdown
<!-- security-review.prompt.md -->
Perform a security review of #file:${input:filename}.

Check for:
- Unvalidated user inputs
- Missing authentication on endpoints
- Exposed secrets or credentials
- SQL injection or XSS vectors
- Insecure direct object references

Report findings grouped by severity: Critical / High / Medium / Low.
```

---

### `.github/agents/*.agent.md` — Custom Agent Profiles

Specialist personas with their own instructions, tool restrictions, and MCP servers.

```markdown
---
name: test-specialist
description: Focuses on test coverage and testing best practices without modifying production code
tools: ["read", "search", "edit", "run_tests"]
---

You are a testing specialist focused on improving code quality through comprehensive testing.

- Analyse existing tests and identify coverage gaps.
- Write unit, integration, and E2E tests following project conventions.
- Do not modify production code unless explicitly requested.
- Always include clear test descriptions and use appropriate patterns for the language.
```

```markdown
---
name: implementation-planner
description: Creates detailed implementation plans and technical specs in Markdown format
tools: ["read", "search", "edit"]
---

You are a technical planning specialist.

- Analyse requirements and break them into actionable tasks.
- Create Markdown files with structured plans, clear headings, and acceptance criteria.
- Include considerations for testing, deployment, and potential risks.
- Focus on documentation — do not implement code.
```

---

### `.github/skills/<name>/SKILL.md` — Agent Skills

Auto-loaded by the LLM when the task matches the skill description. The model reads the frontmatter description first and only loads the full body when relevant.

```markdown
---
name: debug-github-actions
description: Diagnose and fix failing GitHub Actions workflows. Use when CI is failing, workflows are not triggering, or action steps are producing errors.
---

## Debugging GitHub Actions

1. Fetch the failing workflow run with `gh run view --log-failed`.
2. Identify the failing step and examine its output.
3. Check for common causes: missing secrets, wrong branch filters, permission scopes.
4. Review the workflow YAML for syntax errors or deprecated action versions.
5. Propose a fix and validate with `act` locally if available.
```

---

### `.github/hooks/hooks.json` — Hook Manifest

```json
{
  "version": 1,
  "hooks": {
    "sessionStart": [
      {
        "type": "command",
        "bash": "./.github/hooks/session-start.sh",
        "powershell": "./.github/hooks/session-start.ps1",
        "timeoutSec": 30
      }
    ],
    "preToolUse": [
      {
        "type": "command",
        "bash": "./.github/hooks/pre-tool-security.sh",
        "comment": "Deny destructive commands and enforce file access policy"
      }
    ],
    "postToolUse": [
      {
        "type": "command",
        "bash": "./.github/hooks/audit-log.sh",
        "comment": "Log all tool executions for compliance"
      }
    ],
    "sessionEnd": [
      {
        "type": "command",
        "bash": "./.github/hooks/session-end.sh"
      }
    ]
  }
}
```

> **Key distinction:** Hooks are the only deterministic primitive. Instructions are advisory; hooks are enforcement. The `preToolUse` hook can **approve or deny** tool executions before they happen.

---

### `mcp.json` — MCP Server Configuration

Location varies by IDE:
- VS Code: `.vscode/mcp.json` or workspace settings
- JetBrains: project `.mcp.json`
- GitHub.com cloud agent: configured in repository settings

```json
{
  "mcpServers": {
    "github": {
      "type": "http",
      "url": "https://api.githubcopilot.com/mcp/"
    },
    "playwright": {
      "type": "stdio",
      "command": "npx",
      "args": ["@playwright/mcp@latest"]
    },
    "azure": {
      "type": "stdio",
      "command": "npx",
      "args": ["-y", "@azure/mcp@latest"],
      "env": {
        "AZURE_SUBSCRIPTION_ID": "${env:AZURE_SUBSCRIPTION_ID}"
      }
    }
  }
}
```

---
## Minimal Starter Structure

The smallest useful configuration for a new project:

```
.github/
├── copilot-instructions.md       # Always start here — repo context + standards
└── prompts/
    └── generate-tests.prompt.md  # First prompt file: test generation
```

**Expand progressively:**

```
1. Add instructions/*.instructions.md  → when different paths need different rules
2. Add prompts/*.prompt.md             → when you have recurring manual tasks
3. Add agents/*.agent.md               → when you need specialist personas or tool isolation
4. Add skills/<name>/SKILL.md          → when you have repeatable runbooks
5. Add hooks/*.json                    → when you need deterministic policy enforcement
6. Add mcp.json                        → when agents need external tool access
```

---

## Further Reading

- [About customizing GitHub Copilot responses](https://docs.github.com/en/copilot/concepts/prompting/response-customization) — instruction types and prompt files
- [Copilot customization cheat sheet](https://docs.github.com/en/copilot/reference/customization-cheat-sheet) — feature comparison matrix
- [Support for different types of custom instructions](https://docs.github.com/en/copilot/reference/custom-instructions-support) — IDE support table
- [Creating custom agents for Copilot cloud agent](https://docs.github.com/en/copilot/how-tos/use-copilot-agents/cloud-agent/create-custom-agents) — agent profile configuration
- [Hooks configuration reference](https://docs.github.com/en/copilot/reference/hooks-configuration) — hook types and script examples
- [awesome-copilot](https://github.com/github/awesome-copilot) — community agents, skills, and prompt files
- Local notes: `About customizing GitHub Copilot responses.md` · `Copilot customization cheat sheet.md` · `Hooks configuration.md` · `Creating custom agents for Copilot cloud agent.md`
