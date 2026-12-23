using System.Reflection;
using System.Text;
using AIO.Sdk.Skills;

namespace AioMcp.Plugins.ExperienceIntelligence.Skills;

/// <summary>
/// Single source of truth for the Experience Intelligence skills. Discovery metadata lives in code
/// and the detailed guidance is stored as embedded Markdown resources so each skill can be loaded
/// independently and progressively through AIO-MCP.
/// </summary>
internal sealed partial class ExperienceSkillCatalog
{
    private const string ContentResourcePrefix = "AioMcp.Plugins.ExperienceIntelligence.Skills.Content.";
    private const string ReferenceResourcePrefix = "AioMcp.Plugins.ExperienceIntelligence.Skills.References.";
    private const string SkillVersion = "1.0.0";

    private static readonly IReadOnlyDictionary<string, string> ReferenceTitles =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["documentation-sources"] = "Design Documentation Sources",
            ["accessibility-standards"] = "Accessibility Standards Reference",
            ["platform-guidelines"] = "Platform Guidelines and Design System References",
            ["design-glossary"] = "Design Glossary",
            ["ai-and-trust-guidelines"] = "AI-Native Interface and Trust Guidelines"
        };

    private static readonly IReadOnlyList<ExperienceSkillDefinition> Definitions =
    [
        Skill(
            "design-foundations",
            "Design Foundations",
            "Entry point for all design work: human-centred design process, research-before-design workflow, documentation discovery, core design principles, UX/UI/interaction/visual/accessibility/internationalisation coordination, design brief and evaluation quality gates. Load first before any specialist Experience Intelligence skill.",
            ["design", "design.foundations", "ux", "ui", "user-experience", "user-interface", "usability", "human-centred-design", "product-design"],
            [
                "Design a new settings screen for a desktop app",
                "Plan a design task and decide which design skills and documentation apply",
                "Review a UI design against usability, accessibility and platform conventions"
            ],
            [
                "Load this skill first for any design-related task; then load the specialist skills for the target platform and discipline.",
                "Follow the research-before-design workflow before producing layouts, colours or interactions.",
                "Record consulted documentation sources and explain significant design decisions."
            ],
            ["Design task or interface change is requested."],
            [],
            ["documentation-sources", "design-glossary"]),

        Skill(
            "web-design",
            "Web Design",
            "Designing modern websites and web applications: information architecture, navigation, landing/marketing pages, web app shells, headers/sidebars/footers, forms, tables/lists, search/filter, empty/loading/success/error states, progressive disclosure/enhancement, browser compatibility, keyboard/touch, responsive typography, dark/light themes and consistency across routes. Covers designing for different viewport sizes rather than shrinking a desktop interface.",
            ["design", "design.web", "web-design", "website", "web-app", "frontend", "responsive-design", "ux", "ui", "accessibility", "information-architecture"],
            [
                "Design a responsive company website and landing page",
                "Build a web application dashboard with navigation and filters",
                "Make a web form and table usable on mobile and keyboard"
            ],
            [
                "Design for real viewport sizes and input methods, not a shrunken desktop interface.",
                "Use semantic HTML and progressive enhancement; avoid hover-only, ambiguous or overflowing controls.",
                "Pair with responsive-design, accessibility, forms-and-data-entry and data-heavy-interfaces as needed."
            ],
            ["Target web platform/browser matrix and framework are known or can be inspected."],
            ["design-foundations", "visual-design", "interaction-design", "accessibility", "responsive-design"],
            ["documentation-sources", "accessibility-standards", "platform-guidelines"]),

        Skill(
            "desktop-design",
            "Desktop Application Design",
            "Desktop application UX and UI: native conventions, window management, menus/menu bars, toolbars, sidebars/inspectors, dialogs, context menus, tabs/documents, multi-window workflows, drag and drop, keyboard shortcuts, command palettes, docking panels, preferences, notifications, file pickers, undo/redo, autosave/recovery, long-running/background tasks, multi-monitor, high-DPI and native integration; workspace-oriented professional apps (IDEs, creative/engineering/data tools) with persistent workspaces, customisable layouts, property editors, hierarchical navigation, contextual actions and tool discovery.",
            ["design", "design.desktop", "desktop-design", "desktop-app", "native-app", "workspace", "professional-tools", "ide", "creative-tools", "ux", "ui", "keyboard", "windows", "macos"],
            [
                "Design a native desktop editor with panels and a command palette",
                "Plan menus, shortcuts, autosave and crash recovery for a desktop app",
                "Design a professional workspace with customisable panels and inspectors"
            ],
            [
                "Respect the target OS window, menu, shortcut, file-picker and notification conventions.",
                "Make keyboard access, undo/redo, autosave and long-running task feedback first-class.",
                "Load keyboard-interaction, responsive-design and data-heavy-interfaces for complex workspace apps."
            ],
            ["Target OS/platform and framework are known."],
            ["design-foundations", "interaction-design", "keyboard-interaction", "accessibility"],
            ["platform-guidelines", "design-glossary"]),

        Skill(
            "apple-design-philosophy",
            "Apple Design Philosophy",
            "Apple Human Interface Guidelines philosophy: clarity, deference, depth, consistency, direct manipulation, immediate feedback, respect for user attention, content-first design, familiarity and predictability, contextual simplicity, progressive disclosure, platform conventions, the three-click principle and simplicity without sacrificing capability across iOS, iPadOS, macOS, watchOS, tvOS and visionOS.",
            ["design", "design.mobile", "design.apple", "apple-design", "human-interface-guidelines", "hig", "ios", "ipados", "macos", "watchos", "tvos", "visionos", "ux", "ui"],
            [
                "Apply Apple HIG principles to an iOS app",
                "Evaluate a macOS design for clarity, deference and platform conventions",
                "Use progressive disclosure and the three-click heuristic without hiding capability"
            ],
            [
                "Consult the current HIG for the specific Apple platform before making component or navigation decisions.",
                "Apply principles behind Apple's approach rather than copying surface visuals.",
                "Combine with mobile-design or desktop-design and accessibility for implementation guidance."
            ],
            ["Apple platform target (iOS, iPadOS, macOS, watchOS, tvOS, visionOS) is known."],
            ["design-foundations", "accessibility"],
            ["platform-guidelines"]),

        Skill(
            "mobile-design",
            "Mobile Design",
            "Touch-first mobile UX/UI: thumb reachability, touch target sizing, gestures and alternatives, safe areas/notches/system insets, portrait/landscape, responsive navigation (bottom tabs, drawers, stacks), mobile forms and on-screen keyboards, input types/autofill, camera/sensor integration, haptics, notifications, offline/intermittent connectivity, battery/performance, permissions, interruptions/lifecycle, touch accessibility and iOS/Android conventions.",
            ["design", "design.mobile", "mobile-design", "mobile-app", "touch", "ios", "android", "tablet", "responsive", "ux", "ui", "accessibility"],
            [
                "Design a touch-friendly mobile onboarding and navigation flow",
                "Make a mobile form work with the on-screen keyboard and autofill",
                "Design offline and permission flows for a mobile app"
            ],
            [
                "Design for touch, limited space, movement and interruptions; do not shrink a desktop UI.",
                "Provide visible alternatives for gestures and keep targets comfortably sized and reachable.",
                "Follow platform-specific navigation, permission and accessibility conventions for iOS or Android."
            ],
            ["Mobile platform(s) and target device classes are known."],
            ["design-foundations", "interaction-design", "accessibility"],
            ["platform-guidelines", "accessibility-standards"]),

        Skill(
            "game-ui",
            "Game UI and UX Design",
            "Game UI/UX design: main and pause menus, settings, inventory, character/equipment, quests/missions, maps, dialogue, skill trees, progression, in-game notifications, multiplayer/lobby/matchmaking, results/score screens, tutorials/onboarding; controller, keyboard/mouse and touch navigation; cross-platform prompt consistency; diegetic/non-diegetic/spatial/meta interfaces; immersion, pacing, readability and game UX principles.",
            ["design", "design.games", "game-ui", "game-ux", "game-design", "games", "menus", "controller", "ux", "ui"],
            [
                "Design a game pause menu, settings and controller navigation",
                "Design an inventory and skill tree usable with controller and keyboard",
                "Plan onboarding and multiplayer lobby interfaces for a game"
            ],
            [
                "Account for immersion, player attention, input devices and rapidly changing game state.",
                "Use consistent navigation/focus, readable prompts and remappable controls across platforms.",
                "Load hud-design for in-game HUDs and accessibility for inclusive game options."
            ],
            ["Game genre, platforms, input devices and gameplay loop are known."],
            ["design-foundations", "visual-design", "interaction-design"],
            ["platform-guidelines", "accessibility-standards"]),

        Skill(
            "hud-design",
            "HUD Design",
            "Heads-Up Display (HUD) design for games: health/status, resource meters, ammunition/equipment, ability cooldowns, minimap/navigation, objectives, interaction prompts, damage/threat indicators, combat feedback, timers, notifications, player statistics, multiplayer status and contextual HUD; composition, safe zones, hierarchy, peripheral awareness, contrast over dynamic backgrounds, icon recognition, colour coding, motion, occlusion, display scaling and aspect ratios; diegetic, non-diegetic, spatial and meta approaches.",
            ["design", "design.games", "hud-design", "hud", "game-ui", "game-hud", "games", "visual-design", "ux"],
            [
                "Design a combat HUD for a first-person shooter",
                "Lay out health, ammo, abilities and minimap across resolutions and aspect ratios",
                "Choose diegetic vs non-diegetic indicators for an immersive game"
            ],
            [
                "Communicate important information at a glance without cluttering or occluding gameplay.",
                "Make HUD contrast robust over changing backgrounds and never rely on colour alone.",
                "Provide scale/opacity/visibility/accessibility options and test across aspect ratios."
            ],
            ["Game genre, camera/view, input context and critical gameplay information are known."],
            ["design-foundations", "game-ui", "visual-design", "interaction-design"],
            ["platform-guidelines", "accessibility-standards", "design-glossary"]),

        Skill(
            "visual-design",
            "Visual Design",
            "Visual design principles: hierarchy, alignment, proximity, repetition, contrast, balance, symmetry, visual weight, negative space, grids, spacing systems, rhythm, grouping, density, focal points, composition and consistency; typography scale/readability/fonts; iconography, symbols, illustrations, photography, background imagery, texture, cropping, aspect ratios, image optimisation and decorative vs functional imagery.",
            ["design", "design.visual", "visual-design", "layout", "composition", "spacing", "typography", "icons", "imagery", "ui", "visual-hierarchy"],
            [
                "Establish a typographic scale, spacing system and layout grid",
                "Review a page for visual hierarchy, alignment and spacing",
                "Choose icons and imagery that stay legible and purposeful"
            ],
            [
                "Use spacing scales, bounded type scales and semantic visual roles rather than arbitrary values.",
                "Make hierarchy serve comprehension and task completion, not decoration.",
                "Load colour-theory for palette/contrast decisions and design-systems for reusable tokens."
            ],
            ["Design direction, content and target platform are known."],
            ["design-foundations"],
            ["design-glossary"]),

        Skill(
            "colour-theory",
            "Colour Theory and Semantic Colour Systems",
            "Colour theory and semantic colour systems: primary/secondary/tertiary, complementary/analogous/triadic/split-complementary/monochromatic palettes, hue/saturation/brightness, value and luminance, harmony, perceptual differences, cultural limitations, colour psychology, WCAG contrast (text, large text, non-text, focus), colour blindness, semantic tokens and consistent meaning across light/dark/high-contrast themes.",
            ["design", "design.visual", "design.inclusion", "colour-theory", "color-theory", "palette", "contrast", "wcag", "design-tokens", "theming", "accessibility"],
            [
                "Build an accessible semantic colour palette for light and dark themes",
                "Check text, control and focus contrast and fix failures",
                "Define error/success/warning semantic colour tokens"
            ],
            [
                "Build palettes around deliberate colour relationships and semantic roles, not isolated hues.",
                "Calculate contrast; never rely on colour alone to convey status, errors or selection.",
                "Check palettes in context across themes, states and colour-vision-deficiency simulations."
            ],
            ["Brand constraints or existing palette, if any, are known."],
            ["design-foundations", "visual-design"],
            ["accessibility-standards", "design-glossary"]),

        Skill(
            "interaction-design",
            "Interaction Design",
            "Interaction design: affordances, signifiers, feedback, constraints, mapping, consistency, direct manipulation, recognition versus recall, discoverability, predictability, error prevention and recovery, undo/redo, confirmation flows, progressive disclosure, contextual actions, complete interaction states (loading, empty, success, failure), microinteractions, animations/transitions and assistive-technology communication.",
            ["design", "design.interaction", "interaction-design", "ixd", "ux", "usability", "microinteractions", "states", "feedback", "accessibility"],
            [
                "Specify complete states and error recovery for an interactive control",
                "Review a user flow for feedback, undo, loading and failure handling",
                "Make complex functionality discoverable through progressive disclosure"
            ],
            [
                "Design complete flows and states for every interactive element, not just the ideal screen.",
                "Prevent errors where possible; make recoverable actions undoable rather than over-confirming.",
                "Load motion-design, keyboard-interaction or accessibility for specialised concerns."
            ],
            ["The task flow and target input methods are known."],
            ["design-foundations"],
            ["design-glossary"]),

        Skill(
            "keyboard-interaction",
            "Keyboard Interaction and Shortcuts",
            "Keyboard-first interaction and shortcuts for desktop, web and professional apps: standard platform shortcuts (copy/cut/paste/undo/redo/select all/save/find/open/close/switch/escape/enter/space/tab), focus order, visible focus, skip links, modal focus trapping and restoration, roving tabindex, arrow-key navigation, command palettes, shortcut discoverability, conflicts, remapping and keyboard testing.",
            ["design", "design.desktop", "design.inclusion", "keyboard", "keyboard-shortcuts", "shortcuts", "command-palette", "focus", "accessibility", "desktop", "web"],
            [
                "Design keyboard shortcuts and a command palette for a professional app",
                "Audit tab order, focus visibility and modal focus handling",
                "Make every action keyboard-operable with discoverable shortcuts"
            ],
            [
                "Follow target platform shortcut conventions and avoid browser/OS/assistive-technology conflicts.",
                "Every shortcut needs a discoverable alternative route and every focus move must be visible and logical.",
                "Use command palettes only where they solve a real discoverability or efficiency problem."
            ],
            ["Target platform/input context and existing shortcuts are known."],
            ["design-foundations", "interaction-design"],
            ["accessibility-standards", "platform-guidelines"]),

        Skill(
            "accessibility",
            "Accessibility",
            "Accessibility as a fundamental design requirement: WCAG 2.2 POUR principles and AA success criteria, semantic structure, keyboard and focus, assistive technology (screen readers, magnification, voice control, switch access), reduced motion, high contrast, text scaling, platform accessibility (Apple, Android, Windows, games), error prevention and automated/manual accessibility verification.",
            ["design", "design.inclusion", "accessibility", "a11y", "wcag", "inclusive-design", "usability", "keyboard", "screen-reader", "assistive-technology"],
            [
                "Audit a new interface against WCAG 2.2 AA",
                "Plan keyboard and screen-reader verification for a feature",
                "Make a feature accessible on Apple, Android and Windows platforms"
            ],
            [
                "Treat accessibility as a requirement from the start, not a final polish step.",
                "Verify with automated checks, keyboard-only passes, screen-reader testing, contrast checks and scaling/reduced-motion tests.",
                "Apply WCAG 2.2 AA as the general web baseline unless requirements specify otherwise."
            ],
            ["Target platform and feature scope are known."],
            ["design-foundations"],
            ["accessibility-standards", "documentation-sources"]),

        Skill(
            "aria-and-semantic-html",
            "Semantic HTML and WAI-ARIA",
            "Semantic HTML and WAI-ARIA guidance: prefer native header/nav/main/aside/footer/section/article/button/a/form/label/fieldset/legend/headings; ARIA naming, description, visibility, state, value and relationship attributes (aria-label, aria-labelledby, aria-describedby, aria-hidden, aria-live, aria-atomic, aria-busy, aria-expanded, aria-controls, aria-current, aria-pressed, aria-selected, aria-checked, aria-disabled, aria-invalid, aria-required, aria-haspopup, aria-modal, aria-valuenow/min/max/text, aria-orientation, aria-roledescription); live regions, keyboard widget patterns, focus management and common ARIA mistakes.",
            ["design", "design.inclusion", "design.web", "aria", "wai-aria", "semantic-html", "html", "accessibility", "a11y", "web"],
            [
                "Choose semantic HTML and correct ARIA attributes for a custom web component",
                "Fix ARIA mistakes in a dialog, tabs, combobox or live status region",
                "Review accessible names, descriptions and state synchronisation on a web form"
            ],
            [
                "Use native semantic HTML first; add ARIA only to fill real semantic gaps and never as decoration.",
                "Keep ARIA states synchronised with actual UI state and verify name/role/value for every control.",
                "Pair with APG keyboard patterns and test with the accessibility tree and screen readers."
            ],
            ["Web interface and target markup/framework are known."],
            ["design-foundations", "accessibility"],
            ["accessibility-standards", "documentation-sources"]),

        Skill(
            "internationalisation",
            "Internationalisation and Localisation",
            "Internationalisation and localisation as architecture and design: Unicode/UTF-8, BCP 47 locale identifiers, externalised translation resources, ICU pluralisation and gender, locale-aware date/time/number/currency/unit formatting via Intl/ICU, time zones and calendars, first day of week, right-to-left and bidirectional text, logical CSS properties (margin/padding/inset-inline-start/end), text expansion, font coverage, cultural conventions, locale-aware sorting/search, address/phone validation and i18n testing.",
            ["design", "design.inclusion", "internationalisation", "internationalization", "i18n", "localization", "l10n", "rtl", "locale", "global", "accessibility"],
            [
                "Plan internationalisation for a multilingual web application",
                "Make a form, layout and date display work for RTL and multiple locales",
                "Replace hard-coded formatted values with locale-aware formatting APIs"
            ],
            [
                "Externalise strings and use locale-aware APIs from the beginning, not after implementation.",
                "Never assume LTR, similar string length, fixed dates/numbers or one language equals one locale.",
                "Design flexible layouts and test with actual translations, pseudo-localisation and RTL."
            ],
            ["Target languages/locales and script direction are known or can be scoped."],
            ["design-foundations"],
            ["documentation-sources", "design-glossary"]),

        Skill(
            "responsive-design",
            "Responsive and Adaptive Design",
            "Responsive and adaptive interface design: content-driven breakpoints, fluid layouts, CSS Grid/Flexbox, container queries, responsive typography, flexible grids, adaptive navigation, content prioritisation, orientation changes, high-DPI displays, window resizing, dynamic content, device capabilities, input modality, zoom/text scaling and accessibility preferences; responds to available space rather than device labels.",
            ["design", "design.web", "design.mobile", "responsive-design", "responsive", "adaptive", "breakpoints", "container-queries", "layout", "accessibility"],
            [
                "Make a layout adapt from a 320px phone to an ultrawide monitor",
                "Use container queries so a reusable component works in sidebars and dialogs",
                "Test a desktop app window resized narrow and a mobile app on a tablet"
            ],
            [
                "Derive breakpoints from content and layout needs, not device names.",
                "Preserve usability, hierarchy and task completion at every size and orientation.",
                "Test zoom, text scaling, long translations, touch/keyboard input and dynamic content."
            ],
            ["Layout content and target platforms/input methods are known."],
            ["design-foundations", "visual-design"],
            ["design-glossary", "platform-guidelines"]),

        Skill(
            "design-systems",
            "Design Systems and Component Consistency",
            "Design systems and reusable component architecture: design tokens for colour, typography, spacing, elevation/shadows, border radii and motion; component libraries, variants, states, theming and dark/light modes, brand consistency, component documentation, visual regression testing, interaction patterns, inspecting and reusing existing systems and avoiding competing visual languages.",
            ["design", "design.visual", "design-systems", "design-tokens", "component-library", "components", "theming", "brand-consistency", "patterns", "ui"],
            [
                "Create design tokens and a component API for a product UI",
                "Audit a feature for consistency with the existing design system",
                "Plan theming, documentation and visual regression for a component library"
            ],
            [
                "Inspect and reuse the existing tokens/components before creating new ones.",
                "Define semantic tokens and component variants/states with accessibility and responsive behaviour built in.",
                "A design system should improve consistency without forcing unsuitable abstractions."
            ],
            ["Existing design system/component library, if any, has been inspected."],
            ["design-foundations", "visual-design"],
            ["design-glossary", "platform-guidelines"]),

        Skill(
            "ux-research",
            "UX Research and Usability",
            "UX research and usability evaluation: evidence discipline and hypotheses, personas, user journeys, user stories, task analysis, user flows, information architecture, mental models, cognitive load, recognition vs recall, Hick's Law, Fitts's Law, Gestalt principles, Nielsen's usability heuristics, accessibility needs, error prevention, onboarding, feedback, usability testing, A/B testing, heuristic evaluation, task completion, learnability, efficiency and satisfaction.",
            ["design", "design.research", "ux-research", "usability", "user-research", "usability-testing", "heuristics", "evaluation", "personas", "user-journey"],
            [
                "Plan a usability test and task-based evaluation for a new flow",
                "Create evidence-based personas and a user journey map",
                "Evaluate an interface with Nielsen's heuristics and accessibility needs"
            ],
            [
                "Distinguish evidence from assumptions; label design reasoning as hypotheses when user data is unavailable.",
                "Tie recommendations to observed data and prioritise by user impact.",
                "Do not invent research findings or present developer intuition as proven usability."
            ],
            ["Product goals and target users or research data are available."],
            ["design-foundations"],
            ["documentation-sources", "design-glossary"]),

        Skill(
            "motion-design",
            "Motion, Animation and Microinteractions",
            "Motion, animation and microinteractions: purposeful transitions, timing and easing, motion hierarchy, state transitions, feedback animations, loading animations and skeleton screens, page/element/gesture transitions, spatial continuity, reduced-motion preferences, accessibility and animation performance (transform/opacity, compositor, frame rate).",
            ["design", "design.visual", "design.interaction", "motion-design", "animation", "microinteractions", "transitions", "reduced-motion", "accessibility", "performance"],
            [
                "Define timings and easing for page, dialog and button interactions",
                "Make loading states and skeletons that reduce perceived wait without layout shift",
                "Respect reduced-motion preferences while keeping clear feedback"
            ],
            [
                "Every animation must explain a relationship/state or provide feedback; never delay task completion.",
                "Respect reduced-motion settings and avoid flashing, large motion and photosensitive patterns.",
                "Animate compositor-friendly properties and test performance on low-end devices."
            ],
            ["Platform/framework and the transitions or feedback being designed are known."],
            ["design-foundations", "interaction-design"],
            ["accessibility-standards"]),

        Skill(
            "forms-and-data-entry",
            "Forms, Validation and Data Entry",
            "Forms, validation and data entry UX: visible labels, helper text, placeholders misuse, required/optional fields, input types and autofill, field grouping, validation timing, inline validation, plain-language error messages, error summaries, accessible errors, select/searchable selectors, date/time inputs, passwords/password managers, file uploads, multi-step forms, large data-entry workflows, preserving data, keyboard and mobile input ergonomics.",
            ["design", "design.web", "design.mobile", "forms", "data-entry", "validation", "ux", "accessibility", "mobile-input"],
            [
                "Design a multi-step checkout or registration form with accessible validation",
                "Fix validation timing, error messages and data preservation on a form",
                "Make a form efficient on mobile and keyboard with autofill and correct input types"
            ],
            [
                "Use visible persistent labels; placeholders never replace labels.",
                "Validate at helpful times, preserve entered data on failure and write actionable errors.",
                "Load accessibility and mobile-design for assistive-technology and input ergonomics."
            ],
            ["Fields, user goals and platform are known."],
            ["design-foundations", "interaction-design", "accessibility"],
            ["accessibility-standards", "design-glossary"]),

        Skill(
            "data-heavy-interfaces",
            "Data-Heavy and Professional Interfaces",
            "Data-heavy and professional interfaces: dashboards, analytics, IDEs, engineering tools, data editors, monitoring, admin/configuration panels and creative apps; density vs readability, tables and virtualised lists, sorting/filtering/search, grouping, hierarchical data, detail panels, master-detail, drill-down, charts/visualisations, data comparison, selection models, bulk actions, context menus, persistent filters, empty/error/loading states and performance.",
            ["design", "design.desktop", "design.web", "data-heavy", "dashboard", "analytics", "tables", "data-visualization", "professional-tools", "monitoring", "ux", "accessibility"],
            [
                "Design a dense data table with selection, bulk actions and a detail panel",
                "Design an analytics dashboard with filters, charts and drill-down",
                "Review a monitoring interface for density, readability and performance"
            ],
            [
                "Balance information density against readability; do not over-simplify for expert users.",
                "Make selection, filters, sorting, bulk actions and empty/error states explicit and robust.",
                "Ensure large datasets perform well and remain accessible by keyboard and screen reader."
            ],
            ["Data types, primary decisions users make and platform are known."],
            ["design-foundations", "visual-design", "interaction-design", "accessibility"],
            ["accessibility-standards", "design-glossary", "platform-guidelines"])
    ];

    internal static IReadOnlyList<SkillDescriptor> DescribeAll()
    {
        var assembly = typeof(ExperienceSkillCatalog).Assembly;
        return AllDefinitions.Select(definition => Describe(definition, assembly)).ToList();
    }

    internal static SkillDescriptor Describe(string id)
    {
        var definition = AllDefinitions.FirstOrDefault(item =>
            string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase));
        if (definition is null)
        {
            throw new KeyNotFoundException($"Unknown Experience Intelligence skill '{id}'.");
        }

        return Describe(definition, typeof(ExperienceSkillCatalog).Assembly);
    }

    internal static IReadOnlyList<string> SkillIds => AllDefinitions.Select(definition => definition.Id).ToList();

    private static SkillDescriptor Describe(ExperienceSkillDefinition definition, Assembly assembly)
    {
        return new SkillDescriptor
        {
            Id = definition.Id,
            Name = definition.Name,
            Description = definition.Description,
            Instructions = ReadResource(assembly, ContentResourcePrefix + definition.Id + ".md"),
            Version = SkillVersion,
            Prerequisites = definition.Prerequisites,
            RequiredCapabilities = [],
            RecommendedCapabilities = [],
            Categories = definition.Categories,
            FileTypes = [],
            Examples = definition.Examples,
            WorkflowGuidance = definition.WorkflowGuidance,
            Dependencies = definition.Dependencies,
            References = definition.ReferenceDocuments
                .Select(name => CreateReference(assembly, name))
                .ToList()
        };
    }

    private static string ReadResource(Assembly assembly, string resourceName)
    {
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded Experience Intelligence resource '{resourceName}' was not found.");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd().Trim();
    }

    private static ExperienceSkillDefinition Skill(
        string id,
        string name,
        string description,
        IReadOnlyList<string> categories,
        IReadOnlyList<string> examples,
        IReadOnlyList<string> workflowGuidance,
        IReadOnlyList<string> prerequisites,
        IReadOnlyList<string> dependencies,
        IReadOnlyList<string> referenceDocuments) =>
        new(id, name, description, categories, examples, workflowGuidance, prerequisites, dependencies, referenceDocuments);
}

/// <summary>Metadata for one embedded Experience Intelligence skill.</summary>
internal sealed record ExperienceSkillDefinition(
    string Id,
    string Name,
    string Description,
    IReadOnlyList<string> Categories,
    IReadOnlyList<string> Examples,
    IReadOnlyList<string> WorkflowGuidance,
    IReadOnlyList<string> Prerequisites,
    IReadOnlyList<string> Dependencies,
    IReadOnlyList<string> ReferenceDocuments);
