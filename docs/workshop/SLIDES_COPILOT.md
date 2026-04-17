# GitHub Copilot Training Deck

## 1. Introduction to GitHub Copilot
**Overview:**
GitHub Copilot is an AI pair programmer that helps you write code faster and with less work. It draws context from comments and code to suggest individual lines and whole functions instantly.

- **AI-Powered Coding**: Powered by large language models (LLMs) like GPT-4o and Claude 3.5 Sonnet.
- **Productivity Boost**: Helps developers focus on solving bigger problems by handling repetitive coding tasks.
- **Availability**: Available as an extension for Visual Studio Code, Visual Studio, Vim/Neovim, and JetBrains IDEs.

## 2. Copilot Contexts & Interfaces
**Overview:**
Copilot isn't just one tool; it lives in multiple places within your workflow.

- **Code Completion (Ghost Text)**: As-you-type suggestions directly in the editor.
- **Copilot Chat**: A conversational interface in the sidebar or inline for Q&A and code generation.
- **Copilot for Pull Requests**: Generates summaries of changes for PR descriptions (Enterprise/Pro features).
- **Copilot in the CLI**: A chat-like interface in the terminal to assist with shell commands and scripting.
- **Copilot Edits**: A multi-file editing interface that lets you make complex changes across your workspace.

## 3. Licenses & Plans
**Overview:**
Understanding the different tiers available for individuals and organizations.

- **GitHub Copilot Free**: For individuals. Includes limited monthly completions (2000) and chat interactions (50). Access to standard models.
- **GitHub Copilot Pro**: For individuals. Unlimited completions and chat. Priority access to latest models (e.g., GPT-4o, Claude 3.5 Sonnet).
- **GitHub Copilot Pro+**: For power users. Includes higher limits for premium requests and full access to all available models.
- **GitHub Copilot Business**: For organizations. Adds policy management, IP indemnity, and excluded files.
- **GitHub Copilot Enterprise**: For large enterprises. Adds custom knowledge bases, PR summaries, and fine-tuning capabilities.

## 4. Main Features
**Overview:**
The core capabilities you will use daily.

- **Inline Suggestions**: Gray "ghost text" that predicts your next lines of code. Accept with `Tab`, cycle alternatives with `Alt+]`.
- **Copilot Chat (Sidebar)**: A persistent chat window for asking questions without leaving the IDE.
- **Inline Chat (`Ctrl+I`)**: A floating chat window directly in the editor to modify specific blocks of code close to your cursor.
- **Explanations**: "Explain this code" features to help understand complex or legacy codebases.
- **Automated Test Generation**: Quickly scaffold unit tests for selected functions or classes.
- **Next Edit Suggestions**: Predicts the location of your next edit and suggests the change (Copilot Edits).

## 5. Main Settings & Configuration
**Overview:**
How to tailor Copilot to your needs. Access settings through the gear icon (⚙️) in the bottom-left corner → **Settings**, or use `Ctrl+,` (Windows/Linux) / `Cmd+,` (Mac).

- **Location**: `File > Preferences > Settings > Extensions > GitHub Copilot` (or search "Copilot" in Settings)
- **Enable/Disable per Language**: In Settings, search for `github.copilot.enable` to configure which languages trigger suggestions. Use the status bar icon to quickly disable for current file type.
- **Status Bar Control**: Click the Copilot icon in the status bar (bottom-right) to enable/disable globally or per language.
- **Inline Suggestions**: `Settings > Editor: Enable Auto Completions` controls ghost text behavior.
- **AI Model Selection**: Available in Pro+. Go to `Settings > GitHub Copilot > Advanced` to choose between GPT-4o, Claude 3.5 Sonnet, or Gemini.
- **Public Code Filter**: `Settings > GitHub Copilot > Advanced > Duplication Protection` - blocks suggestions matching public code (important for IP protection).
- **Privacy/Telemetry**: `Settings > GitHub Copilot > Allow Suggestions Matching Public Code` and telemetry options. Also configurable at github.com/settings/copilot.

## 6. Troubleshooting
**Overview:**
What to do when Copilot isn't working as expected.

**Step 1: Check Status Bar Icon**
- Look at the Copilot icon (bottom-right). If it has a warning or error indicator, click it for details.
- Ensure it's not disabled for your current file type.

**Step 2: Review Output Logs** (`Ctrl+Shift+U` or `View > Output`)
- Select **"GitHub Copilot"** from the dropdown to see completion logs.
- Select **"GitHub Copilot Chat"** to see chat-related errors.
- Logs location: Use Command Palette → `Developer: Open Extensions Logs Folder` to access raw log files.

**Step 4: Advanced Debugging**
- Electron logs: `Help > Toggle Developer Tools` opens DevTools console for deeper inspection.
- Network issues: Ensure firewall/proxy allows access to GitHub Copilot services.
- Re-authenticate: Command Palette → `GitHub Copilot: Sign Out`, then sign in again.

---
# Deep Dive: Commands & Modes

## 7. Chat View Modes
**Overview:**
The Chat view operates in distinct modes depending on your intent.

- **Ask Mode**: Optimized for Q&A. Use this to explain code, brainstorm ideas, or ask about technology concepts. It provides answers but doesn't modify code directly without your action.
- **Edit Mode**: Optimized for coding. Use this to refactor, fix bugs, or add features. It applies changes directly to your files (single or multi-file) which you can review and accept.
- **Agent Mode**: A more autonomous mode. You provide a high-level task, and the Agent iteratively runs commands, analyzes errors, and applies fixes until the task is complete (e.g., "Refactor this entire module to use async/await").

## 8. Slash Commands (/)
**Overview:**
Slash commands are shortcuts to common intents, signaling Copilot exactly what kind of output you want.

- **/help**: Shows help text and available commands.
- **/clear**: Clears the current chat session context.
- **/explain**: Explains the selected code or the code in the active editor.
- **/fix**: Proposes a fix for the problems (errors/warnings) in the selected code.
- **/tests**: Generates unit tests for the selected code.
- **/doc**: Generates documentation comments for the selected symbol.
- **/simplify**: Suggests a cleaner, simpler version of the selected code.

## 9. Chat Participants (@)
**Overview:**
Participants are specialized domain experts you can invoke in chat to focus the AI's context.

- **@workspace**: Has context of your entire open folder. Use for questions like "How is authentication handled in this project?" or "Where is the `User` class defined?".
- **@vscode**: Knows about VS Code commands and settings. Use for "How do I change the color theme?" or "Run the build task".
- **@terminal**: Has context of the integrated terminal. Use to explain the last failed command or suggest a new CLI command.

---
# Deep Dive: Context Engineering

## 10. Understanding Context
**Overview:**
Copilot's answer quality depends entirely on the "Context" it sees. It cannot read your mind, only what you feed it.

- **What is Context?**: It includes your open files, the text surrounding your cursor, your recent edit history, and specific files you reference.
- **Implicit vs. Explicit**:
    - *Implicit*: Files currently open in tabs (Copilot peeks at these automatically).
    - *Explicit*: Files you manually add or reference. Explicit context is always stronger.
- **Best Practice**: Keep relevant files open. Close irrelevant files to reduce "noise" in the model's context window.

## 11. Chat Variables (#)
**Overview:**
Precise tools to insert specific context into your prompt without copy-pasting code.

- **#file**: Opens a picker to select a specific file to add to context.
- **#selection**: Adds the currently highlighted code to the prompt.
- **#editor**: Adds the visible contents of the active editor.
- **#problems**: Adds compiler errors or warnings from the 'Problems' panel.
- **#codebase** (or using `@workspace`): Indexes the repository to answer high-level questions.
- **#terminalLastCommand**: Context of the last run command output.
- **#git_changes**: References your current uncommitted changes (useful for generating tests for new code).

## 12. The `.github` Folder Structure
**Overview:**
Copilot looks for configuration files in a `.github` folder at the root of your workspace.

```
your-project/
├── .github/
│   ├── copilot-instructions.md      # Global instructions for ALL requests
│   ├── instructions/                 # Targeted instruction files
│   │   ├── csharp.instructions.md   # C# specific rules (applyTo: "**/*.cs")
│   │   ├── react.instructions.md    # React patterns (applyTo: "**/components/**")
│   │   └── api.instructions.md      # API guidelines
│   └── prompts/                      # Reusable prompt templates
│       ├── create-test.prompt.md    # Template for test generation
│       ├── review-pr.prompt.md      # PR review checklist
│       └── refactor.prompt.md       # Refactoring workflow
├── src/
└── tests/
```

## 13. Custom Instructions Files
**Overview:**
Automatically tune Copilot to your coding style and project conventions.

**Global Instructions** (`.github/copilot-instructions.md`):
- Applied to **every** chat request in the workspace.
- Enable via: `github.copilot.chat.codeGeneration.useInstructionFiles` setting.

**Targeted Instructions** (`.github/instructions/*.instructions.md`):
- Use YAML frontmatter to scope to specific files:
```yaml
---
description: "C# coding standards"
applyTo: "**/*.cs"
---
- Use C# 12 primary constructors
- Prefer collection expressions over explicit arrays
- Always use nullable reference types
```

**Key behaviors:**
- Instructions are **automatically attached** when files matching `applyTo` pattern are in context.
- Listed in the **References** section of Copilot's response.
- Use natural language in Markdown format.

## 14. Reusable Prompt Files
**Overview:**
Save frequently used prompts as templates to share with your team.

**Location**: `.github/prompts/*.prompt.md`

**How to use**:
1. Type `#prompt:` in chat input to see available prompts.
2. Or click the ➕ icon in chat and select a prompt file.
3. Add any extra details and submit.

**Example** (`create-test.prompt.md`):
```markdown
Generate unit tests for #selection using:
- xUnit framework with FluentAssertions
- Arrange/Act/Assert pattern
- Cover: happy path, edge cases, error cases
- Use Moq for dependencies
```

**Tip**: Prompt files can reference other prompts with `#prompt:filename` for shared instructions.

## 15. Test Generation Context
**Overview:**
Copilot needs the right context to generate meaningful tests.

**Best practices for test prompts**:
- Reference specific **files or classes**: `@Test #MyService` or `@Test #git_changes`
- Include **sample tests** as templates for style consistency.
- Specify **framework and conventions**: "Use xUnit with FluentAssertions."
- Request **specific coverage**: "Cover edge cases and exception scenarios."

**Example prompts**:
| Prompt | What it does |
|--------|--------------|
| `@Test #BankAccount` | Tests for a specific class |
| `@Test fix my failing tests` | Debug and fix test failures |
| `@Test class Foo, targeting 80% coverage` | Generate tests with coverage goal |
| `/tests` (with selection) | Quick test generation for selected code |

**Using documentation as context**:
- Include sample test files or docs in context for better output.
- Reference testing patterns: "Generate tests similar to `UserServiceTests.cs`."

## 16. Custom Agents & MCP Servers
**Overview:**
Extend Copilot's capabilities with external tools via Model Context Protocol (MCP).

**What is MCP?**
- An open standard for AI models to interact with external tools.
- MCP servers expose **tools** (actions) that agents can discover and invoke.
- Eliminates need for custom integrations per tool.

**How it works in VS Code**:
1. In Chat, select **Agent** mode.
2. Click the **Tools** button (🔧) to see available MCP tools.
3. Select tools to enable for your session.
4. Copilot automatically invokes tools when relevant to your prompt.

**Built-in tools in Agent mode**:
- File read/write operations
- Terminal command execution
- Web search (if enabled)
- Workspace indexing

**Adding custom MCP servers** (`.vscode/mcp.json`):
```json
{
  "servers": {
    "github": {
      "command": "npx",
      "args": ["-y", "@modelcontextprotocol/server-github"]
    },
    "azure": {
      "command": "npx",
      "args": ["-y", "@azure/mcp", "server", "start"]
    }
  }
}
```

**Use cases**:
- **GitHub MCP**: Create PRs, manage issues, list repos directly from chat.
- **Azure MCP**: Deploy resources, query logs, manage services.
- **Custom MCP**: Expose your own APIs/databases as tools.

## 17. Agent Mode Architecture
**Overview:**
Understanding how Agent mode differs from Ask/Edit modes.

**Behavior comparison**:
| Aspect | Ask Mode | Edit Mode | Agent Mode |
|--------|----------|-----------|------------|
| Modifies files | ❌ No | ✅ Yes (with review) | ✅ Yes (iteratively) |
| Runs commands | ❌ No | ❌ No | ✅ Yes |
| Multi-step tasks | ❌ No | Limited | ✅ Yes (autonomous) |
| Uses MCP tools | ❌ No | ❌ No | ✅ Yes |
| Requires approval | N/A | Per edit | Per action |

**Agent mode workflow**:
1. You provide a **high-level goal** (e.g., "Add authentication to this API").
2. Agent **plans** the steps needed.
3. Agent **executes** steps: edits files, runs commands, analyzes output.
4. Agent **iterates** on errors until the task is complete.
5. You **review and approve** changes before they're applied.

**Key settings**:
- `chat.agent.maxRequests`: Max steps before requiring confirmation (default: 5, recommended: 50-128).
- `chat.tools.autoApprove`: Auto-approve tool invocations (use with caution).

## 18. Prompt Engineering for Developers
**Overview:**
Writing effective prompts to get the result you want on the first try.

**The 4 S's of Prompting**:
- **Single**: Give Copilot one clear task at a time.
- **Specific**: Include libraries, versions, patterns (e.g., "Use Python 3.12 and Pydantic v2").
- **Short**: Be concise but descriptive—don't bury the intent.
- **Surround**: Open related files to provide surrounding context.

**Advanced techniques**:
- **Provide examples**: "Generate similar to this existing function..."
- **Specify output format**: "Return as a JSON object with these fields..."
- **Set constraints**: "Keep the function under 20 lines."
- **Request explanations**: "Explain your reasoning step by step."

**Iterative refinement**:
- Don't restart on bad output. Conversate: "That's close, but use `async/await` instead of callbacks."
- Ask for alternatives: "Show me another approach."
- Request improvements: "Make this more readable" or "Optimize for performance."

**Anti-patterns to avoid**:
- ❌ Vague prompts: "Make this better"
- ❌ Multiple unrelated tasks in one prompt
- ❌ Ignoring context: Not opening relevant files
- ❌ Not reviewing: Accepting suggestions blindly