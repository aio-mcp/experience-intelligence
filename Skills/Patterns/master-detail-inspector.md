# Pattern: Master-Detail Inspector

## Problem

Users need to scan a collection (list, tree, table, search results) while inspecting or editing properties/details of one selected item without losing their place in the collection.

## Use when

- Professional/desktop/data-heavy interfaces where selection and inspection happen repeatedly, and the collection context should remain visible.
- Not for mobile narrow screens or flows where a full-page detail view is clearer; adapt responsively.

## Solution / anatomy

- Master region: searchable/filterable list or tree with clear selection state, keyboard navigation, counts and preserved scroll/filter state.
- Detail region: shows selected item's title/identity, status and content/properties; renders explicitly for multi-selection ("3 items selected" + common actions or mixed-value states) and empty selection.
- Editing in inspector: clear labels, validation, apply/save semantics, reset/discard; keep list summary synchronised after edits. Unsaved-change handling must be explicit when switching selection.
- Layout: resizable splitter with sensible min/max sizes and keyboard alternative; collapse/expand; on narrow screens transform to stacked navigation with back preserving state. Avoid tiny panels with unreadable content.
- Provide breadcrumbs/back or context indicator when drill-down adds depth; support keyboard-only operation across both panes (e.g. Tab between panes, arrows within list/tree).

## Accessibility and i18n

- Both regions have accessible names/roles; selection state announced; moving selection updates detail heading/focus predictably without hijacking focus while editing.
- Keyboard navigation in list/tree follows APG; inspector controls are properly labelled; changes/validation errors announced.
- Support long/localised labels, RTL mirroring, zoom/text scaling and responsive reflow without losing selection context.

## Implementation and validation

- Validate: keyboard-only scan/select/inspect/edit; multi-select and empty states; unsaved changes; resize/collapse; narrow layout; scroll preservation on back; screen-reader announcements; performance with large lists.

## Related

Skill `data-heavy-interfaces`, `desktop-design`, `information-architecture`; pattern `accessible-data-table`; anti-pattern `hover-only-controls`.
