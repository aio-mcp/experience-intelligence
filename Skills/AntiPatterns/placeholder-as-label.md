# Anti-pattern: Placeholder as Label

## What it looks like

A form field uses only placeholder text ("Email", "Enter your password") to identify its purpose; no persistent visible label.

## Why it harms

- Placeholder disappears as soon as typing begins, so users lose context — especially in long or multi-step forms and for users with memory/cognitive needs.
- Low-contrast placeholders are hard to read; screen readers/autofill/translation may treat them inconsistently.
- When validation fails or autofill fills the field, users may not know which field is which.

## Detection

Form fields with no associated `<label>`/accessibility label, placeholder-only examples, empty fields whose only meaning vanishes on input, errors referencing unlabeled fields.

## Better approach

Provide a persistent visible `<label>` (or platform equivalent) connected programmatically; use placeholder only for a short format example when needed; add helper text for constraints and `autocomplete` tokens. Keep required/optional indicators clear. See `forms-and-data-entry`, `content-design`, `aria-and-semantic-html`; pattern `inline-validation-with-error-summary`.
