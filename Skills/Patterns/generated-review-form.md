# Pattern: Generated Review Form

## Problem

An agent can establish a configuration or task plan through intent/conversation, but the user still needs to verify a few consequential decisions. Reproducing a 15-field settings screen defeats the intent-driven model; silently assuming everything removes user control.

## Use when

- Most parameters can be inferred from user intent, context or safe defaults, but a small number of decisions require explicit confirmation (cost, scope, schedule, recipients, permissions, personalisation).
- Also useful when generated configuration must be reviewed before an agent executes it.

## Solution / anatomy

- A compact review interface generated from current task state, exposing only decisions needing confirmation plus a clear summary of defaults/assumptions applied automatically.
- Each item has a persistent label, current value/control, short explanation or impact, and link to edit full settings when the user wants the complete view.
- Group related decisions; use established design-system components/tokens and semantic controls; prefill known values; mark inferred values as assumptions.
- Primary action names the outcome ("Create workspace", "Schedule report"); secondary actions allow edit/cancel; show what happens next and how to undo/change later.
- Conversation and generated form share one state: edits in either reflect in the other; regenerating UI never discards user edits.

## Accessibility and i18n

- Fully accessible by keyboard/screen reader: semantic labels, grouping/fieldset, error association/announcement, visible focus, logical order. Generated UI must not bypass design-system accessibility rules.
- Responsive across viewports, zoom/text scaling, long translations/RTL, dark/high-contrast themes. Announce generated summary/changes without unexpected focus jumps.

## Implementation and validation

- Validate: only necessary fields shown; defaults accurate and visible; edits persist across chat/form switching; full-form escape hatch works; validation/error states accessible; generated markup tested with AT; no hidden consequential defaults.

## Related

Skill `ai-native-interface-design`, `forms-and-data-entry`, `content-design`; patterns `clarifying-question-card`, `agent-action-preview-and-approval`; anti-pattern `chatbot-navigation-mirror`.
