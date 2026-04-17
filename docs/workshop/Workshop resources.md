# GitHub Copilot Workshop — Resources & Sample Collection

> **Purpose:** Reference collection for designing and delivering a GitHub Copilot workshop. Covers hands-on labs, sample repos, official learning paths, guides, and videos.

---

## 1. Hands-on Lab Repositories

Repositories designed to be used directly in a workshop setting, with guided exercises and challenges.

| Repository                                                                                                  | Description                                                                                                         | Duration      | Source         |
| ----------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------- | ------------- | -------------- |
| [skills/getting-started-with-github-copilot](https://github.com/skills/getting-started-with-github-copilot) | Intro to Copilot: code completions, chat, plans, PR summaries. Uses a Codespace.                                    | < 1 hr        | GitHub Skills  |
| [skills/integrate-mcp-with-copilot](https://github.com/skills/integrate-mcp-with-copilot)                   | Agent Mode + MCP server integration. Prerequisite: getting-started exercise.                                        | < 1 hr        | GitHub Skills  |
| [github-samples/pets-workshop](https://github.com/github-samples/pets-workshop)                             | Two versions: 1h (Copilot core) or full-day (Codespaces + GHAS + Actions + Copilot).                                | 1h / Full day | GitHub Samples |
| [github-samples/agents-in-sdlc](https://github.com/github-samples/agents-in-sdlc)                           | Agent Mode, Copilot instructions, coding agent. Flask + Astro + Svelte app.                                         | 1.5–2 hr      | GitHub Samples |
| [github-samples/copilot-hack](https://github.com/github-samples/copilot-hack)                               | Open-form challenges for GitHub Copilot. More exploratory than guided labs.                                         | Variable      | GitHub Samples |
| [microsoft/CopilotHackathon](https://github.com/microsoft/CopilotHackathon)                                 | Labs for Node.js, .NET, Java (Spring Boot / Quarkus), Python (Data Engineer / Scientist), C++. Includes challenges. | Variable      | Microsoft      |

---

## 2. Resource Hubs & Curated Collections

Repositories and pages that aggregate Copilot resources, slides, and links.

| Resource                       | Description                                                                                | URL                                                |
| ------------------------------ | ------------------------------------------------------------------------------------------ | -------------------------------------------------- |
| **Copilot in a Box**           | Curated samples, videos, walkthroughs, and a PowerPoint deck from GitHub DevRel.           | https://github.com/github-samples/copilot-in-a-box |
| **GitHub Samples Org**         | Official GitHub org with sample projects and walkthroughs across GitHub platform features. | https://github.com/github-samples                  |


---

## 3. Microsoft Learn — Learning Paths

Structured, module-based learning for workshop pre-work or follow-up.

| Learning Path | Level | URL |
|---|---|---|
| GitHub Copilot Fundamentals — Part 1 | Beginner / Intermediate | https://learn.microsoft.com/training/paths/copilot/ |
| GitHub Copilot Fundamentals — Part 2 | Beginner / Intermediate | https://learn.microsoft.com/training/paths/gh-copilot-2/ |
| Accelerate App Development with GitHub Copilot | Intermediate | https://learn.microsoft.com/training/paths/accelerate-app-development-using-github-copilot/ |
| Applied Skills: Accelerate AI-assisted dev with Copilot | Assessment lab | https://learn.microsoft.com/credentials/applied-skills/resources/study-guides/apl-2007 |

### Key modules inside the learning paths

- [Introduction to GitHub Copilot](https://learn.microsoft.com/training/modules/introduction-to-github-copilot/)
- [Introduction to prompt engineering with GitHub Copilot](https://learn.microsoft.com/training/modules/introduction-prompt-engineering-with-github-copilot/)
- [Using advanced GitHub Copilot features](https://learn.microsoft.com/training/modules/advanced-github-copilot/)
- [GitHub Copilot Across Environments: IDE, Chat, CLI](https://learn.microsoft.com/training/modules/github-copilot-across-environments/)
- [Management and customization considerations](https://learn.microsoft.com/training/modules/github-copilot-management-and-customizations/)
- [Develop unit tests using GitHub Copilot tools](https://learn.microsoft.com/training/modules/develop-unit-tests-using-github-copilot-tools/)
- [Develop code features using GitHub Copilot tools](https://learn.microsoft.com/training/modules/develop-code-features-using-github-copilot-tools/)
- [Generate documentation using GitHub Copilot tools](https://learn.microsoft.com/training/modules/generate-documentation-using-github-copilot-tools/)
- [Implement code improvements using GitHub Copilot tools](https://learn.microsoft.com/training/modules/implement-code-improvements-using-github-copilot-tools/)
- [Responsible AI with GitHub Copilot](https://learn.microsoft.com/training/modules/responsible-ai-with-github-copilot/)
- [Introduction to GitHub Copilot Business](https://learn.microsoft.com/training/modules/introduction-to-github-copilot-for-business/)
- [Introduction to GitHub Copilot Enterprise](https://learn.microsoft.com/training/modules/introduction-to-github-copilot-enterprise/)
- [Using GitHub Copilot with JavaScript](https://learn.microsoft.com/training/modules/introduction-copilot-javascript/)
- [Using GitHub Copilot with Python](https://learn.microsoft.com/training/modules/introduction-copilot-python/)
- [Developer use cases for AI with GitHub Copilot](https://learn.microsoft.com/training/modules/developer-use-cases-for-ai-with-github-copilot/)

---

## 4. Official Documentation

Reference pages for slides and demo scripting.

| Topic | URL |
|---|---|
| GitHub Copilot Docs (root) | https://docs.github.com/en/copilot |
| Copilot feature matrix (IDE support) | https://docs.github.com/en/copilot/reference/copilot-feature-matrix |
| GitHub Copilot plans & pricing | https://github.com/features/copilot/plans |
| Copilot in VS Code | https://github.com/features/copilot/ai-code-editor |
| Agents on GitHub | https://github.com/features/copilot/agents |
| Copilot CLI | https://github.com/features/copilot/cli |
| Copilot for Business overview | https://github.com/features/copilot/copilot-business |
| Copilot Spaces | https://github.com/copilot/spaces |
| MCP server access configuration | https://docs.github.com/en/copilot/how-tos/administer-copilot/configure-mcp-server-access |
| GitHub Copilot for Azure — example prompts | https://learn.microsoft.com/azure/developer/github-copilot-azure/learn-examples |

---

## 5. Guides & Blog Posts

Articles useful for workshop content on prompt engineering, refactoring, debugging.

| Title | URL | Author / Date |
|---|---|---|
| How to write better prompts for GitHub Copilot | https://github.blog/developer-skills/github/how-to-write-better-prompts-for-github-copilot/ | GitHub Blog |
| Copilot Chat Cookbook | https://github.blog/developer-skills/github/how-to-write-better-prompts-for-github-copilot/ | GitHub Blog |
| How to refactor code with GitHub Copilot | https://github.blog/ai-and-ml/github-copilot/how-to-refactor-code-with-github-copilot/ | GitHub Blog |
| How to debug code with GitHub Copilot | https://github.blog/ai-and-ml/github-copilot/how-to-debug-code-with-github-copilot/ | GitHub Blog |
| GitHub Copilot Blog (latest posts) | https://github.blog/ai-and-ml/github-copilot/ | GitHub Blog |





