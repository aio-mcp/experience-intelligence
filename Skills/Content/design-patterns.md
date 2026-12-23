# Design Patterns

Reusable, established solutions to recurring interface problems. Patterns sit between principles and implementation: they describe a proven structure, when to use it, required behaviour, accessibility expectations and how to validate it. Load with design-foundations and the relevant domain skill; inspect the project's existing components/design system before applying or inventing a pattern.

## How to use this library

1. Identify the recurring problem and its context (platform, input methods, risk, frequency).
2. Check whether the project already has a component/pattern that solves it — reuse and extend before introducing a new one.
3. Load `design-patterns` to receive the bundled pattern documents as references. Select the pattern whose **use when** conditions match.
4. Adapt the pattern to the product's tokens, content, locale and platform conventions; do not copy markup/styles blindly or cargo-cult a pattern from another product.
5. Verify keyboard/screen-reader behaviour, responsive layout, long/localised content, error/edge states and visual rendering. Patterns are starting points for validation, not guarantees.

## Bundled patterns

| Pattern document | Use when |
|---|---|
| `accessible-modal-dialog` | A task must interrupt the current flow in a contained overlay (confirmation, focused form, detail), and focus/background must be managed correctly |
| `command-palette` | A complex/professional app has many commands or destinations and keyboard users need fast, searchable access with shortcut hints |
| `clarifying-question-card` | An AI/agent needs missing information before acting; present a focused question with sensible options and free-form input without interrogating |
| `agent-action-preview-and-approval` | An agent is about to perform a consequential, external, costly or hard-to-reverse action and must show its plan and obtain explicit approval |
| `generated-review-form` | An agent has gathered configuration/fields through conversation and should confirm only the decisions that need user review, with an option to open the full form |
| `undo-with-recovery-window` | An action is easily reversible; perform it with clear feedback and a visible time-limited Undo/recovery path instead of a confirmation dialog |
| `inline-validation-with-error-summary` | A form needs field-level validation plus a focusable summary that helps users find and fix every error without losing data |
| `empty-state-with-next-action` | A collection/view has no items, or search/filter returns none; explain why and offer the next useful action or reset |
| `master-detail-inspector` | Users scan a list/tree and inspect/edit properties of the selected item in a side/detail panel while preserving context |
| `accessible-data-table` | Tabular data needs sortable headers, selection, row actions, responsive overflow and keyboard/screen-reader accessibility |

## Pattern anatomy

Each pattern document covers: problem/context, when to use (and when not), solution/anatomy, interaction and keyboard behaviour, accessibility and internationalisation requirements, responsive/edge cases, validation checks and related patterns/anti-patterns. If a pattern conflicts with platform HIG/Material/Fluent conventions, follow the platform unless there is a clear, documented reason.

## Anti-patterns

Load `design-anti-patterns` when reviewing or debugging an existing interface to recognise common failures (clickable `div`s, placeholder-as-label, colour-only status, hover-only controls, confirmation overload, silent agent actions, chatbot navigation mirror, spinner-without-progress, modal-for-everything, misleading chart axes) and the established replacement pattern.

## Maintaining this library

Add a pattern only when it solves a recurring problem with a validated solution; record context/limitations, accessible alternatives and links to authoritative sources. Update/retire patterns when platform guidance or the design system changes.
