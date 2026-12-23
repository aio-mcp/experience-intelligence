using AIO.Sdk;
using AIO.Sdk.Categories;
using AioMcp.Plugins.ExperienceIntelligence.Skills;

namespace AioMcp.Plugins.ExperienceIntelligence;

/// <summary>
/// Entry point for the Experience Intelligence plugin. Registers the design knowledge categories
/// and independently loadable skills; the package intentionally exposes no executable capabilities
/// or MCP tools.
/// </summary>
public sealed class ExperienceIntelligencePlugin : IAioPlugin
{
    /// <summary>Registers the Experience Intelligence task categories and skills.</summary>
    /// <param name="builder">The host plugin builder.</param>
    public void Configure(IPluginBuilder builder)
    {
        var skills = ExperienceSkillCatalog.DescribeAll();
        var allSkillIds = skills.Select(skill => skill.Id).ToList();

        builder
            .AddCategory(new TaskCategoryDescriptor
            {
                Id = "design",
                Name = "Experience Intelligence — Design Knowledge and Practice",
                Description =
                    "Comprehensive design knowledge and practical guidance for LLM-driven design work: UX, UI, visual design, colour, " +
                    "typography, layout, interaction design, keyboard access, accessibility/WCAG/ARIA, internationalisation, responsive " +
                    "and adaptive design, design systems, UX research, motion, forms, data-heavy interfaces, desktop/mobile/Apple " +
                    "platform conventions and game UI/HUD design. Always consider design expertise and documentation research for " +
                    "interface and experience decisions.",
                Tags =
                [
                    "design", "ux", "ui", "user-experience", "user-interface", "visual-design", "interaction-design",
                    "accessibility", "wcag", "aria", "usability", "responsive-design", "internationalisation", "i18n",
                    "design-systems", "typography", "colour", "layout", "motion", "game-ui", "hud", "mobile", "desktop", "web"
                ],
                Skills = allSkillIds,
                Examples =
                [
                    "Design a website, web app, desktop app, mobile app, game menu or HUD",
                    "Review an interface for usability, accessibility, i18n and platform conventions",
                    "Research design guidelines and documentation before implementing an interface"
                ]
            })
            .AddCategory(Category(
                "design.web",
                "Web Design and Responsive Interfaces",
                "Designing modern websites and web applications: information architecture, navigation, landing pages, web app interfaces, responsive and adaptive layouts, forms, tables, search and filtering, interaction states, semantics, accessibility, internationalisation and theming.",
                ["design", "web", "website", "web-design", "web-app", "responsive", "adaptive", "frontend", "html", "css", "information-architecture"],
                [
                    "design-foundations", "web-design", "responsive-design", "visual-design", "colour-theory",
                    "interaction-design", "accessibility", "aria-and-semantic-html", "internationalisation",
                    "forms-and-data-entry", "data-heavy-interfaces", "ux-research", "design-systems", "motion-design",
                    "keyboard-interaction"
                ],
                [
                    "Design a responsive website and landing page",
                    "Design a web application with navigation, forms, tables and filters",
                    "Make a web interface accessible and internationalised"
                ]))
            .AddCategory(Category(
                "design.desktop",
                "Desktop Applications and Professional Workspaces",
                "Desktop application UX/UI and workspace-oriented professional tools such as IDEs, creative software, engineering tools and data editors: native conventions, windows, menus, toolbars, panels, dialogs, tabs, multi-window workflows, drag and drop, shortcuts, command palettes, docking, preferences, notifications, autosave, recovery, background tasks, multi-monitor, high-DPI and native integration.",
                ["design", "desktop", "desktop-app", "native-app", "workspace", "professional-tools", "ide", "creative-tools", "menus", "windows", "macos", "windows-app"],
                [
                    "design-foundations", "desktop-design", "interaction-design", "keyboard-interaction", "accessibility",
                    "visual-design", "colour-theory", "internationalisation", "responsive-design", "design-systems",
                    "ux-research", "motion-design", "forms-and-data-entry", "data-heavy-interfaces", "apple-design-philosophy"
                ],
                [
                    "Design a native desktop application with menus, panels and dialogs",
                    "Design a professional workspace with command palette and customisable layout",
                    "Plan autosave, recovery and long-running task UX for a desktop app"
                ]))
            .AddCategory(Category(
                "design.mobile",
                "Mobile and Apple Platform Design",
                "Touch-first mobile application design and Apple Human Interface Guidelines philosophy: reachability, touch targets, gestures, safe areas, orientation, mobile navigation, forms and keyboards, sensors, permissions, offline behaviour, lifecycle, touch accessibility, iOS/iPadOS/Android conventions, clarity, deference, depth and the three-click principle.",
                ["design", "mobile", "mobile-app", "touch", "ios", "ipados", "android", "apple-design", "human-interface-guidelines", "hig", "macos", "watchos", "visionos"],
                [
                    "design-foundations", "mobile-design", "apple-design-philosophy", "interaction-design", "accessibility",
                    "visual-design", "colour-theory", "internationalisation", "responsive-design", "design-systems",
                    "ux-research", "motion-design", "forms-and-data-entry"
                ],
                [
                    "Design an iOS or Android application flow and navigation",
                    "Apply Apple Human Interface Guidelines to a mobile interface",
                    "Design touch, keyboard, permission and offline experiences"
                ]))
            .AddCategory(Category(
                "design.games",
                "Game UI and HUD Design",
                "Game interface and Heads-Up Display design: menus, settings, inventory, dialogue, quests, maps, skill trees, multiplayer/lobby/matchmaking, results and tutorials; controller, keyboard/mouse and touch navigation; diegetic and non-diegetic interfaces; HUD composition, readability, peripheral awareness, safe zones, dynamic backgrounds and accessibility.",
                ["design", "game", "games", "game-ui", "game-ux", "hud", "hud-design", "controller", "menus", "game-design", "diegetic", "heads-up-display"],
                [
                    "design-foundations", "game-ui", "hud-design", "visual-design", "colour-theory", "interaction-design",
                    "accessibility", "motion-design", "ux-research", "design-systems", "keyboard-interaction", "responsive-design"
                ],
                [
                    "Design a game main menu, pause menu and settings screens",
                    "Design an inventory, dialogue or skill tree interface",
                    "Design a readable HUD for a combat or action game"
                ]))
            .AddCategory(Category(
                "design.inclusion",
                "Accessibility, Internationalisation and Inclusive Design",
                "Making interfaces accessible and internationally adaptable: WCAG 2.2 AA, semantic HTML, WAI-ARIA, keyboard and focus, assistive technology, contrast, reduced motion, high contrast, text scaling, Unicode and UTF-8, locales, RTL and bidi, translation expansion, locale-aware formatting and internationalisation architecture.",
                ["design", "accessibility", "a11y", "wcag", "aria", "semantic-html", "keyboard", "internationalisation", "internationalization", "i18n", "localization", "l10n", "rtl", "inclusive-design"],
                [
                    "design-foundations", "accessibility", "aria-and-semantic-html", "keyboard-interaction",
                    "internationalisation", "colour-theory", "visual-design", "responsive-design", "forms-and-data-entry",
                    "mobile-design", "motion-design"
                ],
                [
                    "Audit a web interface against WCAG 2.2 AA",
                    "Add semantic HTML and correct ARIA to custom components",
                    "Make an application support RTL and multiple locales"
                ]))
            .AddCategory(Category(
                "design.visual",
                "Visual Design, Colour and Motion Systems",
                "Visual design foundations: visual hierarchy, layout, composition, spacing systems, typography, icons and imagery; colour theory, palettes, semantic colour tokens, contrast and accessibility; motion, animation and microinteractions; design tokens, component consistency and theming.",
                ["design", "visual-design", "colour-theory", "color-theory", "typography", "layout", "composition", "spacing", "icons", "imagery", "motion", "animation", "design-tokens", "design-systems", "theming"],
                [
                    "design-foundations", "visual-design", "colour-theory", "motion-design", "interaction-design",
                    "design-systems", "responsive-design", "web-design", "hud-design"
                ],
                [
                    "Create a visual hierarchy, typography scale and spacing system",
                    "Build an accessible semantic colour palette for light and dark themes",
                    "Define motion tokens and microinteractions for a product"
                ]))
            .AddCategory(Category(
                "design.research",
                "UX Research, Usability and Evaluation",
                "Understanding users and evaluating design decisions: personas, journeys, user stories, task analysis, user flows, mental models, cognitive load, Hick's and Fitts's laws, Gestalt principles, Nielsen's heuristics, onboarding, usability testing, A/B testing, heuristic evaluation, task completion, learnability, efficiency and satisfaction.",
                ["design", "ux-research", "user-research", "usability", "usability-testing", "heuristics", "evaluation", "personas", "user-journey", "task-analysis", "ux"],
                [
                    "design-foundations", "ux-research", "interaction-design", "accessibility", "forms-and-data-entry",
                    "data-heavy-interfaces", "visual-design", "colour-theory", "keyboard-interaction", "motion-design"
                ],
                [
                    "Plan usability testing for a new product flow",
                    "Create personas, user journeys and task flows from evidence",
                    "Evaluate an interface with Nielsen's heuristics and accessibility checks"
                ]));

        builder
            .AddCategory(Category(
                "design.ai",
                "AI-Native, Agentic and Trustworthy Interfaces",
                "Designing interfaces around AI agents, LLMs and intent-driven interaction: conversational versus traditional navigation, intent-based interaction, dynamic/context-generated interfaces, generated forms and workflows, multiple possible actions, clarification, plan preview and approval before execution, progress and intermediate results, permission boundaries, undo/rollback, explainability, uncertainty, context across interactions, conversational/graphical switching, consent, privacy, destructive actions and trust.",
                ["design", "ai", "ai-native", "agentic", "agents", "llm", "conversational-ui", "intent", "generated-ui", "human-in-the-loop", "trust", "consent", "privacy", "permissions", "safety"],
                [
                    "design-foundations", "ai-native-interface-design", "trust-and-consent-design", "content-design",
                    "interaction-design", "accessibility", "design-patterns", "design-anti-patterns", "information-architecture"
                ],
                [
                    "Design an agentic workflow with intent preview, approval, progress and rollback",
                    "Design permission requests, consent and privacy indicators for an AI feature",
                    "Decide whether to use conversation, generated form, command palette, dashboard or direct execution"
                ]))
            .AddCategory(Category(
                "design.content",
                "Content Design, Microcopy and Information Architecture",
                "Interface language and structure: UX writing, microcopy, action-oriented button labels, navigation terminology, error/validation/empty-state/confirmation/notification wording, tone and consistency, plain language, technical vs non-technical audiences, translation-friendly writing, hierarchical organisation, navigation models, taxonomies, naming conventions, findability, information scent and complex application navigation.",
                ["design", "content-design", "ux-writing", "microcopy", "copywriting", "plain-language", "terminology", "information-architecture", "ia", "navigation", "taxonomy", "findability"],
                [
                    "design-foundations", "content-design", "information-architecture", "ux-research", "accessibility",
                    "web-design", "mobile-design", "forms-and-data-entry", "internationalisation"
                ],
                [
                    "Write clearer button labels, errors, empty states and confirmations",
                    "Organise application navigation around users' mental models",
                    "Create a taxonomy, naming convention and content style guide"
                ]))
            .AddCategory(Category(
                "design.data",
                "Data Visualisation and Data-Heavy Interfaces",
                "Choosing and designing visualisations that answer a question: chart types (bar, line, scatter, area, histogram, heatmap, treemap, network, geospatial, statistical), visual encoding, axes/scales, colour mapping, legends, tooltips, interactive exploration, missing data, misleading charts, accessibility, high-density data, dashboards, tables, filtering and drill-down.",
                ["design", "data-visualisation", "data-visualization", "charts", "graphs", "dataviz", "dashboard", "analytics", "tables", "heatmap", "treemap", "geospatial", "visual-encoding", "accessibility"],
                [
                    "design-foundations", "data-visualisation", "data-heavy-interfaces", "visual-design", "colour-theory",
                    "accessibility", "interaction-design", "web-design", "desktop-design"
                ],
                [
                    "Choose a chart for a time series, category comparison or distribution",
                    "Design an accessible chart with honest axes, colour mapping and tooltips",
                    "Review a dashboard or ML/engineering visualisation for misleading encodings"
                ]))
            .AddCategory(Category(
                "design.validation",
                "Design Validation and Visual Regression",
                "Practical verification of rendered interfaces: design → implement → render → inspect → correct → verify. Screenshot/visual regression testing, layout consistency, responsive breakpoint testing, cross-browser/cross-platform rendering, component state coverage, interaction testing, accessibility testing, typography verification, design token consistency, layout shift detection and spec comparison.",
                ["design", "design-validation", "visual-regression", "screenshot-testing", "design-qa", "testing", "qa", "responsive-testing", "cross-browser", "design-tokens", "typography-verification", "layout-shift", "accessibility-testing"],
                [
                    "design-foundations", "design-validation", "accessibility", "responsive-design", "design-systems",
                    "interaction-design", "motion-design", "visual-design", "colour-theory", "design-patterns",
                    "design-anti-patterns", "keyboard-interaction"
                ],
                [
                    "Set up screenshot comparison and visual regression for a component library",
                    "Validate implementation against design specs, tokens and states",
                    "Check responsive breakpoints, typography, accessibility and layout shifts before release"
                ]))
            .AddCategory(Category(
                "design.patterns",
                "Design Patterns and Anti-Patterns",
                "Reusable established solutions to recurring interface problems (accessible modal dialog, command palette, clarifying question card, agent action preview and approval, generated review form, undo with recovery window, inline validation with error summary, empty state with next action, master-detail inspector, accessible data table) and common design mistakes with why they harm users and what to do instead.",
                ["design", "design-patterns", "patterns", "anti-patterns", "antipatterns", "ui-patterns", "components", "review", "audit", "accessibility-defects", "usability-defects"],
                [
                    "design-patterns", "design-anti-patterns", "design-foundations", "interaction-design", "accessibility",
                    "design-systems", "content-design", "ai-native-interface-design", "trust-and-consent-design",
                    "forms-and-data-entry", "data-heavy-interfaces"
                ],
                [
                    "Find a pattern for an accessible modal, command palette or generated review form",
                    "Review an interface for clickable-div, placeholder-as-label or confirmation-overload defects",
                    "Replace a flawed implementation with a validated pattern"
                ]));

        foreach (var skill in skills)
        {
            builder.AddSkill(skill);
        }
    }

    private static TaskCategoryDescriptor Category(
        string id,
        string name,
        string description,
        IReadOnlyList<string> tags,
        IReadOnlyList<string> skills,
        IReadOnlyList<string> examples) =>
        new()
        {
            Id = id,
            Name = name,
            Description = description,
            Parent = "design",
            Tags = tags,
            Capabilities = [],
            Skills = skills,
            Examples = examples
        };
}
