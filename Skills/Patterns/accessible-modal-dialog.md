# Pattern: Accessible Modal Dialog

## Problem

A focused task, confirmation or detail must interrupt the current flow without losing context, while keyboard and screen-reader users must remain oriented and cannot interact with background content accidentally.

## Use when

- A short, focused decision or form genuinely needs the user's full attention (destructive confirmation, small required input, critical detail).
- Not for routine information, long multi-step workflows, navigation or anything that can be inline. Prefer pages, panels or drawers when context should remain visible.

## Solution / anatomy

- Clear title (referenced by the dialog's accessible name), optional short description, body content, explicit action buttons. Close control with accessible name.
- On open: move focus to the dialog container, first meaningful control or least-destructive action as appropriate; make background inert (`<dialog>.showModal()`/`inert` or platform equivalent) and prevent background interaction/scroll.
- Trap Tab/Shift+Tab within the dialog while open; Escape cancels non-destructive dialogs; destructive confirmation should require explicit choice (Escape may cancel).
- On close: restore focus to the triggering control or nearest logical element; return any state/selection changes.
- Action labels name the outcome ("Delete 3 files", "Keep files"), not "OK/Cancel"; set the safe option as initial focus where appropriate. Avoid closing on accidental backdrop click for destructive/data-entry dialogs.

## Accessibility and i18n

- Role `dialog` and `aria-modal="true"` only with real focus containment; accessible name via heading (`aria-labelledby`) and optional description (`aria-describedby`).
- Screen-reader/AT focus must stay in the dialog; content remains in reading order. Announce validation errors and loading states.
- Handle text expansion, RTL, long titles/buttons and small viewports (allow internal scrolling; keep actions reachable). Support zoom/text scaling and dark/high-contrast themes.

## Implementation and validation

- Prefer native `<dialog>` or platform dialog APIs; if custom, implement the full APG dialog pattern. Avoid stacking multiple modals.
- Validate: keyboard-only open/trap/Escape/close/return focus; background inert; screen-reader title/actions; mobile keyboard/inset behaviour; zoom 200%; long translated text; reduced motion for enter/exit.

## Related

Skill `interaction-design`, `aria-and-semantic-html`; anti-pattern `modal-for-everything`; pattern `inline-validation-with-error-summary`.
