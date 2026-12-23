# Design Anti-Patterns

Common design mistakes, why they are harmful and what to do instead. Load with design-foundations, accessibility and design-validation when reviewing an existing interface or diagnosing usability/accessibility defects. Anti-patterns are diagnostic lenses, not a substitute for evidence or context: confirm the problem in the rendered product and choose the replacement pattern that fits the task.

## How to use

1. Inspect the actual rendered UI, accessibility tree, keyboard flow and user context.
2. Match observed symptoms to an anti-pattern document loaded as a reference.
3. Explain the user impact and the mechanism of failure, not just "this is bad".
4. Replace with the related pattern or established platform convention; verify with keyboard, screen-reader, responsive and visual checks.
5. Record unresolved cases where constraints prevent the ideal fix and the mitigation used.

## Bundled anti-patterns

| Anti-pattern document | Symptom | Prefer |
|---|---|---|
| `clickable-div-for-button` | Generic container with click handler instead of native button/link; missing keyboard, role, focus or disabled semantics | Native `button`/`a` with correct semantics; custom widget only with full APG behaviour |
| `placeholder-as-label` | Placeholder used as the only field label; label disappears on typing, low contrast, screen-reader/autofill confusion | Persistent visible `<label>` plus optional short example placeholder/helper text |
| `color-only-status` | Error/success/selection communicated only by red/green or colour change | Text/icon/shape/pattern plus colour and semantic state (`aria-invalid`, status message) |
| `hover-only-controls` | Actions, menus or information available only on mouse hover | Visible/focusable controls or keyboard/touch-accessible menus and tooltips |
| `confirmation-overload` | Confirmation dialogs for routine reversible actions, training users to click through | Undo/recovery windows and specific confirmation only for costly/irreversible actions |
| `silent-agent-action` | An AI/agent performs consequential actions without preview, approval, feedback or rollback | Plan preview, risk-proportional approval, progress, permission boundaries, undo/audit |
| `chatbot-navigation-mirror` | Conversational UI reproduces the whole application's navigation tree instead of task-relevant controls | Intent-first conversation + minimal generated UI; expose only what the current task requires |
| `spinner-without-progress-or-failure` | Generic indefinite spinner for long tasks with no stage/progress, cancel or failure recovery | Immediate status, staged/determinate progress when known, cancel/retry and clear failure reporting |
| `modal-for-everything` | Modals used for routine information, navigation or long multi-step tasks, blocking context and users | Inline panels, pages/routes, popovers or drawers; modal only for focused interruption/confirmation |
| `misleading-chart-axis` | Truncated bar baseline, inconsistent scales, dual axes without justification, 3D/area distortion or cherry-picked range | Honest scales/units, zero baseline for bars/areas, clear labels/sources and accessible table alternative |

## Cross-cutting anti-patterns to watch for

- Designer/developer jargon or internal names in user-facing text; vague "Continue"/"Error" copy (see `content-design`).
- Organising navigation around internal modules rather than user mental models (see `information-architecture`).
- Unlabelled icon-only controls, missing focus, unhandled loading/empty/error states or data loss on failure.
- Colour/contrast failures, keyboard traps, missing live announcements and motion ignoring reduced-motion preferences.
- Patterns applied without their accessibility/behaviour requirements (e.g. a visually styled dialog with no focus trap).

## Anti-pattern documents vs patterns

Each anti-pattern document lists: what it looks like, why it harms users, how to detect it in review/testing, the replacement approach and related patterns/skills. Use alongside `design-patterns` and `design-validation`.
