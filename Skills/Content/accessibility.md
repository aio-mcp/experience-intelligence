# Accessibility

Accessibility is a fundamental design requirement, not a final polishing step. It applies to the complete experience — content, layout, interaction, motion, input, errors and assistive technology output — not only HTML markup. Load with design-foundations; load aria-and-semantic-html for web implementation, keyboard-interaction for focus behaviour and colour-theory for contrast.

## The WCAG framework

WCAG (Web Content Accessibility Guidelines) organises requirements around four principles — **POUR**:

- **Perceivable:** information and components must be presentable in ways users can perceive (text alternatives, captions, structure, contrast, adaptable presentation, distinguishable content).
- **Operable:** all functionality must be operable through varied inputs (keyboard, pointer, touch, assistive tech), with enough time, no harmful motion/seizures and navigable focus.
- **Understandable:** content and operation must be understandable (readable language, predictable behaviour, input assistance and error recovery).
- **Robust:** content must work reliably with current and future user agents and assistive technologies (correct semantics, name/role/value, status messages).

WCAG levels are A (minimum), AA (standard target) and AAA (enhanced). **WCAG 2.2 AA is a practical baseline for general web work** unless project, contractual or legal requirements specify another version or level. Verify the current recommendation at https://www.w3.org/TR/WCAG22/ and do not confuse WCAG 3 drafts or new proposals with the binding version unless the project adopts them.

### WCAG 2.2 highlights at AA

- New in 2.2 at AA: **2.4.11 Focus Not Obscured (Minimum)** — focused component is not entirely hidden by author-created content; **2.5.7 Dragging Movements** — functionality using dragging has a single-pointer alternative; **2.5.8 Target Size (Minimum)** — pointer targets at least 24×24 CSS px or sufficient spacing/exception; **3.3.8 Accessible Authentication (Minimum)** — no cognitive function test for authentication unless alternatives/exceptions apply. Level A additions include **3.2.6 Consistent Help** and **3.3.7 Redundant Entry**.
- Also central: non-text contrast 3:1 (1.4.11), resize text to 200% (1.4.4), reflow at 320 CSS px equivalent width without two-dimensional scrolling (1.4.10), text spacing overrides (1.4.12), content on hover/focus dismissible/hoverable/persistent (1.4.13), keyboard operable (2.1.1) with no keyboard trap (2.1.2), focus visible (2.4.7), focus order (2.4.3), labels/instructions (3.3.2), error identification (3.3.1), error suggestion (3.3.3), name/role/value (4.1.2) and status messages (4.1.3). **4.1.1 Parsing was removed in WCAG 2.2.**

Understand the intent of criteria, not just checklists; meeting minimums does not automatically make an experience usable.

## Assistive technology and user preferences

Design for and test with:

- **Screen readers:** rely on semantic structure, reading order, accessible names/descriptions, state announcements and meaningful link/button text. Consider browse mode vs focus mode and how dynamic changes are announced.
- **Screen magnification:** layouts must remain usable when magnified (typically up to 400% reflow for web); avoid clipped content, lost focus and content requiring two-dimensional scrolling for normal flow.
- **Voice control:** visible labels must match accessible names ("label in name"); commands target visible text.
- **Switch devices and alternative pointers:** sequential focus, clear focus indication, manageable number of actions and accessible alternatives to dragging/gestures.
- **Reduced motion:** honour `prefers-reduced-motion` (web) and OS reduce-motion settings; avoid non-essential parallax, large zoom/slide motion, auto-playing animation and motion that can trigger vestibular discomfort.
- **High contrast / forced colors:** do not rely on background images to convey essential information; test in Windows High Contrast/forced-colors mode, iOS Increase Contrast, Android high contrast and dark themes.
- **Text scaling:** support OS/browser text scaling and zoom; avoid fixed-height text containers and clipped labels. Respect user font-size settings.
- **Cognitive accessibility:** plain language, consistent placement, visible instructions, error prevention, adequate time, no unexpected context changes, avoid unnecessary memory demands.

## Platform-specific accessibility

- **Apple:** VoiceOver, Dynamic Type, Reduce Motion, Increase Contrast, Switch Control, AssistiveTouch; use accessibility labels/traits/values, support Dynamic Type and accessible custom drawing. Consult Apple accessibility documentation and HIG accessibility pages.
- **Android:** TalkBack, Switch Access, font size/display size, high contrast text, colour correction; use semantics, content descriptions, touch target sizes and Material accessibility guidance.
- **Windows:** Narrator, Magnifier, high contrast themes, keyboard access, UI Automation properties; follow Windows/Flutter/WinUI accessibility guidance and Fluent accessibility practices.
- **Games and consoles:** support remapping, subtitles/captions with speaker IDs and size/background options, colour-blind modes, photosensitivity warnings, adjustable camera motion/FOV, screen-reader navigation, auditory alternatives and difficulty/assist options. Consult Game Accessibility Guidelines and platform guidelines (e.g. Xbox Accessibility Guidelines).

## Accessibility verification

Accessibility must be tested; automated checks are only a floor.

- **Automated checks:** axe DevTools/axe-core, Lighthouse, WAVE, Pa11y, platform accessibility inspectors and linters. Use them in CI where possible, but remember they catch only a subset of issues.
- **Keyboard-only pass:** unplug/ignore pointer; tab through entire task, activate all controls, use menus/dialogs, confirm focus visibility, focus order, no traps, skip links and focus return.
- **Screen-reader pass:** navigate key tasks with at least one screen reader per target platform (e.g. NVDA or JAWS on Windows, VoiceOver on Apple, TalkBack on Android, Narrator on Windows); confirm names, roles, states, reading order, announcements and error recovery.
- **Contrast and visual checks:** calculate text and non-text contrast, inspect focus styles, test zoom/text scaling, reduced motion, high contrast and dark/light themes.
- **Semantic inspection:** verify headings, landmarks, lists, tables, forms, button/link usage and ARIA correctness in the accessibility tree, not just source code.
- **User testing:** include people with disabilities in research and testing where possible; automated tests and simulations are not substitutes.

Document known gaps and alternative access paths. Never claim conformance without evidence.

## Legal and organisational context (informational)

Accessibility obligations vary by jurisdiction and project; examples include the ADA (US), Section 508 (US federal), EN 301 549 / European Accessibility Act (EU, with EAA obligations applying from 28 June 2025), AODA (Ontario) and public-sector procurement rules. Treat this as awareness, not legal advice: verify current requirements with the project's legal/compliance owners.

## Sources

- WCAG 2.2: https://www.w3.org/TR/WCAG22/ — Understanding docs: https://www.w3.org/WAI/WCAG22/Understanding/ — Quick Reference: https://www.w3.org/WAI/WCAG22/quickref/
- WAI-ARIA Authoring Practices Guide: https://www.w3.org/WAI/ARIA/apg/
- WAI Easy Checks: https://www.w3.org/WAI/test-evaluate/easy-checks/
- WebAIM: https://webaim.org/
- The A11Y Project: https://www.a11yproject.com/
- Apple accessibility: https://developer.apple.com/accessibility/
- Android accessibility: https://developer.android.com/guide/topics/ui/accessibility
- Microsoft accessibility: https://www.microsoft.com/accessibility
- Game Accessibility Guidelines: https://gameaccessibilityguidelines.com/
- Xbox Accessibility Guidelines: https://learn.microsoft.com/en-us/gaming/accessibility/guidelines

## Addendum — related skills

Pair with `design-validation` for rendered accessibility checks, `design-patterns` for accessible implementations (dialogs, tables, validation), and `design-anti-patterns` for detecting common defects such as clickable `div`s, placeholder-only labels, colour-only status and hover-only controls.
