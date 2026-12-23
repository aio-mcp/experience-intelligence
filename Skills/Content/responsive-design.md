# Responsive and Adaptive Design

Designing interfaces that adapt to real available space, input modality, content and capabilities rather than device stereotypes. Load with design-foundations (and web-design or mobile-design according to platform).

## Principle: respond to the environment, not the device label

A desktop app can be resized to a narrow window. A mobile app can run on a tablet or foldable. A web app can appear on an ultrawide monitor, split-screen window or embedded webview. Use actual viewport/container size, pointer/hover capability, orientation, text scale and user preferences to drive adaptation.

## Core building blocks

- **Breakpoints:** choose them where content layout breaks (where line length, controls or hierarchy degrade), not solely at popular device widths. Support the project's breakpoints and design content between them, not only at them.
- **Fluid layout:** use relative units, `min()`, `max()`, `clamp()`, flexible grids and intrinsic sizing. Let content define its needs before imposing fixed dimensions.
- **CSS Grid and Flexbox:** Grid for two-dimensional alignment/areas, Flexbox for distribution/wrapping within a row or column. Use logical properties and avoid brittle absolute widths for primary content.
- **Container queries:** size or adapt components relative to their parent container, enabling components reused in sidebars, dialogs and main areas. Use viewport media queries for page-level layout and container queries for component-level adaptation.
- **Responsive typography:** fluid type scales and spacing can reduce awkward jumps, but ensure minimum readable sizes; control line lengths (roughly 45–75 characters for body text) and test zoom/text scaling. Do not disable user zoom; support text scaling to 200% without loss.
- **Flexible media:** responsive images (`srcset`/`sizes`, `picture`), preserving aspect ratio with intentional cropping/focal points. Reserve dimensions/aspect ratios to avoid layout shift.
- **Adaptive navigation:** at narrow widths choose deliberately among drawer, bottom navigation, overflow menu, compact tabs or disclosure. Keep primary destinations discoverable and labelled; not every breakpoint needs every control visible. High-frequency navigation may move to bottom bar on touch devices; rare/advanced items can move behind overflow; desktop may use sidebars/command palettes.
- **Content prioritisation:** decide what is essential at each size/context, what is secondary and what can move to a detail view. Never delete task-critical content just to fit; redesign the flow instead.
- **Orientation and window resizing:** support portrait and landscape, split-screen, foldables and arbitrary window sizes. Preserve scroll position/state where practical and ensure controls remain usable when height shrinks (e.g. on-screen keyboard).
- **Dynamic content:** layouts must survive growing lists, long labels, translated strings, zoomed text, empty states and error messages. Design for minimum and maximum content, not sample-perfect content.
- **Device capabilities and preferences:** treat camera, sensors, haptics and precise pointers as enhancements with fallbacks. Honour `prefers-reduced-motion`, `prefers-contrast`, dark/light preferences, increased text size, high-contrast modes and keyboard/switch access.
- **Input modality:** hover exists only on hover-capable devices; touch targets need adequate size and spacing; pointer targets can be denser; keyboard focus must be visible at all sizes. Use hover media queries only as progressive enhancement, never as the sole way to access content.

## What adaptation should preserve

At every size, check that users can:

1. understand the page/app purpose and current location,
2. see and operate primary controls without fighting the layout,
3. read text comfortably without horizontal scrolling (except intentionally scrollable data regions),
4. complete the primary task with the available input method,
5. reach secondary content and help when needed.

Avoid common failures: tiny tap targets, unreadably compact tables, hover-only menus, hidden primary navigation, unexpectedly reordered tab/DOM order, nested scrollbars, overlapping fixed headers/footers, clipped translated text and modals taller than the viewport.

## Testing

- Check a range of widths including very narrow (~320 CSS px), common phones/tablets, split-screen, laptop, large desktop and ultrawide; check short heights and landscape.
- Test with 200% zoom/text scaling, increased OS font size, long translations/RTL and dynamic content.
- Test with touch-only, keyboard-only and pointer input; check focus order remains logical when layout changes (visual order should match DOM order).
- Test reduced motion, high contrast/forced colors and dark/light themes.
- Verify no unexpected horizontal page scroll and that scrollable regions are keyboard accessible and labelled.

## Sources

- MDN responsive design and CSS: https://developer.mozilla.org/en-US/docs/Learn_web_development/Core/CSS_layout/Responsive_Design
- MDN container queries: https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_containment/Container_queries
- MDN media queries: https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_media_queries
- web.dev responsive design: https://web.dev/learn/design
- WCAG 2.2 reflow, resize text, orientation criteria: https://www.w3.org/WAI/WCAG22/Understanding/reflow.html
- Apple HIG layout and adaptive guidance: https://developer.apple.com/design/human-interface-guidelines/layout
- Material Design adaptive layouts: https://m3.material.io/foundations/adaptive-design/overview
- Microsoft responsive design techniques: https://learn.microsoft.com/windows/apps/design/layout/responsive-design
