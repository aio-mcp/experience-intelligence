# Forms, Validation and Data Entry

Guidance for designing forms that minimise effort, prevent errors and make recovery easy. Load with design-foundations, interaction-design and accessibility; add mobile-design and internationalisation as needed.

## Structure and labels

- **Labels:** every input needs a persistent, visible label (use `<label for>` or platform equivalent). Labels should be concise, specific and written in the user's language. Do not use placeholder as the sole replacement for labels; placeholders disappear on input and have contrast/reading issues.
- **Helper text:** place format guidance, constraints and important context near the field before the user errs. Keep it short; associate programmatically (`aria-describedby` on web) and with platform accessibility hints.
- **Required and optional fields:** choose one convention and make it explicit. Mark optional fields if most are required, or mark required if most are optional; avoid asterisk-only conventions without explanation. Indicate required state accessibly (native `required` / `aria-required`) and validate.
- **Placeholders:** use only as example format or hint when truly helpful; they are not labels or instructions. Keep enough contrast and avoid essential info only in placeholder.
- **Input types and autofill:** use semantic input types (`email`, `tel`, `url`, `number`, `date`, `password`, etc.) and platform autofill/autocomplete tokens (`name`, `email`, `tel`, `street-address`, `postal-code`, `cc-number`, `one-time-code`, etc.) to get correct keyboards and autofill. Use `inputmode` where helpful. Don't block paste (especially password managers/one-time codes); allow users to review and correct autofilled values.
- **Field grouping:** group related fields (e.g. address, payment, personal details) with fieldset/legend or visual + semantic grouping and headings. Grouping helps scanning and screen-reader navigation.
- **Layout:** single-column is usually easiest to scan and complete; use multi-column only where fields are clearly related and ordering is obvious. Place labels above inputs for variable/column widths and mobile. Size inputs proportionally to expected answer (short inputs for short answers). Primary submit action clear and placed at the end of the flow; provide cancel/back paths without losing data.

## Validation and errors

- **Timing:** don't show errors before the user has attempted to answer (avoid aggressive validation while typing); validate on blur or attempted submit, then revalidate (or clear errors) as the user fixes input. For format constraints that are hard to know (password rules), show requirements up front.
- **Inline validation:** provide immediate, field-level feedback where possible; keep error messages next to the field and tied to it programmatically. Avoid blocking input based on partial values unnecessarily.
- **Error messages:** write plain-language messages that state what went wrong, why and how to fix it; include examples for format issues. Avoid technical codes and generic "Invalid input". For multi-field forms, provide an error summary (focusable, at top) that links/scrolls to fields, as well as inline messages.
- **Never rely on colour alone:** pair error styling with text/icon and `aria-invalid`/platform error state. Preserve all entered data when validation fails; never clear the form.
- **Accessible errors:** associate errors with fields (`aria-describedby`, platform error traits), announce on submit (focus error summary or first invalid field; use live regions for async validation), and keep errors reachable by keyboard. Do not remove disabled submit blindly: disabled buttons can hide why an action is unavailable; consider keeping it enabled and validating on submit, or explain disablement.
- **Client and server validation:** validate both for data integrity; server errors should map back to fields and preserve input. Handle network failures without losing data.

## Complex controls

- **Selects and searchable selectors:** use native select for short static option sets; for large/searchable lists use an accessible combobox with filtering, keyboard support, clear empty/loading states, selected state and multi-select chips if needed. Don't require users to scroll hundreds of options without search.
- **Date and time input:** respect locale formats and avoid free-text-only unless robustly parsed; use platform date/time pickers or masked inputs with clear format examples; state time zone when scheduling across zones; handle min/max and invalid/disabled dates. Use multiple fields or picker where a single ambiguous text box would confuse.
- **Password fields:** allow paste and password managers; provide a show/hide toggle (accessible name includes state) and clear requirements; avoid unnecessary rules/complexity; support passkeys/MFA/one-time-code autofill; avoid cognitive-function tests (WCAG 3.3.8). Provide accessible password strength/error guidance rather than colour-only strength bars.
- **File uploads:** use native file dialogs, show accepted formats/size limits before selection, display selected files with name/size, allow removal/replacement, show upload progress/cancel/retry and success/failure per file; support drag/drop as enhancement and keyboard alternative; handle multiple files gracefully; preview images where helpful.
- **Checkboxes/radios/toggles:** use checkbox for independent options, radio for mutually exclusive small sets, toggle/switch for immediate on/off settings (not forms requiring submit unless clearly labelled). Make entire label clickable; group with legends/headings.
- **Multi-step forms:** show progress/step count, allow going back without losing data, keep across steps what has been entered, validate per step only when helpful, summarise before final submission and allow editing from the summary. Save drafts for long forms; avoid unnecessary step breaks.

## Large data-entry workflows

- Organise in logical sections/steps; provide save/draft/autosave, clear status ("Saved"), ability to jump between sections and review/print/export where relevant.
- Use appropriate defaults, copy/duplicate/import features, keyboard navigation and bulk entry grids/tables where users enter repetitive data; support tabbing through cells, paste from spreadsheets where appropriate, undo.
- Minimise redundant entry: reuse previously provided data (WCAG 3.3.7 Redundant Entry), prefill known values, and let users edit them.
- Confirm destructive discards; protect unsaved work on navigation/close; show what will be lost.

## Mobile and keyboard ergonomics

- Pick correct keyboard layouts/input types, use country/region-aware phone/postcode fields, place labels above fields, keep primary action reachable, and scroll focused inputs above the on-screen keyboard.
- Preserve scroll position, input focus and entered data across rotation/backgrounding/interruptions.
- Ensure full keyboard operation: logical tab order, Enter submits appropriately within a form (not accidentally submitting multi-line text areas), Space toggles, arrow keys within radio groups/selects, Escape cancels where safe.
- Make tap targets large enough and spacing adequate; avoid tiny steppers/clear buttons.

## Internationalisation and accessibility considerations

- Accept international phone numbers, addresses, postal codes and names (no assumptions about format/length/script); do not reject valid characters/diacritics/right-to-left text. Use locale-aware formatting/parsing for numbers, dates, currencies; allow comma and period decimal separators where relevant.
- Localise labels, errors, helpers, placeholders, option text, validation messages and date examples. Allow 30–40% text expansion in buttons/fields. Support RTL layouts and logical input alignment.
- Label in Name: the accessible name should include visible label text; placeholders/examples don't replace labels. Focus visible; error announcement; screen reader grouping.

## Sources

- WCAG 2.2: https://www.w3.org/TR/WCAG22/ (error identification 3.3.1, labels 3.3.2, error suggestion 3.3.3, error prevention 3.3.4, redundant entry 3.3.7, accessible authentication 3.3.8)
- WAI-ARIA Authoring Practices Guide — forms patterns: https://www.w3.org/WAI/ARIA/apg/patterns/
- MDN HTML forms guide: https://developer.mozilla.org/en-US/docs/Learn_web_development/Extensions/Forms
- MDN autocomplete attribute: https://developer.mozilla.org/en-US/docs/Web/HTML/Attributes/autocomplete
- GOV.UK Design System — form components: https://design-system.service.gov.uk/components/
- web.dev forms: https://web.dev/learn/forms
- W3C Internationalization — forms: https://www.w3.org/International/questions/

## Addendum — related skills

Also load `content-design` for labels, validation and error wording, `design-patterns` for `inline-validation-with-error-summary`, and `design-validation` for verifying rendered form states across input methods and locales.
