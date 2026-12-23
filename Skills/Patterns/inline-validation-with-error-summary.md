# Pattern: Inline Validation with Error Summary

## Problem

Users submit a form and only then discover multiple problems scattered across fields, often without knowing where to start or what to fix. Errors cleared/marked only by colour or vague messages make recovery difficult for everyone, especially screen-reader and keyboard users.

## Use when

- Forms with multiple fields or constraints, especially registration, checkout, settings and data-entry workflows.

## Solution / anatomy

- Persistent labels above/beside fields (never placeholder-only), required/optional marked consistently, helper text for constraints before error.
- Validate at helpful times: on blur/attempted submit, not aggressively while first typing; clear/revalidate as the user fixes. For complex format requirements, show rules up front.
- On submit failure: show an **error summary** at the top of the form, focusable and programmatically associated, listing each error as a link to its field. Also show inline error text next to each field, connected programmatically (`aria-describedby`, `aria-invalid`, platform error state).
- Error text: plain language, what is wrong, how to fix, example if useful ("Enter a date in the format DD/MM/YYYY"). Never clear entered data on failure.
- Disable submit only with clear reason; otherwise allow submit and validate. Handle server-side errors by mapping to fields and preserving input.

## Accessibility and i18n

- Announce error summary or first error appropriately; error messages are not colour/icon-only; focus moves to summary or first invalid field on submit and is reachable by keyboard. Test screen reader name/description/state.
- Localise dates/example formats using user locale; allow text expansion and RTL; keep summary/error language consistent with visible labels.

## Implementation and validation

- Validate: keyboard/screen-reader submit failure; summary links/field focus; inline messages associated; data preserved; success clears/replaces errors; server errors mapped; zoom/mobile keyboard behaviour.

## Related

Skill `forms-and-data-entry`, `accessibility`, `content-design`; patterns `accessible-modal-dialog`; anti-patterns `placeholder-as-label`, `color-only-status`.
