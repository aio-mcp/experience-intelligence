# Pattern: Empty State with Next Action

## Problem

An empty list/table/dashboard either shows nothing or generic "No data", leaving users unsure whether the system is broken, still loading, empty by design, or filtered to nothing.

## Use when

- A collection, dashboard, search result set or workspace has zero items or zero matches.

## Solution / anatomy

- Distinguish states clearly:
  - **First-use empty:** explain what will appear here and why it's useful, with the primary action to create/connect/import the first item.
  - **User-cleared empty:** affirm completion/status and offer the next action if relevant.
  - **No search/filter results:** restate the query/active filters, offer clear/reset filters or broaden search, and suggest alternatives.
  - **Permission/error empty:** explain access issue or failure and how to recover (request access, retry), not as a blank screen.
- Keep the state concise: short specific heading, one or two lines of helpful copy, one primary action and at most a secondary link (docs/help). Use purposeful illustration only if it doesn't obscure the message.
- Preserve navigation/search controls so users can change path; don't trap them in a dead end.

## Accessibility and i18n

- Headings and actions use real semantic elements; focus is logical; state change to empty is announced if it happens dynamically (status message).
- Do not encode the state only through an illustration or colour. Ensure contrast and text scaling; localise messages and action labels; write translation-friendly copy.

## Implementation and validation

- Validate: all four empty variants handled; loading vs empty distinguished (no flash of empty state); action works; search query shown/reset works; screen-reader announcement; responsive layout; copy readable.

## Related

Skill `interaction-design`, `content-design`, `web-design`, `data-heavy-interfaces`; patterns `inline-validation-with-error-summary`; anti-patterns `spinner-without-progress-or-failure`.
