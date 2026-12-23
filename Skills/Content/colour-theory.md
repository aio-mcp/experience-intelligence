# Colour Theory and Semantic Colour Systems

Guidance for building coherent, accessible colour palettes and expressing them as semantic tokens. Load with design-foundations and visual-design.

## Core colour concepts

- **Colour relationships:** primary, secondary and tertiary colours; complementary (opposite), analogous (adjacent), triadic, split-complementary and monochromatic schemes. Build a palette from a deliberate relationship rather than picking each colour in isolation.
- **Warm and cool:** warm hues (red, orange, yellow) advance; cool hues (blue, green, violet) recede. Useful for emphasis and depth, but cultural associations vary.
- **Hue, saturation, brightness/value and lightness:** vary these independently to create tints, shades and tones. Perceive colour in context: adjacent colours change apparent hue and value.
- **Value/luminance contrast** is what drives legibility. Do not judge contrast by eye; calculate it.
- **Perceptual uniformity:** HSL/HSV are not perceptually uniform. Design tokens and ramps often work better with perceptually aware colour spaces (for example OKLCH/LCH in CSS, or platform equivalents such as Material's HCT). Verify resulting contrast rather than assuming numeric ramps are even.
- **Colour psychology and culture:** colour associations are suggestive, inconsistent and culturally dependent. Never assume red means danger, white means purity or green means success across all cultures or contexts. Reinforce important meaning with text, icons, position and shape.

## Constructing a palette

1. Choose a base brand hue (or neutral identity if appropriate) and one accent hue for emphasis/interaction.
2. Generate systematic ramps (e.g. 50–950) with controlled saturation and lightness so adjacent steps are distinguishable.
3. Add neutrals for backgrounds, surfaces, borders and text; consider a slight hue bias for warmth/coolness instead of pure grey.
4. Define semantic roles and test them in context: on backgrounds, raised surfaces, overlays, disabled states, light and dark themes.
5. Validate contrast and colour-vision-deficiency separation before using the palette.

Do not use every ramp step in the UI. Restrict usage to semantic roles so colour remains meaningful.

## Semantic colour tokens

Prefer semantic tokens over hard-coded colour values. A typical role set:

- `primary`, `secondary`, `accent`
- `background`, `surface`, `surface-elevated`, `surface-sunken`, `overlay`
- `text-primary`, `text-secondary`, `text-muted`, `text-inverse`, `text-disabled`
- `border-default`, `border-strong`, `border-subtle`, `divider`
- `focus-ring`
- `success`, `warning`, `error`, `info` — each with foreground/background/border variants
- `selection`, `hover`, `pressed`, `disabled`

Rules:

- A colour token carries consistent meaning everywhere. Reusing a token for unrelated roles destroys its semantic value.
- Define primitive palettes separately from semantic roles; themes swap semantic mappings rather than component internals.
- Status meaning must never be communicated by colour alone. Pair with text, icon, shape or pattern (for example an error summary plus red border and icon).
- Focus indicators need a dedicated high-contrast token that remains visible on every background/surface and does not rely on hue alone. Use at least a two-colour or outline+offset strategy when backgrounds vary.

## Contrast and accessibility baseline

WCAG 2.2 contrast minimums for AA:

- normal text: at least 4.5:1 against its background;
- large text (roughly 18pt/24px normal or 14pt/18.66px bold): at least 3:1;
- non-text UI components and meaningful graphics (boundaries, icons, controls, focus indicators under 1.4.11): at least 3:1 against adjacent colours;
- disabled controls, inactive components and pure decoration are exempt from contrast minimums, but should still remain distinguishable where practical.

Additional practice:

- Aim higher than the minimum for body text when possible (7:1 is a useful stretch target, not a general AA requirement for all text).
- Check text over images, gradients, translucent surfaces and hover states — not only solid backgrounds. Provide a scrim or solid backing where contrast cannot be guaranteed.
- Check focus rings against both the component and the surrounding page.
- Do not simulate colour blindness only with the "opposite colour" heuristic; test with actual simulations and with grayscale/contrast checks.
- Remember WCAG's limits: contrast formulas do not capture all perceptual readability or cognitive load. Treat APCA or other newer models as complementary research, not replacements for the required WCAG baseline unless project requirements say otherwise.

## Dark and light themes

- Design both themes from semantic roles; do not simply invert colours.
- In dark themes, avoid pure black surfaces and pure white text for large areas; use dark neutral surfaces and slightly softened high-value text, with elevated surfaces distinguished by value/tonal shifts and shadows/borders.
- Saturation often needs reduction on dark surfaces to avoid vibration; status colours may need separate dark-theme tokens.
- Re-verify contrast, focus visibility, charts, selection, disabled states and images in both themes and high-contrast modes.

## Sources

- WCAG 2.2 understanding, use of colour (1.4.1) and contrast criteria: https://www.w3.org/WAI/WCAG22/Understanding/use-of-color.html
- W3C WAI contrast guidance: https://www.w3.org/WAI/
- Material Design 3 colour system: https://m3.material.io/styles/color
- Apple HIG Color: https://developer.apple.com/design/human-interface-guidelines/color
- WebAIM Contrast Checker: https://webaim.org/resources/contrastchecker/
- MDN colour and CSS colour spaces: https://developer.mozilla.org/en-US/docs/Web/CSS/color_value
