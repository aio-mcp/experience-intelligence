# Interaction Design

Designing how people interact with software over time: affordances, feedback, states, errors, recovery and complete flows. Load with design-foundations; pair with keyboard-interaction, motion-design, forms-and-data-entry or accessibility as required.

## Core concepts

- **Affordance and signifiers:** an affordance is an action the object allows; a signifier makes it discoverable (button shape, label, icon, underline, cursor, visual emphasis). Make important controls look interactive and non-interactive content not look clickable. Avoid affordances with no action ("false affordances").
- **Feedback:** every user action needs an immediate, perceivable response: visual state change, text, sound/haptic where appropriate, or progress. Feedback should confirm what happened and what comes next. Avoid feedback that steals focus or is redundant noise.
- **Mapping:** controls should relate predictably to their effect (position, direction, label, grouping). Natural mappings reduce learning and errors.
- **Constraints:** prevent invalid actions through disabled states, sensible input restrictions, guided steps and validation. Constraints should be understandable, not mysterious.
- **Consistency:** similar controls behave similarly within the product and across the platform. Follow platform conventions and the existing design system.
- **Direct manipulation:** when users drag, resize, reorder or edit directly, provide continuous feedback, clear targets, sensible snap behavior and an accessible alternative (buttons, keyboard controls, menus).
- **Recognition over recall:** keep options visible or readily discoverable; use menus, labels, suggestions, history, recent items and context rather than requiring users to memorise commands or paths.
- **Discoverability:** users should be able to find important actions without prior training. Use conventional placement, clear labels, hints, onboarding and command search where appropriate. Avoid hidden gestures or secret shortcuts as the only path.

## Complete flows, not isolated screens

For every interactive element, answer:

1. **What does it do?** (clear purpose and label)
2. **How does the user discover it?** (placement, signifier, shortcut hint)
3. **How does the user activate it?** (pointer, touch, keyboard, assistive tech)
4. **What feedback is provided?** (immediate state, progress, result)
5. **What happens if it fails?** (error message, recovery path, retry)
6. **Can the user reverse it?** (undo, cancel, confirmation when destructive)
7. **What happens during loading?** (blocking vs non-blocking, optimistic UI with rollback where safe)
8. **How is it communicated to assistive technology?** (role, name, state, live announcements)

If any answer is "not handled", the interaction is incomplete.

## States and transitions

Design and implement:

- default, hover/focus/pressed/selected/expanded/disabled states;
- loading: immediate acknowledgment for short waits, progress indicators for determinable waits, skeletons for structural loading, avoid blocking without reason;
- empty: explain why empty and offer the next useful step (not just an illustration);
- success: clear confirmation without unnecessary interruption; persistent result where useful;
- error: plain-language cause and recovery action, inline where tied to a field, summary/support contact for blocking failures;
- offline/unavailable: graceful behaviour, retry and data preservation where relevant;
- destructive actions: confirmation proportional to risk; prefer Undo over confirmation dialogs for reversible actions.

## Error prevention and recovery

- Prevent errors with clear labels, constraints, sensible defaults, autocomplete and inline guidance.
- Validate at the right time: don't show errors before the user has had a chance to act; revalidate as users fix issues; never discard entered data on failure.
- Write errors that state what happened, why and what to do next, in plain language and at the point of action.
- Provide undo/redo for reversible editing actions; confirm only truly irreversible or high-cost actions.
- When an action partially succeeds, explain what completed and what did not.

## Progressive disclosure

Show the common path and likely options first; reveal advanced or rare options on request through clearly labelled expanders, dialogs, settings pages or secondary views. Progressive disclosure should reduce initial cognitive load without hiding information required to choose safely. Remember preferences for users who routinely use advanced options.

## Microinteractions and motion

Microinteractions provide feedback, teach state changes and add clarity. Use motion with purpose and timing (see motion-design). Avoid animations that delay tasks, distract during concentration or ignore reduced-motion preferences.

## Keyboard and assistive technology as first-class interactions

Do not assume pointer input. Ensure every action has keyboard access where applicable, visible focus, logical order and meaningful accessible names/states. Dynamic updates (loading complete, validation, toasts) must be announced appropriately without overwhelming. See keyboard-interaction and aria-and-semantic-html.

## Interaction evaluation

- Walk through each primary task end to end, including slow network, failure, cancellation and return.
- Check every control's discoverability, feedback, state changes, keyboard path and screen-reader semantics.
- Look for dead controls, ambiguous labels, hover-only affordances, unnecessary confirmations, missing undo and silent failures.
- Check that repeated use becomes efficient (shortcuts, recents, bulk actions, remembered state) while first use remains approachable.

## Sources

- Nielsen Norman Group — 10 Usability Heuristics: https://www.nngroup.com/articles/ten-usability-heuristics/
- W3C WAI-ARIA Authoring Practices Guide: https://www.w3.org/WAI/ARIA/apg/
- Apple HIG: https://developer.apple.com/design/human-interface-guidelines/
- Material Design interaction guidance: https://m3.material.io/
- Microsoft Fluent 2: https://fluent2.microsoft.design/
- WCAG 2.2: https://www.w3.org/TR/WCAG22/

## Addendum — related skills

For AI-driven interactions load `ai-native-interface-design` (intent, generated controls, approval and rollback); for consequential actions load `trust-and-consent-design`; for interface wording load `content-design`; for reusable concrete solutions and common mistakes load `design-patterns` and `design-anti-patterns`.
