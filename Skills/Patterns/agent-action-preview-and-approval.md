# Pattern: Agent Action Preview and Approval

## Problem

An AI agent is about to perform an action with real consequences. Users need to understand what will happen, to what/who, using which data and permissions, and explicitly approve — without drowning in implementation detail.

## Use when

- The action is destructive or irreversible, spends money, sends external communication, changes access/permissions, modifies many records, uses sensitive data or touches third-party systems.
- For low-risk reversible actions, prefer visible status + undo/recovery (see `undo-with-recovery-window`) rather than heavy approval friction.

## Solution / anatomy

- Separate **prepare** from **execute**. Show a concise plan summary: goal, exact steps/scope (resources, counts, recipients, paths, amounts), data accessed, external systems, permission needed, reversibility and expected effect/duration.
- Expandable details/provenance: assumptions, alternatives considered, dry-run output or sample diff; editable parameters where safe. If the plan changes materially after approval, re-confirm.
- Actions: **Approve/Run**, **Edit plan**, **Cancel**; label the primary action specifically ("Send 12 emails", "Delete 3 projects"). Do not preselect consent or use confirmshaming.
- For higher risk, offer step-up authentication or a second deliberate confirmation (e.g. type resource name) only when proportionate.
- After execution show outcome, scope completed, failures and rollback/undo route; keep an activity record.

## Accessibility and i18n

- Approval UI uses real buttons, headings, lists and status semantics; keyboard reachable in logical order; focus moves to the preview when it opens and returns sensibly after decision; long plan content scrolls without hiding actions.
- Announce plan readiness and outcome; do not rely on colour/icon alone for risk; ensure contrast and reduced-motion compliance.
- Localise numbers, dates, currency and plan text; keep language specific and plain.

## Implementation and validation

- Validate: preview matches exact execution scope; no action runs before approval; changes after approval trigger re-confirm; cancel/deny works; partial failure reported; screen-reader/keyboard pass; timeout/session expiry handled; audit log records approval.

## Related

Skill `ai-native-interface-design`, `trust-and-consent-design`; pattern `generated-review-form`; anti-pattern `silent-agent-action`.
