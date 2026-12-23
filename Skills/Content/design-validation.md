# Design Validation and Visual Verification

Connecting design intent to the actual rendered result. Load with design-foundations, accessibility and responsive-design; pair with design-systems, motion-design and the relevant platform skill.

## Core principle: inspect what is rendered

A design that looks correct in JSX, XAML, SwiftUI, layout specs or CSS is not necessarily correct when rendered. Fonts, line breaking, layout engine differences, platform chrome, data length, theme, device scale and state transitions change the result. Verification means **inspecting the rendered UI** and comparing it to the intended design and requirements.

## The validation cycle

1. **Design** — define intent, states, breakpoints, tokens, content and accessibility requirements.
2. **Implement** — build with the project's components/tokens and semantic structure.
3. **Render** — run the application/component in real browsers, devices, simulators or platform targets.
4. **Inspect** — capture and examine screenshots, DOM/accessibility tree, computed styles, console, layout metrics and interactions.
5. **Identify discrepancies** — visual, behavioural, semantic, responsive, content or token deviations.
6. **Correct** — fix implementation or design interpretation in the right layer (token/component/page).
7. **Verify again** — re-render, re-test and re-check affected baselines; repeat until the set bar is met.

## What to validate

### Visual regression and screenshot comparison

- Capture deterministic screenshots at defined viewports, themes, locales and states; freeze/disables animations, random data, clocks, network variability and caret/hover effects where possible.
- Compare against approved baselines and review diffs visually — automated diff counts are not a substitute for judgment. Mask dynamic regions (timestamps, avatars, ads, live data) rather than accepting constant noise.
- Choose/introduce tooling consistent with the stack: Playwright screenshot/visual comparisons, Storybook visual tests + Chromatic/Percy/Applitools, BackstopJS, platform snapshot testing. Set pixel-diff thresholds deliberately; false positives should be fixed by stabilising the harness, not ignored.
- Keep baselines reviewed by a person and updated for intentional design changes with the reason recorded.

### Layout consistency and responsive breakpoints

- Inspect at content-driven widths from very narrow (~320 CSS px) through phones, tablets, split-screen, laptop, desktop, large/ultrawide and short-height landscape; test just above/below breakpoints, not only at canonical device widths.
- Check alignment, spacing, hierarchy, overflow, truncation, wrapping, scroll containers, sticky/fixed headers overlap and focus visibility.
- Test zoom/text scaling (200% and 400% reflow where applicable), long translations/RTL, dynamic data extremes (empty, minimal, long strings, many items), and OS font scaling.

### Cross-browser and cross-platform rendering

- Validate against the project's supported browser/OS matrix (engines and versions), using real browsers or reliable cloud device farms where available.
- Check font loading/fallbacks, form control rendering, scrollbars, focus rings, backdrop/filter effects, subpixel borders, date/native pickers and high-DPI scaling.
- For native apps, verify on target OS versions/devices, window sizes, dark/light/system themes, high contrast, display scaling and platform conventions.

### Component state and interaction coverage

- Verify every meaningful state: default, hover, focus-visible, pressed, selected, disabled, loading, empty, error, success, invalid, indeterminate, reading/expanded/collapsed.
- Test interactions end-to-end: keyboard operation and focus order, modal focus trap/return, menu/dialog dismissal, form validation and error recovery, async loading/retry, drag alternatives, undo, offline/error behaviour, navigation/state restoration.
- Use component tests, interaction tests (Playwright/Cypress/Testing Library) and manual exploratory checks; screenshots alone do not prove behaviour.

### Accessibility verification

- Automated checks (axe-core/axe DevTools, Lighthouse, WAVE, Pa11y, platform accessibility scanners) as a baseline, not proof.
- Manual keyboard-only pass, screen-reader pass on target platforms, focus visibility/order, accessible name/role/state inspection, contrast calculation, zoom/reflow/text spacing, reduced-motion, high-contrast and colour-blind simulation. See `accessibility` skill and `accessibility-standards` reference.

### Typography verification

- Confirm computed font family and fallback actually loaded, weights/sizes/line heights/letter spacing match tokens, no unexpected synthetic bold/italic, and text doesn't clip/overflow.
- Check wrapping, hyphenation, widows/orphans, truncation with ellipsis where appropriate, mixed scripts/CJK/RTL, emoji and long unbroken strings; test dynamic type/text scaling.

### Token and specification consistency

- Compare rendered values (computed CSS variables/styles or platform theme values) with design tokens/design source; detect hard-coded colours, spacing, radii, shadows and type sizes that bypass tokens.
- Verify light/dark/high-contrast theme mappings, component variants, focus tokens and state colours. Lint or audit for raw values where tooling supports it.
- Compare implementation against design specs/redlines for spacing, typography, dimensions, icons and states. Document intentional deviations and update specs/tokens when the design decision changed.

### Unintended layout shifts and motion

- Watch for content jumping as fonts/images/async data load; reserve dimensions/aspect ratios, use skeletons matching final layout, and measure Cumulative Layout Shift (web) or platform layout jank.
- Verify transitions don't move/obscure focused elements, trigger layout thrash or ignore reduced-motion preferences; profile frame rate on lower-end hardware.

## Reporting and workflow habits

- Record findings with route/screen/component, viewport/environment/theme/locale, expected vs actual, screenshot/diff evidence and severity (blocks task → visual defect → polish).
- Fix root causes in tokens/components/patterns; add/adjust a regression test or baseline to prevent recurrence.
- Re-render and re-test after each fix; do not mark complete based on code inspection alone.
- Treat screenshot tests as one layer in a validation stack alongside unit, interaction, accessibility and manual review.

## Sources

- Playwright visual comparisons: https://playwright.dev/docs/test-snapshots
- Storybook visual testing: https://storybook.js.org/docs/writing-tests/visual-testing
- Chromatic visual testing: https://www.chromatic.com/
- web.dev Cumulative Layout Shift: https://web.dev/articles/cls
- axe DevTools / axe-core: https://www.deque.com/axe/
- Lighthouse accessibility: https://developer.chrome.com/docs/lighthouse/accessibility/scoring
- W3C WCAG-EM evaluation methodology: https://www.w3.org/WAI/test-evaluate/conformance/wcag-em/
- W3C ACT Rules: https://www.w3.org/WAI/standards-guidelines/act/rules/
- Apple accessibility testing: https://developer.apple.com/accessibility/
- Android accessibility testing: https://developer.android.com/guide/topics/ui/accessibility/testing
