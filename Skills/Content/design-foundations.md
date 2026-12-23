# Design Foundations

Entry point for all meaningful design work. Load this skill whenever a task involves designing or changing a user interface, user experience, interaction flow, visual system, game UI, HUD or any design-related decision.

## Purpose

Design is not an aesthetic exercise. Design must account for:

- the people who use the software,
- the environment and constraints in which it is used,
- the tasks they need to complete,
- the platform and technology on which it runs.

This skill supplies the shared process, definitions and quality bar that every specialist Experience Intelligence skill builds on. Specialist skills refine a discipline; they do not replace this process.

## Design disciplines at a glance

| Discipline | Question it answers |
|---|---|
| User experience (UX) | Can people accomplish their goals efficiently, safely and with confidence? |
| User interface (UI) | Which surfaces, controls and content are presented, and how are they organised? |
| Interaction design | How does the interface behave over time: states, feedback, errors, recovery, input? |
| Visual design | How do hierarchy, typography, colour, layout, spacing and imagery communicate meaning? |
| Accessibility | Can people with disabilities perceive, operate, understand and use the complete experience? |
| Internationalisation | Does the design work for different languages, regions, scripts and cultural conventions? |
| Responsive design | Does the layout adapt to real space, input modality and environment changes? |
| Design systems | Is the visual and behavioural language reusable, consistent and documented? |
| UX research | What do we actually know about users, tasks and usability, and how do we test it? |
| Motion design | Does movement communicate relationships, state and feedback without delay or harm? |

## Mandatory research-before-design workflow

Scale the effort to the task. A small settings dialog needs a few checks; a new product surface needs deeper research.

1. **Identify the target platform and application type** (web site, web app, native desktop, iOS, Android, game, console/PC HUD, embedded, etc.).
2. **Identify the intended audience and likely experience level** (novice, occasional, daily professional, expert, player under time pressure).
3. **Understand the primary tasks** the interface must support, their frequency and cost of failure.
4. **Identify the relevant design disciplines** for this task.
5. **Load the appropriate Experience Intelligence skills** (always start with this skill; add specialists as needed).
6. **Discover and retrieve authoritative documentation** for the platform, standards and controls involved.
7. **Identify platform conventions and technical constraints** (framework, rendering, input devices, OS capabilities).
8. **Establish accessibility, usability and internationalisation requirements** before layout or styling begins.
9. **Form a design direction and justify significant decisions** (structure, interaction model, visual language).
10. **Proceed with design and implementation, then validate** against usability, not personal taste.

Never rely exclusively on pretrained knowledge for platform-specific guidelines, accessibility requirements or evolving standards. Prefer primary sources:

- W3C, WAI, WCAG, WAI-ARIA Authoring Practices, W3C Internationalization, MDN, WHATWG HTML.
- Apple Human Interface Guidelines, Apple accessibility and platform guidance.
- Microsoft Fluent Design System, WinUI/Windows app design and accessibility guidance.
- Material Design, Android design and accessibility guidance.
- Platform holder and game accessibility guidelines for games.

Record documentation sources with URL, version/publication date where relevant, and the design decision each source supports. Do not fetch everything by default: retrieve progressively for the current decision, and verify version-sensitive standards before relying on them.

## Skill routing

| Task | Start with |
|---|---|
| Website, landing page or web app | design-foundations, web-design, visual-design, accessibility, responsive-design |
| Responsive behaviour, container/breakpoint issues | responsive-design |
| Desktop application | design-foundations, desktop-design, interaction-design, keyboard-interaction, accessibility |
| iOS/iPadOS/macOS app | design-foundations, apple-design-philosophy, mobile-design (touch) or desktop-design (Mac), accessibility |
| Android app | design-foundations, mobile-design, visual-design, accessibility |
| Any mobile or touch experience | mobile-design |
| Game menu, settings, inventory, quests | design-foundations, game-ui, visual-design, interaction-design |
| Game HUD | design-foundations, game-ui, hud-design, visual-design |
| Palette, semantic colour, contrast | colour-theory |
| Typography, layout, spacing, iconography | visual-design |
| Accessibility conformance | accessibility, aria-and-semantic-html when web |
| Keyboard shortcuts, command palette | keyboard-interaction |
| Multilingual / RTL / locale formatting | internationalisation |
| Design tokens, component library | design-systems |
| Personas, flows, usability testing | ux-research |
| Animation and transitions | motion-design |
| Forms and validation | forms-and-data-entry |
| Dashboards, tables, analytics, IDEs | data-heavy-interfaces |

These are recommendations, not rigid dependency rules. Load any additional skill the task requires. Dependencies declared by skills are loaded automatically when using AIO-MCP `load_skill`.

## Core design principles

1. Understand the user's goal and task before designing any surface.
2. Research the platform, its conventions and relevant standards.
3. Prefer established, proven patterns unless evidence supports a different choice.
4. Do not blindly copy a trend or another application's appearance.
5. Visual novelty is not good design; usability is the measure.
6. Never trade accessibility or usability for aesthetics.
7. Add complexity only when it provides a meaningful benefit.
8. Respect the existing project design system, component library and conventions.
9. Prefer reusable components and consistent patterns over one-off inventions.
10. Design internationalisation in from the beginning, not after launch.
11. Design complete interaction states, not just the ideal presentation.
12. Use recognition over recall; expose what users need when they need it.
13. Prevent errors where possible; make errors recoverable and reversible where possible.
14. Explain significant design decisions, especially trade-offs and departures from convention.
15. Distinguish established standards from subjective recommendation or hypothesis.
16. Adapt to the audience and context; validate instead of assuming correctness.

## Baseline quality bar

Every interface should deliberately address:

- **Accessibility:** semantic structure, keyboard operation, visible focus, contrast, accessible names/roles/states, error identification, reduced-motion support, target sizing. Treat WCAG 2.2 AA as the practical baseline for general web work unless project or legal requirements say otherwise.
- **Internationalisation:** externalised strings, locale-aware formatting, room for text expansion, right-to-left capability where relevant, logical layout properties.
- **Responsiveness:** real available space and input modality, not device-name assumptions; window resizing and orientation changes included.
- **States:** default, hover/focus/pressed/selected/disabled, loading, empty, partial, error, success, offline where relevant.
- **Platform conventions:** native controls and shortcuts where expected; do not build a website dressed as a desktop app or vice versa without a reason.
- **Evaluability:** every design claim should be checkable by inspection, automated check, manual keyboard/screen-reader test, or user testing.

## Interaction-effort heuristic

Prefer paths that let users reach common goals with minimal meaningful interactions. As a practical heuristic, important functionality should be discoverable and reachable within roughly three meaningful interactions from an appropriate starting point (the "three-click" heuristic). This is not an absolute rule: never sacrifice clarity, security, logical information architecture or error prevention merely to reduce click counts. Reduce effort by improving discoverability, sensible defaults, contextual actions, command search and remembering preferences, not by hiding or overloading controls.

## Design brief before building

For non-trivial work, write down concise design reasoning:

- **Goal and success criteria** for the interface.
- **Users and context** (audience, experience level, environment, device).
- **Primary tasks and flows** with entry points and completion states.
- **Platform and constraints** (framework, capabilities, performance, input devices).
- **Direction:** navigation model, layout approach, visual approach, accessibility and i18n plan.
- **Justification:** why this direction fits the task; which established conventions or standards support it.
- **Open assumptions:** state them as hypotheses, not user-research findings.

## Evaluation and verification before calling work complete

Design work must have an explicit evaluation process. Before declaring an interface complete, review it against all of the following and fix weaknesses:

### Usability
- Can the intended user understand the interface and what to do next?
- Are primary actions discoverable at the moment they are needed?
- Are common tasks unnecessarily complicated or requiring avoidable memory?
- Is navigation logical, and can users tell where they are and how to go back?
- Is feedback clear for actions, loading, success and failure?

### Visual design
- Is there a coherent visual hierarchy?
- Are colours used consistently and semantically?
- Is typography readable at supported sizes and densities?
- Is spacing consistent and based on a scale?
- Is the layout balanced without decorative clutter competing with tasks?
- Do decorative elements and motion serve a purpose?

### Accessibility
- Are semantic elements used correctly and headings/landmarks logical?
- Is the complete experience keyboard-operable, with visible focus and no traps?
- Are accessible names, roles, states and descriptions meaningful and synchronised?
- Do text, non-text controls, focus indicators and status indicators meet contrast requirements?
- Are dynamic changes communicated to assistive technology, and are reduced-motion/zoom/text-scaling preferences supported?
- Have automated checks, keyboard-only passes and (where possible) screen-reader tests been performed?

### Internationalisation
- Can translated content expand or contract without breaking layouts?
- Are dates, times, numbers, currencies, units, sorting and search locale-aware?
- Does the layout support right-to-left/bidirectional text where required?
- Are all user-facing strings externalised and testable with pseudo-localisation/real translations?

### Platform conventions
- Does the interface respect the target platform's window, menu, navigation, input and permission conventions?
- Are common keyboard shortcuts and touch/controller patterns consistent with platform expectations?
- Are native controls and system capabilities used appropriately?

### Responsiveness
- Does the interface adapt to different viewport/window sizes, orientation, split-screen and high-DPI?
- Does content remain readable and operable at 200% zoom/text scaling and with long translations?
- Are pointer, touch and keyboard interactions all appropriate for the context?

### Performance
- Are animations performant and compositor-friendly, with reduced-motion alternatives?
- Are large lists, tables, datasets and media handled efficiently without blocking interactions?
- Does the interface avoid unnecessary re-rendering, layout shift and unnecessary loading work?

Record any remaining known limitations or unverified assumptions rather than claiming completeness without evidence.

## Authoritative sources

- W3C WAI accessibility resources: https://www.w3.org/WAI/
- WCAG 2.2: https://www.w3.org/TR/WCAG22/ and Quick Reference: https://www.w3.org/WAI/WCAG22/quickref/
- WAI-ARIA Authoring Practices Guide: https://www.w3.org/WAI/ARIA/apg/
- W3C Internationalization: https://www.w3.org/International/
- MDN Web Docs: https://developer.mozilla.org/
- Apple Human Interface Guidelines: https://developer.apple.com/design/human-interface-guidelines/
- Material Design 3: https://m3.material.io/
- Microsoft Fluent 2: https://fluent2.microsoft.design/ and Windows app design: https://learn.microsoft.com/windows/apps/design/
- Game Accessibility Guidelines: https://gameaccessibilityguidelines.com/
- Nielsen Norman Group usability heuristics: https://www.nngroup.com/articles/ten-usability-heuristics/

Verify current versions and platform guidance before making version-sensitive decisions. Use the bundled reference documents `documentation-sources`, `accessibility-standards`, `platform-guidelines` and `design-glossary` when deeper detail is needed.

## Addendum — related skills and knowledge types

Additional skills: `ai-native-interface-design`, `content-design`, `information-architecture`, `data-visualisation`, `design-validation`, `trust-and-consent-design`, `design-patterns` and `design-anti-patterns`. The `ai-and-trust-guidelines` reference extends the source catalog for these domains. Use `design-validation` to verify the rendered interface, and load `design-patterns` / `design-anti-patterns` for concrete established solutions and common mistakes.
