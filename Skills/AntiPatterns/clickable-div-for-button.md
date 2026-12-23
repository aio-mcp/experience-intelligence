# Anti-pattern: Clickable `div` / `span` for a Button or Link

## What it looks like

A `<div>` or `<span>` with `onClick`/event listener styled as a button/link, without native semantics, keyboard handling, focusability or correct role/state.

## Why it harms

- Not keyboard operable by default (Tab/Enter/Space) and may be invisible to assistive technology.
- Lacks built-in pressed/disabled/expanded state, link navigation, context menu and accessibility contract.
- Often has no accessible name or misleading role, and can nest interactive controls illegally.

## Detection

Inspect DOM/accessibility tree: controls missing from tab order, missing role/name, no Enter/Space activation, `cursor:pointer` on non-interactive elements, `<div onclick>`.

## Better approach

Use `<button>` for actions and `<a href>` for navigation with real URLs. Style native controls; if an anchor is used as a button or vice versa, fix semantics. For genuinely custom composite widgets, follow the full WAI-ARIA APG pattern (role, states, keyboard, focus) and test with AT. See `aria-and-semantic-html`, `keyboard-interaction`, pattern `accessible-modal-dialog` (for real buttons in dialogs), and `accessible-data-table`.
