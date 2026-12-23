# Desktop Application Design

UX and UI guidance for native desktop applications, including workspace-oriented professional tools. Load with design-foundations, interaction-design, keyboard-interaction and accessibility. Load responsive-design for resizable/dynamic window behaviour and apple-design-philosophy when targeting macOS.

## Desktop is not a website in a window

Desktop applications live inside resizable OS windows with native chrome, menus, multi-window workflows and keyboard conventions. Respect the platform's expectations where appropriate: window controls, menu bars, standard shortcuts, file pickers, drag and drop, context menus and system notifications. A web app packaged in a window can still follow desktop conventions where users expect them — but do not mimic another OS's chrome unnecessarily.

## Core desktop conventions and patterns

- **Native conventions:** follow the target OS (macOS, Windows, Linux desktop environment) for title bars, window controls, menu placement, settings/preferences naming, keyboard shortcuts, context menus and system integration. Users should not have to relearn basic operations.
- **Window management:** support resizing, minimising, maximising/zooming and restoring; remember size, position and screen when appropriate; clamp restored windows to visible displays. Do not open every dialog as a new top-level window unless it is a genuine document/task window.
- **Menus and menu bars:** expose commands through standard menus (File, Edit, View, Window, Help or platform equivalents) with accelerators, checkbox/radio menu items for state and clear enable/disable states. On macOS use the global menu bar; on Windows/Linux use the window menu bar or an appropriate app menu. Menus aid discoverability and can be searched; don't hide all commands in custom widgets.
- **Toolbars and command bars:** keep frequent actions visible with labels/tooltips and keyboard shortcuts; avoid overcrowding. Make toolbars context-sensitive to the active document/selection while keeping core actions stable. Allow hiding/customising where professional users benefit.
- **Navigation panels and sidebars:** use sidebars for stable navigation (spaces, sections, libraries, files), inspectors for properties of the selection, and panels for secondary tools. Keep a clear distinction between navigation sidebars and context inspectors.
- **Dialogs and modal windows:** reserve modals for focused, blocking decisions or short tasks. Use non-modal panels/popovers for ongoing adjustment. Dialogs should have a clear title, concise content, obvious primary/secondary actions, Escape to cancel (unless destructive confirmation), and focus moved into the dialog and restored on close. Destructive confirmations should name the consequence and make safe choice clear; prefer Undo for reversible actions.
- **Context menus:** expose relevant actions for the clicked target, consistent with menu conventions (accelerators, disabled state). Never make a context menu the only route to a core action; provide keyboard access (e.g. Shift+F10 / menu key / Control-click) and a visible alternative. Avoid hiding unrelated global commands in context menus.
- **Tabs and document interfaces:** support clear active-tab indication, close controls with dirty-state protection, keyboard switching, middle-click/close conventions where platform-appropriate, and sensible overflow when many tabs are open. Consider document tabs, single-document windows and split views based on how users work concurrently.
- **Multi-window workflows:** allow opening documents/tasks in separate windows where users compare or move between them; reflect active window state, share state appropriately and avoid duplicate-conflict surprises. Remember per-window layout where useful.
- **Drag and drop:** provide clear drag affordances/preview, valid drop indicators, cancellation, and keyboard/context-menu alternatives for every drag operation. Support dropping files/folders from OS file managers where expected; handle invalid drops gracefully.
- **Keyboard-first interaction:** every command should be reachable by keyboard, with visible focus, logical tab order, standard shortcuts, menu accelerators and optional command palette. See keyboard-interaction for details.
- **Shortcuts and command palettes:** implement platform-standard shortcuts consistently and discoverable shortcuts for app-specific commands; a searchable command palette is valuable in complex tools (see keyboard-interaction).
- **Docking and panel layouts:** professional tools may allow docking, floating, resizing, collapsing and rearranging panels. Provide sensible defaults, reset-layout ability, persistence and constraints (min sizes, no lost panels off-screen). Avoid forcing layout management on casual users.
- **Resizable workspaces:** draggable splitters with visible affordances and keyboard alternatives, sensible min/max sizes, remembered sizes and graceful behaviour on small windows. Do not let panes collapse into unusable slivers.
- **Preferences/settings:** distinguish common options from advanced ones; searchable settings for complex apps; sensible defaults; apply changes predictably (immediate vs on save indicated); provide reset-to-default. Avoid scattering the same setting across multiple places.
- **Notifications and status indicators:** use OS notifications for background events when appropriate and in-app status (progress, sync state, saved/unsaved, connection) within the window. Avoid noisy notifications; make persistent status discoverable and accessible.
- **File pickers and file management:** use native file dialogs where possible for platform integration (recent locations, cloud providers, permissions). Support drag/drop, keyboard entry, sensible default directories and clear file-type filters. For app-managed libraries, still allow predictable import/export.
- **Undo/redo:** support for editing operations with clear labels when possible ("Undo Move"), history per document and standard shortcuts. Multi-step actions should undo as a coherent unit where users expect it. Don't make destructive operations undoable only via modal confirmation.
- **Autosave and recovery:** save work continuously or on a predictable schedule for documents; communicate save state clearly; keep recoverable versions after crashes; warn about unsaved changes when closing only when necessary and distinguish saved autosaves from committed saves. Never lose user work silently.
- **Long-running operations:** show determinate progress when duration is known and indeterminate progress with descriptive status when not; let users continue other work where safe; support cancellation; report partial completion/failure; don't freeze the UI thread.
- **Background tasks:** provide a visible, low-noise activity area with progress, completion/failure details and retry. Background work should not steal focus or block unrelated editing.
- **Multi-monitor considerations:** restore windows to valid display bounds; handle display changes (disconnect/reconnect, scale changes), windows spanning screens, modals appearing on the right screen and per-monitor DPI. Remember layouts without trapping windows off-screen.
- **High-DPI displays:** use vector icons/assets, correct scaling, crisp text rendering and appropriately sized hit targets; test common scaling factors (100%, 125%, 150%, 200%) on Windows and Retina displays on macOS.
- **Native platform integration:** use system fonts/controls where appropriate, OS dark/light theme and accent colour support, share sheets, notifications, file associations, protocols/URIs, update mechanisms, accessibility APIs and platform menu conventions. Do not fight the OS look without a clear brand reason.

## Workspace-oriented professional applications

Complex professional tools (IDEs, creative software, engineering tools, data editors, monitoring consoles) need power without an overwhelming first run:

- **Persistent workspaces:** preserve open documents, layout, panel sizes, scroll/cursor state and filters across sessions where safe. Make restoration predictable and allow deliberate reset.
- **Customisable layouts:** provide well-designed default layouts/roles (e.g. editing, debugging, reviewing) plus panel visibility/resizing/docking. Persist user choices per workspace where possible, and expose Reset Layout.
- **Panels and inspectors:** separate navigation (where things are) from inspectors/property editors (what the selected thing is) and output/console/logs. Contextual inspectors should clearly identify the current selection and handle multi-selection explicitly.
- **Context-sensitive toolbars:** update available tools with the active context, but keep primary actions stable and disabled/marked states understandable (explain why unavailable where useful).
- **Command search / command palette:** a first-class quick launcher for commands, files, symbols, settings and navigation; see keyboard-interaction for required features.
- **Keyboard shortcuts:** provide broad coverage for frequent actions, show shortcuts in menus/tooltips and allow remapping/customisation where conflicts or user preference demand it. Never make shortcuts the only way to do something.
- **Multi-document workflows:** support concurrent documents/tabs/splits, clear dirty/saved indicators, navigation history and state restoration.
- **Property editors:** show current values clearly, distinguish mixed/multiple values, validate inline, support reset and keyboard entry; avoid applying invalid values silently.
- **Hierarchical navigation:** file trees and outlines should support expand/collapse, keyboard navigation (arrows), type-to-find, context actions, multi-select, rename inline with validation and clear current selection. Lazy-load large trees without losing state.
- **Contextual actions:** surface common actions in context menus, toolbars and inline controls at the point of use; keep them consistent with global menus and accessible via keyboard.
- **Tool discovery:** complex tools need progressive onboarding: obvious primary workflow, tooltips with shortcuts, command palette, "what's new" when needed, optional advanced panels. Do not require reading a manual before doing something useful.
- **User-customisable workflows:** keybindings, layouts, toolbar visibility, themes/density and recent/favourite actions should be adjustable where it materially helps, with safe defaults and reset.

## Evaluation

- Does it respect the target OS's window, menu, shortcut, file and notification conventions?
- Can every action be reached by keyboard, and are shortcuts discoverable?
- Are destructive actions protected appropriately while reversible actions support Undo?
- Does the app handle resizing, small windows, multiple monitors and DPI scaling?
- Are long-running tasks non-blocking, cancellable and clearly reported?
- Can a first-time user accomplish something useful quickly, while experts have efficient workflows?
- Is layout/state persisted and recoverable after restart/crash?
- Are accessibility APIs/screen readers, high contrast and text scaling supported?

## Sources

- Apple Human Interface Guidelines: https://developer.apple.com/design/human-interface-guidelines/ (macOS section: https://developer.apple.com/design/human-interface-guidelines/designing-for-macos)
- Microsoft Windows app design: https://learn.microsoft.com/windows/apps/design/ and Fluent 2: https://fluent2.microsoft.design/
- WinUI 3 documentation: https://learn.microsoft.com/windows/apps/winui/winui3/
- GNOME Human Interface Guidelines: https://developer.gnome.org/hig/
- KDE Human Interface Guidelines: https://develop.kde.org/hig/
- WCAG 2.2: https://www.w3.org/TR/WCAG22/
- Apple accessibility: https://developer.apple.com/accessibility/
- Microsoft accessibility: https://www.microsoft.com/accessibility

## Addendum — related skills

Also load `information-architecture` for complex application navigation and user mental models, `design-validation` for rendered visual/responsive verification, `content-design` for menus, dialogs and error copy, and `design-patterns` / `design-anti-patterns` for established desktop patterns and common defects.
