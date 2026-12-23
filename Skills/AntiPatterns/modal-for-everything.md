# Anti-pattern: Modal for Everything

## What it looks like

Routine information, navigation, long workflows, settings or read-only details are shown in blocking modal dialogs; multiple modals stack; dismiss buttons are hidden or Escape disabled.

## Why it harms

- Blocks context and navigation; users cannot compare with what's underneath or continue other work.
- Long/large content in a modal becomes cramped, scroll-heavy and hard on mobile/small viewports.
- Focus-trap bugs, stacked overlays and lost context create accessibility failures; overuse makes important modals indistinguishable from noise.

## Detection

Modals for details/help/settings/app navigation; nested/stacked dialogs; disabled Escape/close on non-destructive content; content taller than viewport with unreachable actions.

## Better approach

Use inline expansion, dedicated pages/routes, side panels/drawers, popovers or split views according to task/context. Reserve modals for focused, short, blocking decisions or confirmations; implement proper accessible dialog semantics (title, focus move/trap/return, Escape, background inert, labelled actions). See `interaction-design`, `desktop-design`, `accessibility`; pattern `accessible-modal-dialog`.
