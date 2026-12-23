# Pattern: Undo with Recovery Window

## Problem

Users make mistakes; confirmation dialogs for every reversible action create friction and are clicked through. Reversible operations need a cheap, visible path to restore state instead of another warning.

## Use when

- An action is easily reversible (delete-to-trash, archive, move, bulk edit, send-to-draft, agent modification with checkpoint) and can be undone reliably.
- For irreversible or high-impact actions, use specific confirmation/preview instead.

## Solution / anatomy

- Perform the action immediately after clear intent, show a specific success confirmation ("3 files moved to Archive") with an **Undo** action adjacent and accessible.
- Keep the undo/recovery option available for a meaningful window; also expose it in an activity/history/trash area after the toast disappears.
- Undo restores complete prior state (values, location, relations) and confirms restoration. Do not claim undo if only partial recovery is possible.
- If an action is only partially reversible, say so before/at the point of action and distinguish what can/cannot be recovered.
- Avoid using a tiny transient toast as the only recovery path for important changes; ensure users using screen readers or interruptions can still recover.

## Accessibility and i18n

- Announce the result and availability of Undo via status/live region without stealing focus. Undo control is keyboard reachable and labelled.
- Do not rely on colour/motion; keep toast/undo readable over content, pause/retain when hovered/focused and avoid auto-dismiss that is too fast. Respect reduced motion.
- Localise timing limits and action names; allow expansion for longer text.

## Implementation and validation

- Validate: undo restores exact state; window/timeouts clear; undo available in history; screen-reader announces; focus preserved; concurrent changes handled; failure of undo reported clearly; no lost work.

## Related

Skill `interaction-design`, `trust-and-consent-design`, `ai-native-interface-design`; anti-pattern `confirmation-overload`; pattern `agent-action-preview-and-approval`.
