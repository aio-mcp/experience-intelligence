# Pattern: Accessible Data Table

## Problem

Tables present dense, sortable, selectable and actionable data. Without semantic structure and careful interaction, screen-reader and keyboard users lose column context, sorting state, selection and row actions; narrow screens break layout.

## Use when

- Displaying multi-column records users need to compare, sort, filter or act on. For simple lists, use lists.

## Solution / anatomy

- Semantic `<table>` with `<caption>`, header cells (`<th scope="col">`/`row`), and sortable headers implemented as buttons with `aria-sort` on the header (`ascending`/`descending`/`none`) and visible sort indicators (not colour alone).
- Row selection: native checkboxes with clear header select-all/indeterminate state, selected-count summary and announced selection changes. Preserve/communicate selection across pagination/filtering.
- Row actions: exposed as labelled buttons in a menu/column, keyboard reachable; no hover-only icons without accessible names. Confirm/undo destructive bulk actions and report per-row failures.
- Responsive: wrap wide tables in a keyboard-focusable scroll region with accessible label and visible scroll affordance, or adapt columns deliberately (priority columns, expandable row detail) — never clip or trap content. Sticky headers must not obscure focused rows.
- Empty/loading/error states live within the table region; loading avoids reflow; result counts/status announced.
- Virtualisation, if used, must preserve accessible row/column semantics and keyboard navigation.

## Accessibility and i18n

- Proper header associations allow screen readers to announce column names with values; sort/selection/filter state exposed programmatically; focus visible on headers/controls/rows.
- Contrast for text/borders/sort indicators; colour-independent status; zoom/reflow; RTL and long translated headers wrap/align sensibly; numbers/date formats localised.

## Implementation and validation

- Validate: keyboard sort/select/action; screen-reader column/context/sort announcements; narrow viewport/zoom; long headers/locales; bulk failure reporting; 200% zoom and high-contrast; large dataset performance.

## Related

Skill `data-heavy-interfaces`, `accessibility`, `aria-and-semantic-html`; pattern `master-detail-inspector`; anti-pattern `color-only-status`.
