# Web Design

Designing modern websites and web applications that work across viewport sizes, input methods and browsers. Load with design-foundations, visual-design, interaction-design, accessibility and responsive-design.

## Foundational stance

- Design for different viewport sizes and contexts; do not simply shrink a desktop interface or stretch a phone interface.
- Preserve usability, information hierarchy and task completion at every supported width.
- Prefer native web semantics and progressive enhancement: useful content and core tasks should work with HTML first, then CSS enhances presentation and JavaScript adds behaviour where supported.
- Test browser compatibility against the project's supported browser matrix. Use feature detection and graceful fallbacks; do not rely on bleeding-edge features without fallback when older browsers are in scope.
- Web applications have web conventions: real URLs and history, back/forward behaviour, reload safety, deep linking, shareable state where meaningful, and no unexpected navigation traps.

## Information architecture and navigation

- Structure content by users' mental models and tasks, not by internal org chart. Use card sorting/tree testing when uncertainty is high.
- Define a clear hierarchy: site/app sections, pages/views and local sections. Keep navigation depth shallow enough that users always know where they are and how to go back.
- Global navigation, sidebars and local tabs should have distinct jobs; avoid duplicating the same navigation in competing forms without a clear reason.
- Provide multiple navigation paths to important content: primary navigation, in-page links, search, contextual links and breadcrumbs where appropriate.
- Persistent navigation should indicate the current location (`aria-current`), remain consistent across pages and adapt cleanly on small viewports (drawer, bottom nav, overflow menu).
- Headers, sidebars and footers follow content needs; sticky elements must not consume too much vertical space or obscure focused content.

## Page and pattern guidance

- **Landing/marketing pages:** communicate who it is for, the value proposition, primary next step and proof. One primary CTA per area; secondary actions visually subordinate. Avoid fake urgency, hidden costs and consent dark patterns. Optimise for fast loading and clear copy.
- **Web app shells:** stable nav region, page header with title/primary action, content region and optional contextual side panel. Use layout primitives (CSS Grid/Flexbox) that reflow naturally rather than fixed pixel layouts.
- **Headers, navbars, sidebars, footers:** keep primary routes visible; collapse secondary links into a labelled menu rather than hiding everything. Ensure menus work with keyboard, Escape, outside click and focus return.
- **Dashboards:** lead with the user's key questions; use data-heavy-interfaces for filters, tables and charts. Do not fill space with meaningless widgets.
- **Tables/lists:** use semantic tables for tabular data, lists for lists. On narrow widths choose the least harmful adaptation (horizontal scroll with affordance, priority columns, stacked cards), not uncontrolled overflow. Keep row actions discoverable and labelled.
- **Search and filtering:** search should be visible where filtering is frequent; provide clear placeholder/examples, recent/popular suggestions, result counts, active filter chips, clear-all and an explicit empty result state with recovery. Persist filters in URL where useful; announce result updates to assistive technology.
- **Forms and data entry:** follow forms-and-data-entry: persistent visible labels, helpful validation, preservation of input, appropriate input types. Never use placeholder as the only label.
- **States:** design loading (skeletons or progress indicators that reflect structure), empty (explain why and offer next action), partial, error (what went wrong and how to fix), success and offline/retry where relevant. Avoid layout shift and infinite spinners without context.
- **Progressive disclosure:** show the common path first; hide advanced/rare options behind clearly labelled expanders, dialogs or secondary views. Do not hide required information users need to make a decision.

## Responsive and adaptive layout

- Start from content and available space; use content-driven breakpoints rather than device names. CSS Grid for two-dimensional layout and Flexbox for one-dimensional distribution; combine with container queries for components that appear in multiple contexts.
- Mobile-first CSS is a useful default: define a sane narrow layout then enhance as space grows. Desktop-first is acceptable when constraints demand, but verify narrow layouts deliberately.
- Use fluid type and spacing (`clamp()`, relative units) where it improves scaling, while keeping line lengths and minimum sizes readable. Respect browser zoom and text resizing (up to 200% without loss of content/functionality).
- Avoid unnecessary scrolling, multiple nested scroll containers, excessive navigation levels, ambiguous controls and interactions that depend on hover alone. Hover-only menus and tooltips must have focus, click/tap and Escape alternatives.
- Keep touch targets comfortably sized (WCAG 2.5.8 minimum 24×24 CSS px; aim for ~44×44 CSS px on touch-friendly web UIs) and spaced so adjacent targets are not easily mis-tapped.
- Adaptive features should respond to user preferences: `prefers-color-scheme`, `prefers-reduced-motion`, `prefers-contrast`, forced-colors, text scaling and input modality (pointer/hover media queries as enhancement only).

## Typography, colour and theming on the web

Use a bounded responsive type scale, comfortable line lengths (~45–75 characters for body text) and a spacing system. Build light/dark themes from semantic colour tokens and verify contrast in both. Respect system font stacks for performance/consistency where brand allows, and verify fallbacks and webfont loading behaviour.

## Keyboard, focus and touch on the web

- Logical DOM order, visible focus, skip-to-content link, landmarks and one main heading are baseline.
- Use native controls (`button`, `a`, `input`, `select`, `details/dialog` where suitable) before ARIA. Do not attach click handlers to non-interactive containers without full keyboard and semantic treatment; prefer real buttons/links.
- Use roving tabindex/arrow keys only for composite widgets where the pattern calls for it, following the ARIA Authoring Practices Guide.
- Avoid keyboard traps; modal dialogs trap focus intentionally and restore it on close. Escape dismisses non-destructive overlays.

## Web performance as design

Faster pages are more usable: optimise images/fonts, reserve dimensions to avoid layout shift, avoid heavy above-the-fold JavaScript, lazy-load offscreen media, and keep interactions responsive. Check Core Web Vitals/Lighthouse and real low-end/mobile conditions where possible. Loading states must not mask slow or broken behaviour.

## Web design evaluation

- Does layout work from narrow phone to ultrawide without cramped controls or wasted space?
- Are URLs/history/back-button behaviour correct in the web app?
- Can every task be completed by keyboard only, with visible focus?
- Does content work at 200% zoom/text scaling and with long translated text?
- Are hover interactions duplicated for touch/keyboard?
- Are semantic landmarks/headings present and logical?
- Do loading, empty, error and success states exist and communicate clearly?
- Are light/dark themes and high-contrast/forced-colors modes usable?

## Sources

- MDN Web Docs: https://developer.mozilla.org/
- WHATWG HTML Living Standard: https://html.spec.whatwg.org/multipage/
- WCAG 2.2: https://www.w3.org/TR/WCAG22/ and Quick Reference: https://www.w3.org/WAI/WCAG22/quickref/
- WAI-ARIA Authoring Practices Guide: https://www.w3.org/WAI/ARIA/apg/
- W3C Internationalization: https://www.w3.org/International/
- web.dev (responsive design and performance): https://web.dev/
- Nielsen Norman Group (usability and IA): https://www.nngroup.com/articles/

## Addendum — related skills

Also load `content-design` for interface copy and error/empty-state language, `information-architecture` for navigation/taxonomy structure, `design-validation` for rendered visual/responsive verification, `design-patterns` / `design-anti-patterns` for established solutions and common web defects, and `ai-native-interface-design` when the web experience includes AI/agentic interaction.
