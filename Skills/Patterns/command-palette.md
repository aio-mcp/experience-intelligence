# Pattern: Command Palette

## Problem

In complex applications (IDEs, creative/professional tools, admin consoles), commands and destinations are too numerous for menus/toolbars alone and keyboard users need fast, searchable access.

## Use when

- The app has many commands, files, settings or destinations and users range from occasional to expert.
- Not a replacement for visible primary navigation, menus or onboarding. Novices must still discover core actions through conventional UI.

## Solution / anatomy

- Opened by a discoverable, remappable shortcut (e.g. Ctrl/Cmd+Shift+P or Ctrl/Cmd+K) shown in menus/tooltips/onboarding; also reachable from a visible search/command button.
- Input field with combobox/listbox semantics, placeholder/examples ("Search commands, files, settings…"), scope prefix/categories when helpful, and grouped results.
- Each result shows icon/title, category/context if useful, and shortcut hint; disabled/unavailable results explain why. Enter executes; arrow/Home/End navigation; Escape closes and restores focus.
- Support search over action-oriented names, synonyms and keywords; include recent/frequently used and context-relevant commands first where useful.
- For dangerous/destructive commands, execute the command's normal confirmation/undo flow — the palette must not bypass safety.
- Context mode: when focus is in a specific pane/document, scope commands appropriately but keep a way to reach global commands (e.g. prefix or all scopes).

## Accessibility and i18n

- Follow combobox/listbox or dialog+search pattern with proper roles, `aria-activedescendant`/focus management, live result counts and announced empty state.
- Full keyboard operation; no focus trap beyond modal overlay; return focus on close. Respect text input keys (don't trigger single-key shortcuts while typing).
- Localise command names/descriptions and shortcut glyphs per platform; handle long translated names and RTL.

## Implementation and validation

- Register commands in one registry with stable ids, labels, keywords, shortcut bindings and enabled predicates so menus, palette and shortcuts stay consistent.
- Validate: open/close shortcut, arrow navigation, type-to-filter, Enter/Escape, unavailable explanation, context scoping, screen-reader announcements, focus return, conflict detection.

## Related

Skill `keyboard-interaction`, `desktop-design`, `interaction-design`; anti-pattern `hover-only-controls`; pattern `accessible-modal-dialog`.
