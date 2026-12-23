# Anti-pattern: Confirmation Overload

## What it looks like

Modal "Are you sure?" prompts for routine, low-risk or easily reversible actions; generic Yes/No confirmation for everything; nested confirmations; or confirmation used instead of undo.

## Why it harms

- Trains users to click through dialogs without reading, so genuine destructive confirmations lose protective value.
- Adds friction and interrupts flow for reversible operations.
- Often lacks context (what is being confirmed, scope, consequences) and uses ambiguous button labels.

## Detection

Count confirmation dialogs per common workflow; look for "Are you sure?" with no specific consequence, confirmations for delete-to-trash/archive/move, repeated prompts for bulk edits, absence of undo.

## Better approach

Use immediate action + visible Undo/recovery window for reversible operations; reserve confirmation for irreversible, costly, external or high-impact actions; state scope/consequence and label actions specifically ("Delete 3 files", not "Yes"). Apply stronger checks only when risk justifies. See `trust-and-consent-design`, `interaction-design`; pattern `undo-with-recovery-window`; pattern `agent-action-preview-and-approval`.
