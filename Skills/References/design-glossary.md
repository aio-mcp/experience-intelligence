# Design Glossary

Shared vocabulary for Experience Intelligence skills. Terms are defined as used in this package, with distinctions that matter during design and review.

| Term | Meaning |
|---|---|
| **Accessibility (a11y)** | Designing so people with disabilities can perceive, understand, navigate, operate and contribute to the experience, including with assistive technology. A fundamental requirement, not a feature. |
| **Affordance** | The action an object or control makes possible (a button affords pressing). Often made visible by a **signifier** (shape, label, icon, styling). |
| **APG (ARIA Authoring Practices Guide)** | W3C WAI guide with keyboard interaction and ARIA patterns for common web widgets. |
| **ARIA / WAI-ARIA** | Accessible Rich Internet Applications: roles, states and properties that add semantics to web content when native HTML is insufficient. |
| **Assistive technology (AT)** | Software or hardware that helps people with disabilities use technology (for example screen readers, screen magnifiers, switch access, alternative input devices, captioning and text-to-speech). |
| **Cognitive load** | The mental effort required to understand and operate an interface. Reduce unnecessary load; reserve effort for the task itself. |
| **Container query** | CSS feature that adapts component styles based on the size of a containing element rather than the viewport, useful for reusable components in different layouts. |
| **Contrast ratio** | Luminance relationship between two colours; WCAG AA requires 4.5:1 for normal text, 3:1 for large text and meaningful non-text components/graphics. |
| **Design system** | Shared, documented set of design tokens, components, patterns, guidelines and governance that keeps product interfaces coherent and reusable. |
| **Design token** | A named design decision (colour, spacing, typography, elevation, radius, motion) stored as a reusable value and mapped across themes/platforms. |
| **Diegetic interface** | Game UI that exists within the fictional world (in-world screens, visors, physical devices). Contrast with non-diegetic, spatial and meta UI. |
| **Direct manipulation** | Interacting with objects directly (drag, resize, edit in place) with continuous feedback, rather than through distant commands. |
| **Discoverability** | How easily users can find available actions, content and controls without prior memorisation. |
| **Error prevention** | Designing constraints, defaults and checks so errors are less likely, before relying on error messages and recovery. |
| **Fitts's Law** | Time to acquire a target depends on its distance and size; larger, closer targets are faster/easier to hit. |
| **Focus** | The currently active keyboard/interaction target. Visible focus indicators and logical focus order are baseline requirements. |
| **Gestalt principles** | Principles of visual perception (proximity, similarity, common region, continuity, closure, figure-ground) used deliberately to group and structure information. |
| **Hick's Law** | Decision time increases with the number and complexity of choices; prioritise, group and disclose progressively without hiding necessary options. |
| **HUD (Heads-Up Display)** | In-game interface layer communicating status, resources, objectives, threats and feedback while gameplay continues. |
| **i18n / l10n** | Internationalisation: designing/architecting for multiple locales. Localisation: adapting content and formats for a specific locale. |
| **Information architecture (IA)** | Organisation, labelling and navigation structure of content so users can find and understand things. |
| **Interaction design (IxD)** | Designing behaviour over time: affordances, feedback, states, transitions, error handling and input methods. |
| **Microinteraction** | Small, focused interaction loop around one action or state change (toggle, like, copy confirmation, pull-to-refresh). |
| **Motion design** | Purposeful use of animation/transitions to communicate hierarchy, state changes, feedback and spatial continuity; must respect reduced motion and performance. |
| **POUR** | WCAG's four principles: Perceivable, Operable, Understandable, Robust. |
| **Progressive disclosure** | Showing the common/important path first and revealing advanced or rare options on demand; keeps first use approachable without removing power. |
| **Progressive enhancement** | Building a baseline that works with simpler capabilities (semantic HTML/no JS) and layering richer styling/behaviour where supported. |
| **Reduced motion** | User/OS preference to minimise non-essential animation and motion that can cause discomfort; must be respected (`prefers-reduced-motion`, OS settings). |
| **Responsive design** | Layouts and components that adapt fluidly to viewport/container size, orientation and input context. |
| **Adaptive design** | Designs that adapt to specific capabilities/contexts (e.g. different layouts/components, input modality, device capabilities) beyond pure fluid scaling. |
| **Roving tabindex** | Keyboard pattern for composite widgets: one item is tabbable at a time and arrow keys move focus among items. |
| **Safe area / safe zone** | Region of a screen/HUD that is guaranteed not to be obscured by device cutouts, system chrome or overscan. |
| **Semantic HTML** | Using elements according to their meaning (`button`, `nav`, `main`, `label`, headings) so browsers and AT expose correct structure and behaviour. |
| **Semantic colour** | Naming colours by role/meaning (`color.text.primary`, `color.status.error`) rather than raw hue, applied consistently across themes. |
| **Skeleton screen** | Placeholder layout shown while content loads, mirroring final structure to reduce perceived wait; must not cause layout shift or hang indefinitely. |
| **Status message** | Non-focus-stealing message about a change in state (saved, upload complete, error count) that AT can announce (e.g. `role="status"` / live region). |
| **Target size** | Area of a clickable/tappable control; must be large enough to operate reliably (WCAG 2.2 AA minimum 24×24 CSS px; platform guidance often 44–48 pt/dp). |
| **Three-click heuristic** | Practical goal of reaching common functionality within ~3 meaningful interactions from an appropriate start; not an absolute rule when it conflicts with clarity, security or architecture. |
| **Token (design token)** | See Design token; see semantic colour. |
| **Usability** | Effectiveness, efficiency and satisfaction with which users accomplish tasks in context; includes learnability, error tolerance and accessibility. |
| **UX (user experience)** | The overall quality of a person's experience using a product across tasks, flows, touchpoints and contexts. |
| **UI (user interface)** | The surfaces, controls, content and visual presentation through which users interact with the software. |
| **Virtualisation / windowing** | Rendering only visible rows/items in long lists or tables for performance; requires care with focus, accessibility and find-in-page. |
| **WCAG** | Web Content Accessibility Guidelines (W3C). WCAG 2.2 AA is the practical baseline for general web work; POUR principles and criteria cover perceivable, operable, understandable and robust experiences. |
| **Whitespace / negative space** | Empty space used deliberately to group, separate, prioritise and give content room to breathe. |

## Related reference documents

- `documentation-sources` — authoritative sources by domain.
- `accessibility-standards` — WCAG 2.2 criteria, testing and platforms.
- `platform-guidelines` — platform/design system references.
