using System.Reflection;
using AIO.Sdk.Skills;

namespace AioMcp.Plugins.ExperienceIntelligence.Skills;

/// <summary>
/// Additive catalog extension: AI-native, content, information architecture, data visualisation,
/// validation, trust and pattern/anti-pattern knowledge. Kept in a separate partial file so the
/// original catalog remains unchanged apart from wiring to this additive set.
/// </summary>
internal sealed partial class ExperienceSkillCatalog
{
    private const string PatternResourcePrefix = "AioMcp.Plugins.ExperienceIntelligence.Skills.Patterns.";
    private const string AntiPatternResourcePrefix = "AioMcp.Plugins.ExperienceIntelligence.Skills.AntiPatterns.";

    private static readonly IReadOnlyDictionary<string, string> PatternTitles =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["accessible-modal-dialog"] = "Pattern: Accessible Modal Dialog",
            ["command-palette"] = "Pattern: Command Palette",
            ["clarifying-question-card"] = "Pattern: Clarifying Question Card",
            ["agent-action-preview-and-approval"] = "Pattern: Agent Action Preview and Approval",
            ["generated-review-form"] = "Pattern: Generated Review Form",
            ["undo-with-recovery-window"] = "Pattern: Undo with Recovery Window",
            ["inline-validation-with-error-summary"] = "Pattern: Inline Validation with Error Summary",
            ["empty-state-with-next-action"] = "Pattern: Empty State with Next Action",
            ["master-detail-inspector"] = "Pattern: Master-Detail Inspector",
            ["accessible-data-table"] = "Pattern: Accessible Data Table"
        };

    private static readonly IReadOnlyDictionary<string, string> AntiPatternTitles =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["clickable-div-for-button"] = "Anti-pattern: Clickable div/span for a Button or Link",
            ["placeholder-as-label"] = "Anti-pattern: Placeholder as Label",
            ["color-only-status"] = "Anti-pattern: Colour-Only Status",
            ["hover-only-controls"] = "Anti-pattern: Hover-Only Controls",
            ["confirmation-overload"] = "Anti-pattern: Confirmation Overload",
            ["silent-agent-action"] = "Anti-pattern: Silent Agent Action",
            ["chatbot-navigation-mirror"] = "Anti-pattern: Chatbot Navigation Mirror",
            ["spinner-without-progress-or-failure"] = "Anti-pattern: Spinner Without Progress or Failure",
            ["modal-for-everything"] = "Anti-pattern: Modal for Everything",
            ["misleading-chart-axis"] = "Anti-pattern: Misleading Chart Axis or Encoding"
        };

    private static readonly IReadOnlyList<ExperienceSkillDefinition> AdditionalDefinitions =
    [
        Skill(
            "ai-native-interface-design",
            "AI-Native and Agentic Interface Design",
            "Designing interfaces around AI agents, LLMs and intent-driven interaction: conversational vs traditional navigation, intent-based interaction, dynamic and context-generated interfaces, generated forms and workflows, presenting multiple possible actions, clarification without overwhelming, showing agent intent before execution, progress and intermediate results, human approval and confirmation, permission boundaries, undo/rollback/recovery, explaining actions, communicating uncertainty, preventing accidental actions, context across interactions and switching between conversational and graphical interaction. An AI interface should expose the information and controls necessary for the current task, not reproduce the entire application's navigation.",
            ["design", "design.ai", "ai-native", "agentic-ux", "ai-interface", "conversational-ui", "intent-based", "generated-ui", "ai-agent", "trust", "llm", "ux", "ui"],
            [
                "Design an agent that configures a complex product through conversation and a small generated review form",
                "Design plan preview, approval, progress and rollback for an AI agent performing actions",
                "Decide between a dashboard, command palette, generated form, conversation or direct agent execution"
            ],
            [
                "Expose only the information and controls needed for the current task; never mirror the entire application navigation in an AI interface.",
                "Choose the modality deliberately and show intent/plan before consequential execution; ask only for information that affects outcome or risk.",
                "Design permission boundaries, confirmation, undo/rollback, progress, uncertainty and explainability as part of the flow."
            ],
            ["An AI/LLM/agent behavior or AI-native interface is being designed or reviewed."],
            ["design-foundations", "interaction-design", "content-design", "trust-and-consent-design"],
            ["ai-and-trust-guidelines", "accessibility-standards", "design-glossary"]),

        Skill(
            "content-design",
            "Content Design and Microcopy",
            "UX writing and interface content as interaction design: microcopy, action-oriented button labels, navigation terminology, error and validation messages, empty-state messaging, onboarding instructions, tooltips, confirmation dialogs, notification wording, tone and consistency, plain language, technical vs non-technical audiences and translation-friendly writing.",
            ["design", "design.content", "content-design", "ux-writing", "microcopy", "copywriting", "content-strategy", "plain-language", "tone-of-voice", "ux", "ui"],
            [
                "Rewrite button labels, navigation terms and error messages for clarity",
                "Write empty states, onboarding instructions, confirmations and notifications that guide users",
                "Create a consistent plain-language voice and terminology for a product"
            ],
            [
                "Treat interface copy as part of interaction design; specific action labels beat vague ones such as Continue or OK.",
                "Errors should state what went wrong, why and what to do next; empty states should explain and offer the next action.",
                "Write plain, translation-friendly text with consistent terminology and tone matched to the situation."
            ],
            ["Interface copy, labels, messages or terminology need to be written or reviewed."],
            ["design-foundations", "interaction-design", "accessibility"],
            ["ai-and-trust-guidelines", "documentation-sources", "design-glossary"]),

        Skill(
            "information-architecture",
            "Information Architecture and Navigation",
            "Organising content and functionality around user mental models: hierarchical organisation, navigation models, taxonomies, categorisation, naming conventions, content relationships, findability, information scent, progressive disclosure, search-based navigation, breadcrumbs, contextual navigation, navigation depth and complex application navigation. Includes card sorting and tree testing.",
            ["design", "design.content", "information-architecture", "ia", "navigation", "taxonomy", "categorisation", "findability", "search-navigation", "content-strategy", "ux"],
            [
                "Organise a complex application's navigation around user goals instead of internal modules",
                "Define taxonomy, naming and navigation models for a content-heavy site or app",
                "Evaluate findability with card sorting and tree testing"
            ],
            [
                "Organise functionality around the user's mental model and task language, not the application's internal architecture.",
                "Use clear, consistent labels with strong information scent; reduce depth and provide breadcrumbs/search/contextual routes where needed.",
                "Validate structure with card sorting, tree testing, search logs and usability observation."
            ],
            ["Content, features or navigation structure need organising or evaluation."],
            ["design-foundations", "ux-research"],
            ["ai-and-trust-guidelines", "documentation-sources", "design-glossary"]),

        Skill(
            "data-visualisation",
            "Data Visualisation",
            "Choosing and designing charts from the question being answered: bar, line, scatter, area, histogram, heatmap, treemap, network, geospatial and statistical visualisations; visual encoding, axis/scale selection, colour mapping, legends, tooltips, interactive exploration, missing data, avoiding misleading charts, accessibility of charts and high-density information presentation.",
            ["design", "design.data", "data-visualisation", "data-visualization", "charts", "graphs", "charts-and-graphs", "dataviz", "visual-encoding", "dashboards", "analytics"],
            [
                "Choose the right chart for a time series, category comparison or distribution",
                "Design an accessible dashboard chart with axes, colour mapping, tooltips and a data table",
                "Fix a misleading truncated axis, misleading colour scale or unreadable chart"
            ],
            [
                "Start from the question and data relationship; choose the chart type/encoding that answers it accurately.",
                "Use honest axes/scales, accessible colour mappings and direct labels; never rely on colour or hover alone.",
                "Provide accessible summaries/tables, keyboard exploration and alternatives for missing data and uncertainty."
            ],
            ["A chart, dashboard or data visualisation needs design or review."],
            ["design-foundations", "visual-design", "colour-theory", "accessibility"],
            ["ai-and-trust-guidelines", "accessibility-standards", "design-glossary"]),

        Skill(
            "design-validation",
            "Design Validation and Visual Verification",
            "Practical design verification workflow: design, implement, render, inspect, correct, verify again. Screenshot-based comparison and visual regression testing, layout consistency, responsive breakpoint testing, cross-browser and cross-platform rendering, component state coverage, interaction testing, accessibility testing, typography verification, design token consistency, detecting layout shifts, comparing implementation to design specifications, and inspecting the actual rendered result rather than code alone.",
            ["design", "design.validation", "design-validation", "visual-regression", "screenshot-testing", "qa", "verification", "testing", "responsive-testing", "accessibility-testing", "design-tokens"],
            [
                "Set up visual regression and screenshot review for a component library or web app",
                "Verify responsive breakpoints, states, typography and tokens in the rendered UI",
                "Run a design QA pass before release and fix discrepancies against the spec"
            ],
            [
                "Inspect the actual rendered interface across browsers/platforms, viewports, themes, locales and states; code inspection is not verification.",
                "Combine screenshot diffs with interaction, accessibility, typography, token and layout-shift checks.",
                "Record discrepancies with evidence, fix root causes, then re-render and verify again."
            ],
            ["An implemented UI needs visual, responsive, interaction or accessibility verification."],
            ["design-foundations", "accessibility", "responsive-design"],
            ["ai-and-trust-guidelines", "accessibility-standards", "documentation-sources", "platform-guidelines"]),

        Skill(
            "trust-and-consent-design",
            "Trust, Privacy and Consent Design",
            "Designing transparent, user-controlled permissions and consequential actions: permission requests, sensitive information, destructive actions, confirmation design, reversibility, data deletion, financial transactions, external communications, transparency, privacy indicators, security-related UX, consent and dark-pattern avoidance, especially for generated and agentic interfaces.",
            ["design", "design.ai", "design.inclusion", "trust", "consent", "privacy", "security-ux", "permissions", "destructive-actions", "confirmation", "dark-patterns", "accessibility"],
            [
                "Design permission requests, consent flows and privacy indicators for an app",
                "Review destructive action confirmations, undo and financial transaction safeguards",
                "Make agentic actions transparent, approved, auditable and recoverable"
            ],
            [
                "Make clear what the application is doing, what data/permissions it uses and what consequences follow.",
                "Request minimal permissions just-in-time, use risk-proportional confirmation and provide undo/rollback where possible.",
                "Avoid dark patterns; ensure consent is informed, revocable and accessible."
            ],
            ["Permissions, privacy, consent, destructive actions or sensitive transactions are being designed."],
            ["design-foundations", "interaction-design", "accessibility"],
            ["ai-and-trust-guidelines", "accessibility-standards", "design-glossary"]),

        Skill(
            "design-patterns",
            "Design Patterns Library",
            "Reusable established solutions to recurring interface problems: accessible modal dialog, command palette, clarifying question card, agent action preview and approval, generated review form, undo with recovery window, inline validation with error summary, empty state with next action, master-detail inspector and accessible data table. Explains when to use each pattern and how to adapt and validate it.",
            ["design", "design.patterns", "design-patterns", "patterns", "ui-patterns", "reusable-patterns", "components", "interaction-patterns", "ux", "ui"],
            [
                "Find an established pattern for a modal, command palette, generated review form or empty state",
                "Choose between confirmation, undo and preview patterns for a risky action",
                "Review whether an existing component follows a pattern's accessibility and behaviour requirements"
            ],
            [
                "Reuse the project's existing components and design system before introducing a new pattern.",
                "Match pattern to context and platform conventions; adapt content/tokens rather than copying markup or styling.",
                "Verify the pattern's full keyboard, screen-reader, responsive and edge-state behaviour."
            ],
            ["A recurring interface problem needs an established solution or pattern review."],
            ["design-foundations", "interaction-design", "accessibility"],
            [
                "pattern:accessible-modal-dialog",
                "pattern:command-palette",
                "pattern:clarifying-question-card",
                "pattern:agent-action-preview-and-approval",
                "pattern:generated-review-form",
                "pattern:undo-with-recovery-window",
                "pattern:inline-validation-with-error-summary",
                "pattern:empty-state-with-next-action",
                "pattern:master-detail-inspector",
                "pattern:accessible-data-table",
                "design-glossary"
            ]),

        Skill(
            "design-anti-patterns",
            "Design Anti-Patterns",
            "Common design mistakes, why they are harmful and what to do instead: clickable div/span instead of button or link, placeholder as label, colour-only status, hover-only controls, confirmation overload, silent agent action, chatbot navigation mirror, spinner without progress or failure, modal for everything and misleading chart axis/encoding. Includes detection guidance and replacement patterns for design review.",
            ["design", "design.patterns", "design-anti-patterns", "anti-patterns", "antipatterns", "review", "audit", "accessibility-defects", "usability-defects", "dark-patterns"],
            [
                "Review an interface for common usability, accessibility and AI-native anti-patterns",
                "Diagnose why a form, modal, table, agent flow or chart is failing users",
                "Replace a flawed pattern with the established alternative"
            ],
            [
                "Confirm the problem in the rendered UI, accessibility tree and real input methods before concluding.",
                "Explain the mechanism of harm and replace it with the related pattern or platform convention.",
                "Use alongside design-validation and domain skills; anti-patterns are diagnostic lenses, not a substitute for evidence."
            ],
            ["An interface is being reviewed for common design defects."],
            ["design-foundations", "accessibility"],
            [
                "antipattern:clickable-div-for-button",
                "antipattern:placeholder-as-label",
                "antipattern:color-only-status",
                "antipattern:hover-only-controls",
                "antipattern:confirmation-overload",
                "antipattern:silent-agent-action",
                "antipattern:chatbot-navigation-mirror",
                "antipattern:spinner-without-progress-or-failure",
                "antipattern:modal-for-everything",
                "antipattern:misleading-chart-axis",
                "design-glossary"
            ])
    ];

    private static IReadOnlyList<ExperienceSkillDefinition> AllDefinitions =>
        Definitions.Concat(AdditionalDefinitions).ToList();

    private static SkillReference CreateReference(Assembly assembly, string name)
    {
        string title = name;
        string content;

        if (name.StartsWith("pattern:", StringComparison.OrdinalIgnoreCase))
        {
            var id = name["pattern:".Length..];
            title = PatternTitles.TryGetValue(id, out var patternTitle) ? patternTitle : id;
            content = ReadResource(assembly, PatternResourcePrefix + id + ".md");
        }
        else if (name.StartsWith("antipattern:", StringComparison.OrdinalIgnoreCase))
        {
            var id = name["antipattern:".Length..];
            title = AntiPatternTitles.TryGetValue(id, out var antiPatternTitle) ? antiPatternTitle : id;
            content = ReadResource(assembly, AntiPatternResourcePrefix + id + ".md");
        }
        else
        {
            title = ReferenceTitles.TryGetValue(name, out var referenceTitle) ? referenceTitle : name;
            content = ReadResource(assembly, ReferenceResourcePrefix + name + ".md");
        }

        return new SkillReference
        {
            Title = title,
            Content = content
        };
    }
}
