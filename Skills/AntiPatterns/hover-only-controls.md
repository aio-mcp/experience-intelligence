# Anti-pattern: Hover-Only Controls

## What it looks like

Actions, menus, tooltips, row controls or information appear only on mouse hover and have no focus/touch/click equivalent; or a hover style is the only affordance for an interactive element.

## Why it harms

- Touch and keyboard users cannot access the control; screen readers may never encounter it if hidden with `display:none`/`visibility:hidden` or absent semantics.
- Hover targets vanish when the pointer moves, making actions hard to discover/activate and inaccessible to motor-impaired users.
- On touch devices hover may stick or never trigger.

## Detection

CSS `:hover`-only reveal; `opacity:0` actions shown on hover; tooltips without focus/Escape; menus that don't respond to click/Enter/Space; touch testing.

## Better approach

Keep important actions visible or expose them through a focusable/clickable menu or button; use `:focus-visible` and `:focus-within` in addition to hover; make tooltips keyboard-triggerable, hoverable and dismissible (Escape); ensure touch targets. Prefer inline/visible actions where feasible. See `interaction-design`, `keyboard-interaction`, `mobile-design`; pattern `command-palette`, `accessible-data-table`.
