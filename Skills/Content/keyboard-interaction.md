# Keyboard Interaction and Shortcuts

Keyboard interaction is a first-class design consideration, especially for desktop, web and professional applications. Load with design-foundations and interaction-design; pair with desktop-design and accessibility.

## Principles

- Every core task should be operable without a pointer where the platform supports keyboard input.
- Follow platform conventions before inventing shortcuts. Users bring strong expectations from their OS and other applications.
- Make shortcuts discoverable (menus, tooltips, help, command palette, settings) and provide a non-shortcut route to every action.
- Preserve predictable focus order and visible focus at all times. Keyboard access should feel like a well-designed primary input, not a fallback.

## Common shortcuts and conventions

| Shortcut | Common purpose |
|---|---|
| Ctrl/Cmd + C | Copy |
| Ctrl/Cmd + X | Cut |
| Ctrl/Cmd + V | Paste |
| Ctrl/Cmd + Z | Undo |
| Ctrl/Cmd + Shift + Z (also Ctrl + Y on Windows) | Redo in many applications |
| Ctrl/Cmd + A | Select all |
| Ctrl/Cmd + S | Save |
| Ctrl/Cmd + F | Find |
| Ctrl/Cmd + P | Print in many applications |
| Ctrl/Cmd + Shift + P | Command palette in VS Code and similar tools |
| Ctrl/Cmd + N | New document or window |
| Ctrl/Cmd + O | Open |
| Ctrl/Cmd + W | Close tab or document |
| Ctrl/Cmd + Tab | Switch tabs or documents (OS behaviour varies) |
| Alt + Tab / Cmd + Tab | Switch applications |
| F1 | Help in applications that adopt this convention |
| F5 | Refresh or run, depending on application |
| Escape | Cancel, dismiss or exit the current interaction |
| Enter | Confirm or activate the focused control |
| Space | Activate many focused controls |
| Tab / Shift + Tab | Move keyboard focus |

These are conventions, not universal guarantees. Shortcuts vary between operating systems and applications. Research the target platform's current conventions (Apple HIG keyboard guidance, Windows app design, GNOME/KDE HIG) and the host framework's defaults before assigning keys. On macOS use Command as the primary modifier and respect standard text-editing bindings; on Windows/Linux use Ctrl/Alt and standard menus; in browsers avoid overriding shortcuts reserved by the browser/OS unless the app can legitimately capture them (e.g. fullscreen editor) and provide an escape.

## Focus and keyboard operation

- **Logical tab order** follows visual/DOM order. Do not use positive `tabindex`; avoid CSS reordering that breaks reading order.
- **Visible focus indicators** must be clearly visible on every background and state. Never remove `outline` without an equally visible custom focus style. Ensure focus is not obscured by sticky headers/footers (WCAG 2.4.11) and meets focus appearance guidance where applicable.
- **Skip links / bypass blocks:** provide a way to skip repeated navigation to reach main content quickly.
- **Modal focus management:** move focus into a dialog on open, trap Tab/Shift+Tab within it (unless non-modal), make background inert, allow Escape to close (non-destructive) and return focus to the invoking element on close.
- **No keyboard traps:** users must be able to move focus away from any component using standard keyboard commands. If a temporary trap is required (modal), Escape/close must release it.
- **Roving tabindex:** composite widgets (tabs, toolbars, menus, trees, grids, radio groups) should have one tab stop and arrow-key movement among items, following the APG pattern for that widget.
- **Arrow keys:** use within composite widgets where expected; do not hijack arrow keys for global shortcuts when a text field or scrollable region has focus.
- **Escape / Enter / Space:** Escape cancels/dismisses overlays; Enter submits in forms or activates the default action; Space activates buttons/checkboxes/radios and scrolls when not on an interactive control. Follow platform and widget pattern semantics.
- **Type-ahead/type-to-find:** helpful in menus, selects and hierarchical lists; do not conflict with text input.
- **Shortcuts inside text fields:** don't trigger single-letter global shortcuts while typing unless the app deliberately uses a non-text-entry mode (e.g. game/editor modes with clear indication).
- **Focus restoration:** closing menus, popovers, dialogs, drawers or deleted items should place focus somewhere sensible (trigger or nearest logical item).

## Command palettes

A command palette is a searchable, keyboard-invoked launcher for actions and/or navigation. It is especially useful in IDEs, creative applications, developer tools, professional desktop software and complex configuration interfaces where menus and toolbars cannot expose everything efficiently.

Use one when it solves a real discoverability or efficiency problem, not for novelty. A good command palette:

- is quick to invoke with a discoverable shortcut (e.g. Ctrl/Cmd+Shift+P or Ctrl/Cmd+K), shown in menus/tooltips/onboarding;
- supports search over clear, action-oriented command names and keywords; shows categories/grouping when helpful;
- shows keyboard shortcut hints next to commands and lets users execute with Enter;
- supports full keyboard navigation (up/down, Home/End, Escape to close, Tab where appropriate);
- handles context: shows applicable commands for the current selection/mode, disables or explains unavailable ones, and can also surface navigation (files, settings, recent items);
- shows recent/frequently used commands where useful and remembers preference;
- respects accessibility semantics (combobox/listbox pattern, names/roles/states, live result counts) and returns focus correctly on close;
- never replaces textual menus/buttons entirely; it complements them.

## Shortcut system design

- Keep a single registry/map of shortcuts to avoid conflicts; detect duplicates and platform-reserved combinations.
- Use familiar keys for common actions; allocate single-letter or chorded shortcuts for high-frequency expert actions only where they will not interfere with text entry.
- Show shortcuts in menus, tooltips, hover hints and documentation. Offer a keyboard shortcuts help sheet (often `?` or platform help shortcut).
- Support remapping/customisation in apps where users have many shortcuts or accessibility needs; allow reset to defaults and warn on conflicts. Persist user bindings.
- Indicate mode/context where shortcuts differ (e.g. editing vs navigation); make mode visible.
- On web, ensure shortcuts don't hijack browser/AT shortcuts (e.g. Ctrl/Cmd+L, T, W, N, Tab, F6) and respect `accesskey` sparingly (it varies by platform and can conflict). Prefer app-level key handling with focus-aware guards.
- For games/global apps, allow remapping and account for keyboard layout differences (use physical key codes where appropriate); document controls in-game.

## Keyboard testing checklist

- Tab through the entire app: logical order, visible focus, no traps, skip link works.
- Operate every control with Enter/Space/arrows as appropriate, including menus, tabs, dialogs, pickers, drag alternatives and custom widgets.
- Check shortcut conflicts with OS/browser/AT; verify shortcuts are disabled/ignored during text entry where needed.
- Confirm focus is managed on navigation/route change, dialog open/close, deletion and async updates.
- Verify tooltips/hover-only content is available on focus and dismissible with Escape.
- Test with screen readers and keyboard only; ensure custom widgets expose proper roles/states.

## Sources

- WAI-ARIA Authoring Practices Guide keyboard patterns: https://www.w3.org/WAI/ARIA/apg/patterns/
- WCAG 2.2 keyboard, focus and bypass criteria: https://www.w3.org/WAI/WCAG22/quickref/
- Apple HIG — Keyboards and input: https://developer.apple.com/design/human-interface-guidelines/inputs
- Microsoft Windows app design — keyboard interactions: https://learn.microsoft.com/windows/apps/design/input/keyboard-interactions
- Microsoft Fluent 2: https://fluent2.microsoft.design/
- GNOME HIG keyboard interaction: https://developer.gnome.org/hig/guidelines/keyboard.html
- MDN keyboard-navigable JavaScript widgets: https://developer.mozilla.org/en-US/docs/Web/Accessibility/Guides/Keyboard-navigable_JavaScript_widgets
