# AI-Native and Agentic Interface Design

Designing interfaces for AI agents, LLMs and intent-driven systems where the user expresses an outcome, the system works out how to achieve it, and an interface is generated or adapted when interaction or visualisation is useful. Load with design-foundations, interaction-design, content-design and trust-and-consent-design; add accessibility, forms-and-data-entry, data-visualisation or platform skills as needed.

## Core principle

**An AI interface should expose the information and controls necessary for the user's current task, not reproduce an entire application's navigation structure.**

Traditional UX assumes a user navigates an application, finds a function and operates it. AI-native interaction adds another model: the user states an intent, the agent plans and acts, and the interface surfaces only the decisions, evidence and controls required now.

Example: instead of presenting a 15-field configuration screen, the agent can establish configuration through conversation, apply sensible defaults, and generate a small review interface containing only the decisions that require confirmation — with an option to open the full form when the user wants it.

## Choose the right interaction modality

Do not assume every need becomes a chat or a screen. Evaluate:

| Modality | Strong when | Risks |
|---|---|---|
| Conventional screen/dashboard | Repeated, predictable tasks; spatial or visual work; comparison; precise editing; status monitoring | Rigid flows; unnecessary navigation for one-off intents |
| Command palette / search | Experts know roughly what they want; many commands or destinations exist | Poor discoverability for novices; weak for complex decisions |
| Conversational / intent-driven | Open-ended goals, setup, explanation, synthesis, multi-step work across systems | Ambiguous intent; long transcripts; hard comparison; user may not know capabilities |
| Generated form / review interface | Decisions need explicit confirmation; structured input; high-stakes review; comparing options | Inconsistent UI if unconstrained; accessibility/validation must be guaranteed |
| Direct agent execution (no bespoke UI) | Low-risk, reversible, clearly scoped actions with visible status and undo | Perceived loss of control; silent failure; trust erosion if unexpected |

The best interface may use several modalities in one flow. Sometimes the best interface is a dashboard, sometimes a command palette, sometimes a generated form, and sometimes simply the user asking and the agent doing it with clear feedback and consent.

## Conversational versus traditional navigation

- **Conversation** excels when the user knows an outcome but not the path, when requirements are ambiguous, or when work spans several subsystems. It struggles with spatial tasks, browsing large option spaces, dense comparison, precise parameter editing and repeated high-frequency actions.
- **Traditional navigation** remains better for stable, spatial, browsable or expert work with predictable controls. Do not replace a well-designed interface with a chat box just to appear AI-native.
- **Hybrid patterns** are usually strongest: natural-language entry to a task, generated controls for decisions, conventional components for inspection/editing, and an explicit route back to the full application.
- Conversation must not hide capabilities: show suggestions, capabilities and examples; make it clear what the agent can and cannot do.

## Intent-based interaction

- Capture the **outcome**, constraints and context — not merely a literal command. Reflect the interpreted intent back when ambiguity or risk exists: "I'll update the staging configuration to use the new region — proceed?"
- Use sensible, visible defaults; state assumptions the user can override without retyping everything.
- Support refinement: the user should be able to say "not that, use X" and have the plan/interface update without restarting.
- Detect missing or conflicting information before execution rather than failing halfway.

## Dynamic and context-generated interfaces

Interfaces generated for the current task must still be **predictable, consistent and accessible**:

- Compose generated UI from the existing design system, semantic tokens and established components; never invent arbitrary controls or visual language per response.
- Expose only current-task controls, but keep orientation clear: show task title, current scope, what is being configured and how to return to the stable application UI.
- Generated controls need persistent labels, correct input types, validation, error handling, keyboard operation, focus order, accessible names/states and screen-reader-friendly structure. Generated does not mean exempt from accessibility or i18n.
- Do not reorganise a screen unpredictably on every message. Keep stable elements/positions while content updates; animate minimally and respect reduced-motion.
- Offer a "show full settings/form" route when users want the complete view, and let users edit generated values directly.
- Test generated interfaces with real models/users across themes, viewports, long content, errors and adversarial inputs.

## Generated forms and workflows

- Prefer conversation plus a **minimal review/confirmation interface** over reproducing a large configuration form when the agent can gather details naturally and most fields are inferable. Ask only for decisions the agent cannot determine safely and that materially affect the outcome.
- Generate a form when structured input is genuinely better: many interdependent parameters, side-by-side comparison, precise numeric/date entry, compliance/audit review or user preference for direct editing.
- Group decisions logically, prefill known values, mark assumptions/defaults, show impact where useful, and let users defer non-essential settings.
- Preserve entered values across conversational/graphical switching; never discard user edits when the agent regenerates UI.
- Multi-step generated workflows need progress, back/edit support, summary before commitment and cancellation.

## Presenting multiple possible actions

- When several actions could satisfy the intent, present a small set of meaningful options (usually 2–4) rather than a long menu: action label, brief effect/trade-off, and recommended option where justified.
- Explain why an option is recommended and what assumption/confidence drives it. Do not manipulate with dark patterns, fake urgency or preselected irreversible choices.
- Allow the user to ask for other options, combine steps or edit parameters before choosing.
- Distinguish **informational** options ("show me", "explain") from **mutating** options ("apply", "delete", "send") with clear labels and risk cues.

## Asking for clarification without overwhelming

- Ask only when ambiguity affects the outcome, scope, cost or risk. If a safe default exists, proceed and state the assumption rather than interrogating.
- Prefer one focused question at a time, with concrete choices when options are finite; allow free-form answers for open questions.
- Avoid repeating questions already answered; carry context forward and let users review/edit assumptions.
- Distinguish blocking questions (cannot proceed safely) from optional preferences (can use default and refine later).
- Make clarifying questions accessible, keyboard-operable, and visible in the conversation log so users can change an earlier answer.

## Showing intent before execution

- For actions with meaningful consequences, show a **plan/preview before execution**: what will happen, which resources/records/tools/recipients are involved, ordering, side effects, estimated time/cost where relevant, permissions required and whether the action is reversible.
- Let users inspect details, edit parameters, remove steps, cancel or ask for a dry run.
- Separate **preparing** a plan from **committing** execution. Changing a plan after approval must not silently execute the changed version; re-confirm material changes.
- Low-risk read-only operations may proceed with visible status, but the user should still understand what the agent is doing.

## Progress, intermediate results and failures

- Acknowledge requests immediately; report long-running work with stage-level progress and current activity, not a generic spinner. Use determinate progress when known, otherwise descriptive status and elapsed context.
- Allow backgrounding and cancellation; keep the user informed when they return. Avoid blocking the UI or hiding errors.
- Present intermediate results as provisional/draft, clearly separated from committed outcomes; let users inspect, edit, retry or discard.
- On failure, state what succeeded, what failed, why (as far as known), what remains and what the user/agent can do next. Do not claim success for partial completion.
- Announce important status updates to assistive technology with polite live regions; avoid constant noise.

## Human approval, confirmation and permission boundaries

- Make approval proportional to risk: high-impact, irreversible, external or costly actions require explicit, specific approval; low-risk reversible steps need feedback and undo rather than friction.
- Confirmation UI must show the exact action and consequence in plain language, with specific action labels (not vague "OK/Cancel") and the safe option as the default. Never preselect consent or use confirmshaming.
- Apply least privilege: request the narrowest permission/data/tool scope just-in-time, explain why, and respect denial. Do not silently escalate privileges or retain access longer than needed. Show active permissions and how to revoke them.
- Keep an inspectable record of what the agent did, with what access, and on whose behalf. See trust-and-consent-design for full guidance.

## Undo, rollback and recovery

- Prefer reversible operations. Before mutating state, create checkpoints/backups or rely on version history where feasible.
- Provide clear undo/rollback for agent actions, including bulk actions, with a recovery window where practical. Explain when an action cannot be reversed **before** execution.
- For partial failures, support retry of only the failed portion and rollback of the completed portion where safe.
- Never hide rollback behind an unrelated settings screen; expose it in the result summary and activity history.

## Explainability and uncertainty

- Explain **why** an action/option was chosen: the goal interpreted, relevant context/data used, assumptions, alternatives considered and any policy/constraint that applied. Keep explanations concise and available on demand; full provenance/logs can be expandable.
- Communicate uncertainty honestly: distinguish facts, assumptions and predictions; avoid false precision or fabricated confidence percentages. When confidence is low or inputs conflict, say so and ask or present alternatives.
- Show data freshness and sources where decision quality depends on them. Never fabricate citations, results or completion states.
- Users should be able to correct the agent's understanding and have that correction applied going forward in the task.

## Context across interactions

- Maintain task state across turns and modalities, but make it visible: show what the agent remembers/assumes and let the user edit or clear it. Do not silently carry stale context across unrelated tasks or users.
- Summarise long histories when needed for context limits, and indicate when earlier details may need reconfirmation.
- Preserve conversation/task identity across devices/sessions where appropriate and privacy-safe; support starting fresh.

## Switching between conversational and graphical interaction

- Treat conversation and generated UI as two views of the same task state: edits in either must sync, with no lost values or duplicate actions.
- Provide explicit bridges: "Edit these values", "Continue in chat", "Open full form", "Show details" — preserving context and selection.
- Manage focus and announcements when switching: move focus to the new surface heading/control, announce the change, and allow returning to the previous point.
- Avoid forcing users to repeat information when switching modality; prefer side-by-side or persistent summary over destructive replacement.

## Evaluation checklist

- Does the interface expose only what this task needs, or is it mirroring the whole application's navigation?
- Is the chosen modality (conversation, generated form, conventional UI, direct execution) justified by task and risk?
- Are intent, assumptions and planned actions visible before consequential execution?
- Can users decline, edit, cancel, undo/rollback and recover from partial failure?
- Are permissions minimal, just-in-time, explained and revocable?
- Are uncertainty and reasons for actions communicated without overwhelming?
- Does context persist correctly across turns and across chat/graphical switching?
- Are generated controls fully keyboard/screen-reader accessible, responsive, localised and consistent with the design system?
- Do progress, intermediate results and failures give accurate feedback without blocking?
- Would a user trust the system with their data and a consequential action based on what is shown?

## Sources

- Google PAIR People + AI Guidebook: https://pair.withgoogle.com/guidebook
- Microsoft HAX Toolkit and Guidelines for Human-AI Interaction: https://www.microsoft.com/en-us/haxtoolkit/ai-guidelines/
- Apple Human Interface Guidelines: https://developer.apple.com/design/human-interface-guidelines/
- NIST AI Risk Management Framework: https://www.nist.gov/itl/ai-risk-management-framework
- EU AI Act (Regulation (EU) 2024/1689): https://eur-lex.europa.eu/eli/reg/2024/1689/oj
- OECD AI Principles: https://oecd.ai/en/ai-principles
- W3C WAI-ARIA Authoring Practices Guide: https://www.w3.org/WAI/ARIA/apg/
- See bundled reference `ai-and-trust-guidelines` and skill `trust-and-consent-design`.
