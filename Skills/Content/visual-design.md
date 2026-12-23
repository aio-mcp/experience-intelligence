# Visual Design

Principles that determine how an interface looks and communicates: hierarchy, composition, spacing, typography, imagery and consistency. Load with design-foundations; load colour-theory for palette decisions and design-systems when the work must become reusable tokens/components.

## Goals

Visual design serves comprehension and task completion. Every visual choice should help users see:

1. what matters most,
2. what belongs together,
3. what is interactive,
4. what state something is in,
5. what to do next.

If a visual treatment does not improve one of these, question it.

## Hierarchy and composition

- **Visual hierarchy:** rank content by importance using size, weight, colour/value contrast, spacing and position. Each screen should have a clear primary focal point and a readable order of attention.
- **Alignment:** align elements to a shared grid, baseline or edge. Avoid accidental misalignment; intentional breaks should be explainable.
- **Proximity:** group related items with less space between them than around them. Spacing is a primary grouping tool; do not rely on boxes for everything.
- **Repetition and consistency:** reuse the same treatment for the same role. Identical components should look and behave identically across screens.
- **Contrast:** create distinction through size, weight, colour/value and space. Contrast is both visual and semantic; distinguish interactive elements from static content and active from inactive states.
- **Balance:** distribute visual weight deliberately. Symmetry conveys stability; asymmetry creates emphasis or dynamism. Neither is universally better.
- **Negative space:** give content room to breathe. Whitespace improves scanning, grouping and focus. Avoid filling space merely because it exists.
- **Focal points:** use contrast and isolation to direct attention to the primary action or key information. Avoid competing focal points.
- **Rhythm:** repeat spacing, sizes and type styles to create a predictable cadence.
- **Density:** match information density to the audience and task. Consumer interfaces usually favour generous spacing; professional tools may need compact density with clear grouping and optional comfortable/compact modes.

## Spacing and grids

Use a spacing scale (for example 4, 8, 12, 16, 24, 32, 48, 64) or the project's existing tokens instead of arbitrary pixel values. Define layout grids for page structure and use flexible gaps for component internals. Check spacing across compact, default and expanded density modes. Use CSS Grid for two-dimensional layout and Flexbox for one-dimensional distribution/wrapping, guided by content needs. Do not use absolute positioning for normal content flow.

## Typography

- Select typefaces for purpose: legibility at UI sizes, tone and language/script coverage. Limit typefaces; one family with multiple weights plus a monospace for code is often enough.
- Establish a bounded typographic scale (display, headings, body, label, caption, code) with consistent sizes, line heights, weights and letter spacing. Use responsive/clamp sizing where appropriate but preserve readability.
- Body text should typically be comfortable to read: avoid very long lines, tiny sizes or tight leading. Verify with real content, not lorem ipsum.
- Use weight, size and spacing for hierarchy before adding colour or decoration.
- Ensure font fallbacks and coverage for target languages/scripts; verify special characters, diacritics, CJK and RTL text.
- Platform system fonts are often appropriate; respect platform typography conventions (Apple Dynamic Type, Material type scale, Fluent type ramp).
- Avoid excessive sizes, weights and typeface mixes. Avoid all-caps for long text; avoid low-contrast secondary text below accessible contrast.

## Icons and imagery

- Icons should be immediately recognisable and consistent in style, stroke weight, corner treatment and optical sizing. Size icons to align optically with adjacent text.
- Never rely on an ambiguous icon alone for important actions; pair with a visible label or accessible name. Do not use icons to replace text where meaning is uncertain.
- Use illustrations, photography and texture with purpose (guidance, identity, feedback). Prefer content-first imagery; avoid decorative clutter that competes with tasks.
- Optimise images: appropriate format, responsive sources and dimensions, preserved aspect ratio, intentional cropping/focal point, alternative text for meaningful images, empty/decorative alt where appropriate.
- Use established icon sets when available and respect platform conventions (for example Apple SF Symbols on Apple platforms).

## Form, colour and surface roles

Visual design works with colour-theory: define semantic roles rather than ad hoc colours. Surfaces, elevations, borders, text levels and state colours should be systematic and work in light and dark themes. Elevation/shadows should clarify layering and interactivity, not decorate every card. Avoid excessive nested cards or competing surfaces.

## Consistency across the product

Before inventing a visual pattern, inspect the existing project: tokens, components, typography, spacing and iconography. Reuse them. When there is no system, create a small set of tokens/primitives and document their usage. Ensure empty, loading, error and success states follow the same visual language as the ideal state.

## Visual design evaluation

- Is the hierarchy obvious within a few seconds?
- Is alignment and spacing consistent and based on a scale?
- Do related items read as groups without unnecessary containers?
- Is typography readable at all supported sizes and densities?
- Are icons and images clear, consistent and accessible?
- Do light/dark themes preserve hierarchy and contrast?
- Is anything purely decorative competing with the primary task?
- Does it remain coherent when content grows, shrinks, wraps or is translated?

## Sources

- Material Design 3 foundations: https://m3.material.io/foundations
- Apple Human Interface Guidelines: https://developer.apple.com/design/human-interface-guidelines/
- Microsoft Fluent 2: https://fluent2.microsoft.design/
- W3C WAI visual presentation guidance and WCAG: https://www.w3.org/WAI/
- MDN CSS layout (Grid and Flexbox): https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_grid_layout and https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_flexible_box_layout
