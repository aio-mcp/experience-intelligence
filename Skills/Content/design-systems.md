# Design Systems and Component Consistency

Design systems make interfaces coherent and reusable: shared tokens, components, patterns, documentation and governance. Load with design-foundations and visual-design (plus colour-theory, motion-design or accessibility as relevant).

## Before creating anything new, inspect the existing system

Inspect the project's tokens, styles, component library, iconography, spacing, typography, theming and conventions. Reuse existing components and patterns where appropriate. Do not introduce a competing visual language or duplicate components without a clear justification (missing capability, accessibility defect, architectural boundary). When existing patterns are inadequate, improve the system rather than bypassing it.

## Design tokens

Tokens are named design decisions that can flow from a source of truth to platforms.

- **Colour tokens:** separate primitive palettes from semantic aliases (`color.text.primary`, `color.surface.raised`, `color.action.primary`, `color.status.error`, `color.focus`). Include light/dark/high-contrast mappings. Never hard-code raw colours in components when semantic tokens exist.
- **Typography tokens:** family, size, line height, weight, letter spacing, and composite roles (`heading-1`, `body`, `label`). Support responsive scaling and platform text scaling.
- **Spacing tokens:** a consistent scale (e.g. 2/4/8-based) for gaps, padding and margins; avoid arbitrary one-off values.
- **Elevation and shadow tokens:** ordered layers for surfaces (e.g. 0–5), shadows/borders/overlays that remain coherent in dark mode and high contrast.
- **Border radius tokens:** consistent radii for buttons, inputs, cards, modals, avatars. Avoid mixing arbitrary shapes.
- **Motion tokens:** durations, easings and transition presets tied to purpose and reduced-motion behaviour.
- **Additional tokens:** opacity, z-index/layers, breakpoints/container sizes, icon sizes, focus ring style, state overlays.
- Name tokens semantically and consistently; document intended usage. Maintain a single source of truth (CSS variables, platform theme objects, design tool variables) and keep design and code in sync. Validate token contrast and accessibility.

## Component libraries

- Build components around real product patterns; avoid abstracting everything prematurely into a generic mega-library.
- Define a clear component API: variants (size, emphasis, tone), states (default, hover, focus, pressed, selected, disabled, loading, error, invalid), slots/content and responsive behaviour. Document when to use each variant and when not to.
- Components must handle edge cases: long text/labels, translation expansion, RTL, icons + text, empty/loading/error, keyboard behaviour, focus management, screen reader semantics, required ARIA and platform accessibility traits.
- Prefer composition over huge configurable components; share primitives (buttons, inputs, dialog, field, tooltip, popover, menu) and let patterns compose them.
- Maintain visual regression tests/snapshots for components where feasible (Chromatic, Playwright screenshots, Storybook test runner, platform snapshot tests) and unit/interaction tests for behaviour and accessibility.
- Avoid one-off variants hidden in local stylesheets; if a pattern recurs, add it to the system.

## Theming and brand consistency

- Themes (light/dark, high contrast, brand sub-brands/tenants) should remap semantic tokens without forking components. Verify contrast and state distinctions per theme.
- Preserve brand personality within systematic constraints (type, colour, shape, motion, illustration, voice). Brand should not override usability or accessibility.
- Support platform adaptations (Apple vs Material vs Fluent controls) where expected; map tokens to each platform theme.
- Keep density modes (comfortable/compact) systematic, especially for professional/data-heavy products.

## Documentation and governance

- Document principles, token usage, component anatomy, variants, states, do/don't examples, accessibility notes, content guidelines and code usage. Keep docs close to code/Storybook/design tool.
- Define contribution and review workflow: proposal, design/accessibility review, implementation, documentation, release/versioning, deprecation path.
- Communicate changes and migration guidance; version breaking changes; avoid silent visual drift.
- Track adoption and audit for off-system components/colours/spacings; schedule cleanup rather than endless exceptions.
- A design system should make the application more consistent, not force every component into an unsuitable abstraction. Allow documented exceptions where a pattern genuinely does not fit.

## Sources

- Material Design 3 design systems and tokens: https://m3.material.io/foundations/design-tokens/overview
- Apple Human Interface Guidelines: https://developer.apple.com/design/human-interface-guidelines/
- Microsoft Fluent 2 design system: https://fluent2.microsoft.design/
- W3C Design Tokens Community Group format (draft/spec status changes): https://www.w3.org/community/design-tokens/
- WCAG 2.2: https://www.w3.org/TR/WCAG22/
- Storybook documentation: https://storybook.js.org/docs
- US Web Design System / GOV.UK Design System (public-sector reference implementations): https://designsystem.digital.gov/ and https://design-system.service.gov.uk/

## Addendum — related skills

Also load `design-validation` for rendered component state, token consistency and visual regression checks, `design-patterns` for established component patterns (dialogs, palettes, tables, validation), and `design-anti-patterns` for common consistency/accessibility defects.
