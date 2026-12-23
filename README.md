# AIO Experience Intelligence

Comprehensive design knowledge and practical guidance for LLM-driven design work. Experience Intelligence makes good design practice a default part of the engineering process: whenever an LLM undertakes design-related work, it loads the relevant skills, consults authoritative documentation, applies established design principles, considers accessibility and internationalisation, and produces interfaces appropriate to the target platform.

- **Plugin id:** `aio.experience-intelligence`
- **Package type:** knowledge and skill package — no executable capabilities, tools, file handlers or resources
- **Entry class:** `AioMcp.Plugins.ExperienceIntelligence.ExperienceIntelligencePlugin`
- **AIO.Sdk:** 0.0.9 (manifest `sdkVersion` 1.0.0)
- **Permissions:** none
- **Skills:** 28 independently loadable skills, 5 bundled reference documents, 10 design patterns and 10 anti-patterns
- **Task categories:** 13 (`design` root plus 12 focused child categories)

## Purpose

Design is not an aesthetic exercise. It must account for the people using the software, the environment in which it is used, the tasks they need to complete, and the technical platform on which it runs.

The package teaches the LLM to:

- Design intuitive, consistent and task-focused user experiences.
- Understand the relationship between UX, UI, interaction design, visual design and motion.
- Apply established principles and platform conventions instead of inventing arbitrary conventions.
- Research current platform documentation, WCAG, WAI-ARIA and related standards before implementation.
- Produce accessible, responsive and internationally adaptable interfaces.
- Reduce unnecessary interaction and cognitive overhead while preserving capability for expert users.
- Design clear information hierarchies, navigation structures and complete interaction states.
- Evaluate design decisions by usability and evidence rather than personal aesthetic preference.

## How it works

Experience Intelligence follows the existing AIO-MCP plugin architecture:

1. `ExperienceIntelligencePlugin.Configure` registers the design task categories and all skills with `IPluginBuilder.AddCategory` / `AddSkill`.
2. `ExperienceSkillCatalog` holds discovery metadata in C# (`SkillDescriptor` records) and embeds the long-form guidance from `Skills/Content/*.md` as assembly resources. Loading is lazy: the LLM searches skills through `search_skills` and loads only what the task needs via `load_skill`.
3. Skill dependencies load recursively through AIO-MCP `load_skill`. Every specialist skill depends (directly or transitively) on `design-foundations`, so general design process and research discipline are always present.
4. Bundled reference documents (`Skills/References/*.md`) are attached to relevant skills as structured `SkillReference` content. Each skill and reference also lists primary external sources with URLs so the LLM can verify current guidance.

The package does not implement its own orchestration, discovery, retrieval or documentation machinery; it reuses AIO-MCP core skill discovery and loading.

### Structure

```text
experience-intelligence/
├── README.md
├── aio.plugin.json
├── AioMcp.Plugins.ExperienceIntelligence.csproj
├── ExperienceIntelligencePlugin.cs          # registers categories and skills
├── Skills/
│   ├── ExperienceSkillCatalog.cs            # skill metadata, dependencies, references
│   ├── Content/                             # one embedded Markdown document per skill
│   │   ├── design-foundations.md
│   │   ├── web-design.md
│   │   ├── ... (20 files)
│   │   └── data-heavy-interfaces.md
│   └── References/                          # bundled reference documents
│       ├── documentation-sources.md
│       ├── accessibility-standards.md
│       ├── platform-guidelines.md
│       └── design-glossary.md
└── .gitignore
```

This adapts the suggested `skills/<name>/SKILL.md` layout to the established convention used by sibling AIO-MCP knowledge plugins: one embedded Markdown file per skill under `Skills/Content/`, registered through a catalog and served by the SDK `SkillDescriptor.Instructions` contract. No custom file handlers or SDK changes are required.

## Skills

| Skill id | Discipline | Depends on |
|---|---|---|
| `design-foundations` | Entry point: design process, research-before-design workflow, documentation discovery, core principles, skill routing and quality bar | — |
| `web-design` | Website and web application design: IA, navigation, landing pages, app shells, forms, tables, search/filter, states, progressive enhancement, touch/keyboard, theming | design-foundations, visual-design, interaction-design, accessibility, responsive-design |
| `desktop-design` | Native desktop conventions, windows, menus, toolbars, panels, dialogs, tabs, multi-window, drag/drop, shortcuts, command palettes, preferences, autosave/recovery, background tasks, multi-monitor, high-DPI; professional workspaces | design-foundations, interaction-design, keyboard-interaction, accessibility |
| `apple-design-philosophy` | Apple HIG philosophy: clarity, deference, depth, consistency, direct manipulation, feedback, attention, content-first, progressive disclosure, three-click principle, simplicity without sacrificing capability | design-foundations, accessibility |
| `mobile-design` | Touch-first interaction, reachability, targets, gestures with alternatives, safe areas, orientation, mobile navigation/forms, keyboards, sensors, haptics, notifications, offline, permissions, lifecycle, touch accessibility | design-foundations, interaction-design, accessibility |
| `game-ui` | Game menus, settings, inventory, character/equipment, quests, maps, dialogue, skill trees, notifications, multiplayer/lobby/matchmaking, results, onboarding, controller/keyboard/touch, diegetic/non-diegetic | design-foundations, visual-design, interaction-design |
| `hud-design` | HUD elements, composition, safe zones, peripheral awareness, contrast over dynamic backgrounds, occlusion, scaling, diegetic/spatial/meta/non-diegetic approaches | design-foundations, game-ui, visual-design, interaction-design |
| `visual-design` | Hierarchy, alignment, proximity, contrast, balance, whitespace, grids, spacing systems, typography, icons, imagery and composition | design-foundations |
| `colour-theory` | Palettes and harmony, hue/saturation/value, WCAG contrast, semantic colour systems and themes, colour-blind accessibility | design-foundations, visual-design |
| `interaction-design` | Affordances, signifiers, feedback, constraints, mapping, direct manipulation, recognition vs recall, discoverability, errors, undo, progressive disclosure, complete states, microinteractions | design-foundations |
| `keyboard-interaction` | Platform shortcuts, focus order/visibility/management, modal trapping, roving tabindex, arrow keys, skip links, command palettes, shortcut discovery/remapping | design-foundations, interaction-design |
| `accessibility` | WCAG 2.2 AA, POUR, assistive technology, keyboard, reduced motion, high contrast, text scaling, platform accessibility, verification | design-foundations |
| `aria-and-semantic-html` | Native semantic HTML first and complete WAI-ARIA attribute guidance, live regions, keyboard widget patterns, common ARIA mistakes | design-foundations, accessibility |
| `internationalisation` | Unicode/UTF-8, BCP 47 locales, externalised resources, ICU plurals, locale-aware formatting, time zones/calendars, RTL/bidi, logical CSS properties, expansion, fonts, collation/search, testing | design-foundations |
| `responsive-design` | Breakpoints, fluid layout, Grid/Flexbox, container queries, responsive type, adaptive navigation, content prioritisation, orientation, resizing, zoom/text scaling, input modality | design-foundations, visual-design |
| `design-systems` | Design tokens, component libraries, variants and states, theming, brand consistency, documentation, visual regression, governance and reuse | design-foundations, visual-design |
| `ux-research` | Evidence discipline, personas, journeys, stories, task analysis, flows, mental models, cognitive load, Hick/Fitts/Gestalt/Nielsen, onboarding, usability and A/B testing, evaluation | design-foundations |
| `motion-design` | Purposeful motion, timing/easing, hierarchy, state/page/element/gesture transitions, loading and skeletons, spatial continuity, reduced motion, performance | design-foundations, interaction-design |
| `forms-and-data-entry` | Labels, helper text, required/optional, input types and autofill, grouping, validation timing, error messages, accessible errors, selects, dates, passwords, uploads, multi-step forms, large data entry, mobile/keyboard ergonomics | design-foundations, interaction-design, accessibility |
| `data-heavy-interfaces` | Dashboards, analytics, tables, virtualised lists, sorting/filtering/search, hierarchy, master-detail, drill-down, charts, selection, bulk actions, persistent filters, empty/error states, performance | design-foundations, visual-design, interaction-design, accessibility |

### Skill routing examples

| Task | Skills loaded (including automatic dependencies) |
|---|---|
| Build a website | `design-foundations`, `web-design`, `visual-design`, `interaction-design`, `accessibility`, `responsive-design`, `aria-and-semantic-html` (if added) |
| Design a desktop application | `design-foundations`, `desktop-design`, `interaction-design`, `keyboard-interaction`, `accessibility` |
| Design an iOS application | `design-foundations`, `apple-design-philosophy`, `mobile-design`, `interaction-design`, `accessibility` |
| Design an Android application | `design-foundations`, `mobile-design`, `interaction-design`, `accessibility` plus Material/Android documentation |
| Create a game menu | `design-foundations`, `game-ui`, `visual-design`, `interaction-design` |
| Design an FPS HUD | `design-foundations`, `hud-design`, `game-ui`, `visual-design`, `interaction-design` |
| Create a dashboard | `design-foundations`, `data-heavy-interfaces` (plus `web-design` or `desktop-design`, `visual-design`, `interaction-design`, `accessibility`) |
| Design a multilingual application | `design-foundations`, `internationalisation` (plus `responsive-design`, `accessibility`) |
| Design tokens and components | `design-foundations`, `design-systems`, `visual-design`, `colour-theory` when colour is involved |

## Task categories and discovery

The package registers a root `design` category and focused child categories so design research is surfaced for relevant queries:

| Category id | Focus | Example queries that should surface it |
|---|---|---|
| `design` | All Experience Intelligence design knowledge and practice | design, UX, UI, user experience, usability |
| `design.web` | Web, website, landing page, web app, responsive interfaces | website, landing page, web app, responsive design, CSS layout |
| `design.desktop` | Desktop applications and professional workspaces | desktop app, native app, IDE, professional tool, command palette |
| `design.mobile` | Mobile and Apple platform design | mobile app, iOS, Android, touch interface, Apple HIG |
| `design.games` | Game UI and HUD design | game menu, game UI, HUD, inventory, controller navigation |
| `design.inclusion` | Accessibility, internationalisation and inclusive design | accessibility, WCAG, ARIA, keyboard, i18n, RTL, translation |
| `design.visual` | Visual design, colour, typography, motion and design systems | visual design, colour palette, typography, animation, design tokens |
| `design.research` | UX research, usability and evaluation | personas, user journey, usability testing, heuristic evaluation |

Each skill also carries searchable categories, examples and workflow guidance so `search_skills` finds it by domain terms (for example `query: "hud"`, `query: "wcag aria"`, `category: "design.web"`, or `tag: "dashboard"`).

## Bundled reference documents

| Reference | Attached to / available from | Content |
|---|---|---|
| `documentation-sources.md` | `design-foundations`, `web-design`, `accessibility`, `aria-and-semantic-html`, `internationalisation`, `ux-research` | Authoritative source catalog by domain with URLs and research workflow guidance |
| `accessibility-standards.md` | `accessibility`, `aria-and-semantic-html`, `colour-theory`, `keyboard-interaction`, `web-design`, `mobile-design`, `game-ui`, `hud-design`, `motion-design`, `forms-and-data-entry`, `data-heavy-interfaces` | WCAG 2.2 POUR/AA criteria, new 2.2 criteria, ARIA/APG, platform accessibility, legal context (awareness), verification methods |
| `platform-guidelines.md` | `web-design`, `desktop-design`, `apple-design-philosophy`, `mobile-design`, `game-ui`, `hud-design`, `keyboard-interaction`, `responsive-design`, `design-systems`, `data-heavy-interfaces` | Apple HIG/accessibility, Material/Android, Fluent/Windows, web standards, games and research sources |
| `design-glossary.md` | Most skills | Shared vocabulary across UX, visual, accessibility, i18n and game design |

The LLM is instructed to consult primary sources and not rely exclusively on pretrained knowledge. Platform and standards guidance is version-sensitive: verify current versions before relying on specific criteria, components, measurements or APIs.

## Usage

In a running AIO-MCP server with the plugin installed (or in `--dev` mode), use the standard core tools:

```json
// search_skills
{ "query": "design a mobile app accessible" }
{ "query": "hud design" }
{ "category": "design.web" }

// load_skill
{ "skill_id": "design-foundations" }
{ "skill_id": "accessibility" }
{ "skill_id": "hud-design" }
```

Loading a specialist skill automatically resolves its dependencies. For example, loading `hud-design` loads `hud-design`, `game-ui`, `visual-design`, `interaction-design`, `design-foundations` and their attached references. Every skill remains individually loadable by id.

## Build and test locally

```bash
dotnet build -c Release
```

Run the built-in plugin verification (builds and loads the plugin in an isolated dev home, reports state, capabilities, skills and diagnostics):

```json
// aio.plugin.test
{ "path": ".", "configuration": "Release", "build": true, "check": true }
```

Manual dev mode:

```bash
aio-mcp --dev list-actions
aio-mcp --dev call-action search_skills '{"query":"hud design"}'
aio-mcp --dev call-action load_skill '{"skill_id":"design-foundations"}'
```

Use `--home /tmp/aio-test-home` to isolate configuration, logs and extensions from your normal AIO home.

## Install

```bash
aio-mcp install ./bin/Release/net10.0 --trust
```

No `--grant` is needed because the plugin declares no permissions. Restart/reconnect the MCP client after installing. `--trust` marks plugin skills trusted (otherwise they load with a warning). Installed files go to `~/.aiomcp/extensions/aio.experience-intelligence/1.0.0/`.

For NuGet/Git distribution, `dotnet pack` includes `aio.plugin.json` beside the DLL under `lib/net10.0/` and the README as the package readme.

## Design decisions and boundaries

- **Knowledge and skill package only:** no `AddCapability`, `AddTool`, `AddResource`, `AddFileType`, `AddFileHandler`, `AddEnricher` or `AddContextProvider` registrations. The package teaches and routes design expertise through existing skill discovery.
- **Adapted layout:** the requested `skills/<name>/SKILL.md` and `references/*` structure is represented as `Skills/Content/<id>.md` and `Skills/References/*.md`, embedded resources registered via `SkillDescriptor`, matching sibling AIO-MCP knowledge plugins and avoiding custom SDK/host changes.
- **Composable dependencies:** mandatory baseline (`design-foundations`) and cross-cutting concerns (accessibility, keyboard, visual, interaction) are declared as dependencies; specialist skills stay independently loadable.
- **No unrelated changes:** only files in this project directory were created; no sibling plugin, SDK or core files were modified.

## Sources and standards

Primary sources referenced throughout the package include W3C WAI (WCAG 2.2, WAI-ARIA 1.2, WAI-ARIA Authoring Practices Guide), W3C Internationalization, Unicode/CLDR/ICU, WHATWG HTML Living Standard, MDN, Apple Human Interface Guidelines and accessibility resources, Material Design 3 and Android accessibility guidance, Microsoft Fluent 2 / Windows app design / accessibility, Nielsen Norman Group, Game Accessibility Guidelines and Xbox Accessibility Guidelines. See `Skills/References/documentation-sources.md` for the full catalog and URLs.

---

# Addendum: AI-Native Design, Content, IA, Data Visualisation, Validation, Trust and Patterns

This addendum is additive: the original 20 skills, 8 categories and 4 reference documents are retained. It introduces 8 additional skills, 5 additional child categories, a fifth reference document, and explicit **Patterns** and **Anti-Patterns** collections.

## Updated structure

```text
experience-intelligence/
├── Skills/
│   ├── ExperienceSkillCatalog.cs              # original catalog (now partial)
│   ├── ExperienceSkillCatalog.Additions.cs    # additive definitions + reference/pattern loading
│   ├── Content/                               # 28 embedded skill documents
│   ├── References/                            # 5 embedded reference documents
│   ├── Patterns/                              # 10 embedded pattern documents
│   └── AntiPatterns/                          # 10 embedded anti-pattern documents
├── ExperienceIntelligencePlugin.cs            # original + 5 additive categories
├── aio.plugin.json                            # 28 skills, 13 categories
├── AioMcp.Plugins.ExperienceIntelligence.csproj
└── README.md
```

The plugin still exposes **no capabilities, tools, file handlers or resources**.

## Knowledge architecture: Skills vs References vs Patterns vs Anti-Patterns

| Type | Folder | Purpose | How AIO-MCP exposes it |
|---|---|---|---|
| **Skills** | `Skills/Content/` | How the LLM should approach and perform design work: process, principles, decision guidance, checklists | `SkillDescriptor.Instructions`; discovered via `search_skills`, loaded via `load_skill` |
| **References** | `Skills/References/` | Authoritative standards, specifications, platform documentation and source catalogs | `SkillReference` entries attached to relevant skills |
| **Patterns** | `Skills/Patterns/` | Reusable, established solutions to recurring design problems with anatomy, behaviour and validation guidance | `SkillReference` entries on `design-patterns` skill |
| **Anti-patterns** | `Skills/AntiPatterns/` | Common design mistakes, why they are harmful, how to detect them and what to do instead | `SkillReference` entries on `design-anti-patterns` skill |

## New skills

| Skill id | Discipline | Dependencies |
|---|---|---|
| `ai-native-interface-design` | Interfaces around AI agents, LLMs and intent-driven interaction: conversational vs traditional navigation, intent-based interaction, dynamic/context-generated interfaces, generated forms/workflows, multiple possible actions, clarification, plan preview before execution, progress, intermediate results, approval, permission boundaries, undo/rollback, explainability, uncertainty, context continuity, conversational↔graphical switching. Core principle: expose only the information/controls needed for the current task, not the whole application's navigation. | design-foundations, interaction-design, content-design, trust-and-consent-design |
| `content-design` | UX writing and microcopy: button labels, navigation terminology, error/validation/empty-state/onboarding/tooltip/confirmation/notification wording, tone and consistency, plain language, audience, translation-friendly writing | design-foundations, interaction-design, accessibility |
| `information-architecture` | Hierarchical organisation, navigation models, taxonomies, categorisation, naming, relationships, findability, information scent, progressive disclosure, search-based navigation, breadcrumbs, contextual navigation, depth, complex app navigation; user mental model vs internal architecture | design-foundations, ux-research |
| `data-visualisation` | Question-first chart selection: bar, line, scatter, area, histogram, heatmap, treemap, network, geospatial, statistical distributions; visual encoding, axes/scales, colour mapping, legends, tooltips, interactive exploration, missing data, misleading charts, accessibility, high-density data | design-foundations, visual-design, colour-theory, accessibility |
| `design-validation` | Design → implement → render → inspect → correct → verify cycle: screenshot comparison/visual regression, layout consistency, breakpoint testing, cross-browser/platform rendering, state coverage, interaction testing, accessibility testing, typography verification, token consistency, layout shift detection, spec comparison | design-foundations, accessibility, responsive-design |
| `trust-and-consent-design` | Permission requests, sensitive information, destructive actions, confirmation design, reversibility, data deletion, financial transactions, external communications, transparency, privacy indicators, security UX, consent and dark-pattern avoidance | design-foundations, interaction-design, accessibility |
| `design-patterns` | Pattern library: how to select, adapt and validate established patterns | design-foundations, interaction-design, accessibility |
| `design-anti-patterns` | Anti-pattern review library: detection, harm, replacement patterns | design-foundations, accessibility |

## New discovery categories

| Category id | Focus |
|---|---|
| `design.ai` | AI-native, agentic and trustworthy interfaces (intent, generated UI, plan preview, permissions, consent, privacy) |
| `design.content` | Content design, microcopy, information architecture and navigation |
| `design.data` | Data visualisation and data-heavy interfaces |
| `design.validation` | Design validation, visual regression and rendered-interface QA |
| `design.patterns` | Design patterns and anti-patterns for recurring problems and reviews |

The root `design` category automatically includes all 28 skills.

## Design patterns (10)

`Skills/Patterns/`:

- `accessible-modal-dialog`
- `command-palette`
- `clarifying-question-card`
- `agent-action-preview-and-approval`
- `generated-review-form`
- `undo-with-recovery-window`
- `inline-validation-with-error-summary`
- `empty-state-with-next-action`
- `master-detail-inspector`
- `accessible-data-table`

Each pattern documents the problem, when to use (and when not), anatomy, interaction/keyboard behaviour, accessibility/i18n, edge cases, validation and related patterns/anti-patterns. Load `design-patterns` to receive all pattern documents as references.

## Anti-patterns (10)

`Skills/AntiPatterns/`:

- `clickable-div-for-button`
- `placeholder-as-label`
- `color-only-status`
- `hover-only-controls`
- `confirmation-overload`
- `silent-agent-action`
- `chatbot-navigation-mirror`
- `spinner-without-progress-or-failure`
- `modal-for-everything`
- `misleading-chart-axis`

Load `design-anti-patterns` to receive all anti-pattern documents as references.

## New reference document

- `Skills/References/ai-and-trust-guidelines.md` — authoritative sources for human-AI interaction, agentic UX, AI risk/governance, privacy/consent, dark patterns, content design, information architecture, data visualisation and design validation. Attached to the new skills alongside existing references.

## Updated usage examples

```json
// search_skills
{ "query": "design an AI agent interface with approval and undo" }
{ "query": "write button labels and error messages" }
{ "query": "choose a chart for time series" }
{ "query": "visual regression screenshot testing" }

// load_skill
{ "skill_id": "ai-native-interface-design" }
{ "skill_id": "design-patterns" }
{ "skill_id": "design-anti-patterns" }
{ "skill_id": "data-visualisation" }
```

Loading `ai-native-interface-design` resolves its dependencies (`design-foundations`, `interaction-design`, `content-design`, `trust-and-consent-design` and transitive `accessibility`). Loading `design-patterns` returns the pattern instructions plus the 10 pattern documents as structured references. Loading `design-anti-patterns` returns the anti-pattern instructions plus the 10 anti-pattern documents.

## Implementation notes

- Original catalog is now `partial`; additive definitions and `CreateReference` routing (`pattern:` / `antipattern:` prefixes) live in `Skills/ExperienceSkillCatalog.Additions.cs`.
- `.csproj` embeds `Skills/Patterns/*.md` and `Skills/AntiPatterns/*.md` in addition to existing Content/References resources.
- Original 20 skills and 8 categories were not rewritten or removed; small cross-reference addenda were appended to related existing skills.
- Still zero capabilities/tools/permissions: pattern and anti-pattern documents are served as `SkillReference` content on loadable skills, using only existing AIO-MCP discovery/loading mechanisms.

## Addendum validation checklist

- `dotnet build -c Release` succeeds with 0 warnings/errors.
- `aio.plugin.test` reports `active`, capabilities `0`, tools `0`, 28 manifest skills, no diagnostics.
- All 28 skills load independently with expected dependencies; `design-patterns` returns 10 patterns + glossary; `design-anti-patterns` returns 10 anti-patterns + glossary.
- `search_skills` and `search_task_categories` surface the new categories/skills for AI-native, content, IA, data visualisation, validation, trust and patterns queries.
- All documentation URLs resolve.
