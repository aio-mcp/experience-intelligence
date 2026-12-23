# Semantic HTML and WAI-ARIA

Comprehensive guidance for meaningful web markup and correct ARIA usage. Load with accessibility (and web-design when designing components). Applies to web and hybrid webview interfaces.

## Rule zero: native HTML first

Use native elements according to their actual meaning. Native controls come with keyboard behaviour, focus management, semantics and assistive-technology support that ARIA alone does not provide.

| Need | Use first |
|---|---|
| Page regions | `header`, `nav`, `main`, `aside`, `footer`, `search` (where appropriate) |
| Content sections | `section` with an accessible heading, `article` for self-contained content |
| Headings | `h1`–`h6` in a logical, non-skipping hierarchy (usually one `h1` per page; avoid skipping levels to pick sizes) |
| Click action | `button` (or `input type="button/submit"`) |
| Navigation | `a` with a real `href` |
| Grouped form controls | `form`, `fieldset` + `legend` |
| Control label | `label` associated via `for`/`id` (or wrapping) |
| Disclosure | `details`/`summary` or a button with `aria-expanded` controlling a region |
| Dialog | native `<dialog>` with `showModal()` where supported, or a properly implemented dialog with `role="dialog"`, `aria-modal="true"`, focus trap and focus return |
| Progress | `progress` or `meter` for appropriate cases |
| Lists/tables | `ul`/`ol`/`dl`, `table` with `caption`, `th` (`scope`) and `td` |

Do not use generic containers with click handlers as substitutes for native buttons and links when native elements are appropriate. If you must build a custom widget (e.g. combobox, tabs, tree, grid), follow the WAI-ARIA Authoring Practices Guide pattern and implement its keyboard interaction and states completely.

## The accessibility tree model

Assistive technologies consume an accessibility tree of **roles, names, states/properties and values**. For every interactive element, verify all four:

1. **Role** — what kind of control is this? (button, link, checkbox, heading, dialog…)
2. **Accessible name** — what is it called? (visible label preferred)
3. **State/properties** — checked, expanded, selected, disabled, invalid, current, busy, orientation, value bounds…
4. **Value** — current value for inputs, sliders, spinners, meters.

If the name, role or state changes visually, the accessibility representation must stay synchronised.

## ARIA fundamentals and rules

WAI-ARIA can fill semantic gaps, not repair broken interaction. Core rules:

- Prefer native HTML semantics over ARIA when possible.
- Never add ARIA merely to make markup appear accessible; incorrect ARIA is worse than none.
- Do not assign roles that conflict with native element semantics (e.g. `role="button"` on an `<a href>` without full justification, `role="heading"` on a `button`, `role="textbox"` on an element that cannot be edited).
- Do not use `aria-hidden="true"` on focusable content or on an element containing focusable descendants; either remove it from the tab order/semantics properly or don't hide it.
- Every interactive control needs a meaningful accessible name. Use visible text where possible; `aria-label`/`aria-labelledby` only when visible text is insufficient or the design needs a programmatic name.
- Keep ARIA states synchronised with the actual interface state. ARIA does not create behaviour; JavaScript/CSS and focus management must too.
- Do not use positive `tabindex`. Use native focusable elements and logical DOM order; `tabindex="0"` only for custom interactive elements; `tabindex="-1"` for programmatic focus targets.
- Ensure dynamic content changes are communicated appropriately (live regions, focus management, status messages), not just visually updated.
- Avoid redundant or conflicting roles/labels; test with the accessibility tree and real screen readers.

## ARIA attributes reference

### Naming and description

- **`aria-label`** — provides an accessible name when visible text is absent or insufficient (icon-only buttons, landmarks when there are several). It does not replace visible label text when a visible label exists; if it overrides visible text, voice-control users may not be able to match the visible label (WCAG 2.5.3 Label in Name). Avoid on non-interactive generic containers unless they have an appropriate role.
- **`aria-labelledby`** — points to one or more element IDs whose concatenated text names the element. Prefer it when an existing visible heading/label should serve as the name; ensure IDs exist, are unique and reference visible text. Do not create circular references or include hidden/inappropriate content. If both are present, `aria-labelledby` takes precedence over `aria-label` in the accessible name calculation.
- **`aria-describedby`** — points to one or more IDs providing supplementary description (helper text, error text, instructions) after the name. Keep descriptions concise; do not put essential instructions only in a description if they must be perceived before an error. Ensure IDs exist and are not hidden from assistive tech when needed.

### Visibility and focus-relationship

- **`aria-hidden="true"`** — removes an element and its subtree from the accessibility tree while keeping it rendered. Use for decorative icons/graphics or duplicated visual content that would be noise. Never on focusable or interactive content, and never on an ancestor of focusable elements. Use `aria-hidden="false"` only to explicitly reverse state (rarely needed).
- **`aria-controls`** — identifies the element(s) whose content or state a control affects (e.g. a button controlling an expanded panel, a tab controlling a tabpanel). Support is inconsistent across assistive tech; it complements, never replaces, correct semantics and expanded state. IDs must exist and be unique.
- **`aria-haspopup`** — indicates the control opens a popup (`menu`, `listbox`, `tree`, `grid`, `dialog`). Use with accurate semantics (e.g. menu button, combobox). Do not put `aria-haspopup="menu"` on a control that opens a simple disclosure or a dialog unless it truly matches; ensure the popup follows the corresponding keyboard/focus pattern.
- **`aria-modal="true"`** — marks a dialog as modal so assistive tech can treat outside content as inert. Only valid on dialog-like roles; must be paired with an actual focus trap, inert/disabled background (or `aria-hidden` alternatives handled safely), Escape behaviour and focus return. Do not mark non-modal content as modal.
- **`aria-orientation`** — declares horizontal/vertical orientation for widgets whose behavior depends on it (sliders, scrollbars, tablist, tree, separator — some have implicit defaults). Use when orientation matters for arrow-key expectations. Do not use it as a substitute for layout or keyboard behaviour.

### State and status

- **`aria-expanded`** — indicates whether a controlling element's associated region/menu is expanded or collapsed (`true`/`false`, sometimes omitted for non-expandable items). Use on disclosure buttons, menu buttons, accordions, tree items, comboboxes as the pattern requires. Update whenever state changes; pair with `aria-controls` when helpful.
- **`aria-current`** — marks the current item within a set (`page`, `step`, `location`, `date`, `time`, `true`). Use for active navigation link/location/breadcrumb/step; it is not the same as selection or pressed state. Do not use multiple `aria-current="page"` items in one set.
- **`aria-pressed`** — indicates a toggle button's state (`true`/`false`/`mixed`). Use only on toggle buttons, not on ordinary buttons or links. The accessible name must not change with state in a way that confuses the toggle (e.g. "Mute" with `aria-pressed=true`, not switching name between "Mute" and "Unmute" while also toggling pressed). Update with the state.
- **`aria-selected`** — indicates selection state of tabs, options, rows, grid cells or tree items where selection is part of the widget model. Do not use on controls that do not support selection; for tabs, the active tab has `aria-selected="true"`. Selection is different from focus and from `aria-current`.
- **`aria-checked`** — indicates checked state of checkboxes, switches, radio buttons, `menuitemcheckbox`/`menuitemradio` and options in some patterns (`true`/`false`/`mixed`). Use native `checked` for native inputs; use `aria-checked` on custom controls with appropriate role and keyboard behavior.
- **`aria-disabled`** — communicates that an element is disabled while potentially still focusable (important for discoverability in menus/toolbars). Prefer native `disabled` on form controls unless you intentionally keep focusability for discoverability/instructions; pair with prevention of action and visual disabled state. Do not rely on `aria-disabled` without also blocking activation.
- **`aria-busy`** — tells assistive tech a region is being updated and should not be announced until complete. Use during async updates to live regions/complex widgets when partial intermediate states would be confusing; set back to `false` when done. Do not wrap entire apps unnecessarily.
- **`aria-invalid`** — indicates the value of an input is invalid (`true`/`grammar`/`spelling`). Use after validation, pair with an error message referenced by `aria-describedby` and visible error styling/text; do not rely on red border alone. Do not leave it set after the error is fixed.
- **`aria-required`** — indicates a required field for custom controls; native `required` is preferred on form inputs (and also provides browser validation). If using `aria-required="true"`, ensure validation and visible "required" indication exist; do not use it merely to avoid native validation.

### Live regions and updates

- **`aria-live`** — announces dynamic content changes (`off`/`polite`/`assertive`). Use for status messages, live validation summaries, chat/log updates, toasts where appropriate. Prefer built-in roles (`role="status"` is polite, `role="alert"` is assertive). Keep the live region present in the DOM before changing its content; avoid announcing everything; use `assertive` only for urgent, time-sensitive messages. Don't announce on initial page load unless genuinely alerting.
- **`aria-atomic`** — whether the entire live region is announced as a whole (`true`) or only changed nodes (`false`). Use when partial updates would be confusing or when a summary/status sentence must be read in full (e.g. "3 results available").
- **`aria-busy`** — (see above) combine with live regions/feeds to avoid announcing intermediate DOM churn.
- **`aria-relevant`** (useful partner) — which changes are announced (`additions text removals all`); defaults usually suffice, but logs/feeds may need `additions text`. Do not over-specify without testing.
- For status messages that appear and disappear, ensure the live region exists beforehand and keep messages long enough to be read; avoid toast-only critical errors.

### Values and ranges

- **`aria-valuenow`** — current value for range widgets (slider, spinbutton, progressbar, meter). Must be numeric and updated live; keep within min/max. For progressbar/range roles where `aria-valuenow` is omitted, indeterminate state is implied. Do not put it on roles that don't support it.
- **`aria-valuemin`** — minimum allowed value; defaults depend on role (e.g. 0 for slider); specify explicitly when not default.
- **`aria-valuemax`** — maximum allowed value; specify when not default (usually 100 for progressbar/meter). Ensure min ≤ now ≤ max.
- **`aria-valuetext`** — human-readable text alternative to `aria-valuenow` (e.g. "Medium", "50 percent", "3 of 10"). Use when numeric value alone is unclear or formatted (currency, units, dates). Still keep `aria-valuenow`/min/max accurate for ranges.

### Roles and identity

- **`aria-roledescription`** — provides a localized, human-readable description for a role when the standard role name is not meaningful to end users (e.g. "slide" for a carousel item with `role="group"`). Use sparingly: it replaces the role name announced, so the base role must still be present and meaningful; do not use it to invent new roles/behaviour. Localise its value for each language.

### Other essential ARIA concepts

- **Roles:** `role="status"`, `alert`, `dialog`, `tablist`/`tab`/`tabpanel`, `menu`/`menuitem`, `listbox`/`option`, `tree`/`treeitem`, `grid`/`gridcell`, `switch`, `slider`, `progressbar`, `tooltip`, `navigation`, `main`, `search`. Prefer native equivalents where they exist; some roles are abstract and must not be used directly.
- **`aria-labelledby` for composite widgets/groups:** name a dialog from its heading, a region from its visible heading, a table/group from its caption/label.
- **`aria-errormessage` and `aria-describedby`:** link errors to their field; `aria-errormessage` is newer and support can vary, so visible error text referenced by `aria-describedby` is a robust baseline.
- **`aria-details`, `aria-keyshortcuts`, `aria-owns`, `aria-activedescendant`:** use only for their intended advanced patterns (e.g. combobox/grid active descendant) with careful testing; they do not replace correct focus/state management.

## Keyboard patterns and focus management

Follow APG patterns for composite widgets: roving tabindex (one tab stop in the widget, arrow keys move within), proper Enter/Space activation, Escape to dismiss, Home/End, typeahead where expected. Dialogs: move focus in on open, trap Tab within, make background inert, Escape closes, return focus to trigger. Menus: arrow navigation, typeahead, Escape closes and returns focus; do not put interactive form controls inside `role="menu"` unless following the pattern. Tabs: arrow keys move between tabs, Tab moves into active panel. Accordions: buttons with `aria-expanded` and `aria-controls`; heading around each trigger. Never use `role="application"` casually; it disables screen-reader browse mode and shifts all key handling to you.

## Common mistakes to catch in review

- `div`/`span` click handlers instead of `button`/`a`; missing keyboard support.
- Placeholder used as label; missing associated `label`.
- Icon-only button with no accessible name; duplicate/verbose names.
- `aria-hidden="true"` on focusable element or ancestor of focusable content.
- Incorrect/conflicting roles or nested interactive controls (button inside link, etc.).
- `aria-expanded`/`aria-selected`/`aria-checked` never updated or out of sync.
- `aria-live` region inserted already containing content, or too many assertive live regions.
- Focus lost after dialog/menu closes or DOM removal; unreachable modal; focus escaping modal.
- Positive tabindex breaking natural order; CSS reordering content visually opposite to DOM order.
- Missing headings/landmarks, skipped heading levels, empty links/buttons, vague "click here" links.
- `aria-valuenow` missing/out of range or not updated; `aria-valuetext` absent for formatted values.
- `role="menu"` misused for ordinary site navigation, breaking expected keyboard behaviour.

## Sources

- WAI-ARIA 1.2 specification: https://www.w3.org/TR/wai-aria-1.2/
- WAI-ARIA Authoring Practices Guide (APG): https://www.w3.org/WAI/ARIA/apg/
- MDN ARIA reference: https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA
- MDN HTML elements reference: https://developer.mozilla.org/en-US/docs/Web/HTML/Element
- WCAG 2.2 name, role, value and status messages: https://www.w3.org/WAI/WCAG22/Understanding/name-role-value.html
- Accessible Name and Description Computation (AccName): https://www.w3.org/TR/accname-1.2/
- HTML Living Standard: https://html.spec.whatwg.org/multipage/
