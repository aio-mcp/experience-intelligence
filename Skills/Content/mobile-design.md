# Mobile Design

Touch-first mobile interaction and design principles for phones, tablets and other handheld devices. Load with design-foundations, interaction-design and accessibility; load apple-design-philosophy for iOS/iPadOS or consult Material Design/Android guidance for Android.

## Touch-first interaction

Mobile is not a smaller desktop interface. Design around direct touch, limited screen space, variable context, interruptions and one-handed reach.

- **Touch target sizing:** make targets comfortably large and spaced. Baseline: WCAG 2.5.8 minimum 24×24 CSS px; Apple recommends 44×44 pt; Material/Android recommends 48×48 dp (with at least 8dp spacing where possible). In dense lists, make the whole row tappable rather than only a tiny icon.
- **Thumb reachability:** place primary frequent actions in comfortable thumb zones (bottom of screen especially on large phones); put destructive or infrequent actions out of accidental reach (e.g. top corners) or behind confirmation/undo. Consider reachability on both left/right hands; do not rely on one-handed use as the only option.
- **Gestures:** use standard platform gestures (tap, long press, swipe, pinch) where they are familiar. Every gesture needs an understandable, discoverable alternative via visible controls or menus; critical functionality must never depend exclusively on an undocumented/custom gesture. Provide feedback during drag/swipe and cancel affordance.
- **Direct manipulation:** scroll lists with momentum, swipe actions with clear thresholds and Undo, pull-to-refresh only where users expect it and with visible progress. Avoid tiny hit areas, accidental taps and gestures that conflict with OS back/home gestures.
- **Touch feedback:** immediate visual pressed state; haptics for meaningful events (success, warning, snap) and settings to disable; sounds only when appropriate and respectful of silent mode.

## Layout, safe areas and orientation

- **Safe areas and system insets:** respect notches, Dynamic Island, rounded corners, home indicator, status bars, navigation bars and on-screen keyboards via safe-area insets. Never place interactive content or essential text under cutouts/system UI.
- **Portrait and landscape:** support both where the task benefits; reflow rather than stretch. Handle split screen, foldables, tablets and dynamic window sizes on iPadOS/Android large screens.
- **Responsive navigation:** choose by hierarchy and platform: bottom tabs for 3–5 top-level destinations; navigation drawer/sidebar for more or on tablets/landscape; stacks for drill-down; modals/sheets for focused tasks. Keep tab bar labels visible and icons recognisable; active destination clearly indicated.
- **Content density:** avoid cramming desktop tables/sidebars into small screens; prioritise primary content and actions, use progressive disclosure and detail screens.
- **Fixed elements:** headers and bottom bars must not obscure content or focused inputs; account for keyboard/insets; allow content to scroll under translucent bars with proper inset padding.

## Mobile forms and input

- Use the right keyboard/input type (email, URL, number, telephone, or date picker) and autofill hints (`autocomplete`, platform autofill) to reduce typing.
- Keep labels visible above fields; do not use placeholder as label. Use appropriate field grouping, sensible defaults and minimal required fields.
- **On-screen keyboards:** ensure focused fields scroll into view above the keyboard; keep primary action reachable; dismiss keyboard on scroll/submit where appropriate; handle keyboard appearance without layout jumps.
- Use native pickers/selectors for dates, times, options and files where available; make searchable selectors for long lists.
- Validate inline with clear error text near the field, announce errors and preserve input; avoid premature validation while typing.
- Large data-entry on mobile: break into short steps with progress, save drafts, avoid requiring precise pointer work.

## Device capabilities and platform integration

- **Camera, sensors, location, notifications:** request permissions at the moment of need with a clear, honest explanation; degrade gracefully if denied; never block core functionality unnecessarily. Explain why before triggering a system prompt.
- **Haptics:** enhance confirmation/warning/physical feedback subtly; respect system settings.
- **Notifications:** ask for permission in context, make them useful and controllable, deep-link to the relevant screen, avoid using notifications for marketing without consent.
- **Offline and intermittent connectivity:** design offline states, retry, cached content, queued actions and conflict handling; never lose drafts. Clearly distinguish cached/stale data and sync state.
- **Battery and performance:** minimise background work, location polling, heavy animations and large asset loading; respect Low Power Mode; keep interactions smooth on mid/low-end devices.
- **Permissions and privacy:** use the narrowest permission/data scope; explain access; use platform photo pickers; avoid requesting all permissions at launch.
- **Interruptions and lifecycle:** preserve state across backgrounding, phone calls, notifications, rotation, low memory and process termination; restore scroll/editing context where possible. Handle incoming interruption without losing input.
- **Accessibility on touch devices:** support screen readers (VoiceOver/TalkBack) with logical focus order, accessibility labels/hints/traits, adjustable text sizes (Dynamic Type/font scale), reduce motion, high contrast, switch access, voice control and sufficiently large targets. Ensure custom gestures have accessible actions/alternatives.

## Platform conventions

- **iOS/iPadOS:** follow Human Interface Guidelines: tab bars vs sidebars, navigation stacks, sheets, swipe-back, large titles, SF Symbols, context menus, Dynamic Type, safe areas. On iPad, support multitasking and pointer/keyboard where relevant.
- **Android:** follow Material Design 3 and Android guidance: material components, edge-to-edge with insets, system back gesture/button behaviour, bottom navigation, navigation drawer, TalkBack semantics, 48dp targets, notification channels, predictive back where applicable.
- **Cross-platform:** share structure and brand, but adapt navigation, controls, back behaviour, permissions and typography to each platform. Do not force one platform's look onto another unless there is a deliberate documented reason.

## Mobile evaluation

- Can every primary task be completed one-handed where reasonable?
- Are targets large/spaced enough and free from accidental gesture conflicts?
- Do layouts handle safe areas, keyboard, orientation, split screen and large text?
- Are gestures optional alternatives available and discoverable?
- Does the app behave gracefully offline, on interruption and after backgrounding?
- Are permissions requested contextually and explained?
- Does it respect platform conventions and accessibility (screen reader, text scaling, motion reduction)?

## Sources

- Apple Human Interface Guidelines: https://developer.apple.com/design/human-interface-guidelines/
- Material Design 3: https://m3.material.io/
- Android design & plan: https://developer.android.com/design
- Android accessibility: https://developer.android.com/guide/topics/ui/accessibility
- Android touch target guidance: https://support.google.com/accessibility/android/answer/7101858
- WCAG 2.2 target size, orientation and pointer gestures: https://www.w3.org/WAI/WCAG22/quickref/
- Apple accessibility: https://developer.apple.com/accessibility/

## Addendum — related skills

Also load `content-design` for concise mobile labels, errors and permission copy, and `design-validation` for testing rendered mobile layouts, text scaling and platform behavior.
