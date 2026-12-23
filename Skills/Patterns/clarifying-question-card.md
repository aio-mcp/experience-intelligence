# Pattern: Clarifying Question Card

## Problem

An AI/agent system needs information that only the user can provide, but a free-form chat interrogation can be vague, repetitive or overwhelming, especially when there are a few discrete choices.

## Use when

- Missing or ambiguous information materially affects the outcome, scope, cost or risk, and a safe default is not available.
- Not for information already in context, or for optional preferences that can use a sensible default and be refined later.

## Solution / anatomy

- A focused card/region in the conversation or workflow stating the specific question, why it matters briefly, and the expected format/options.
- Offer 2–5 concrete options where finite, with short consequences/trade-offs and a recommended default where justified; allow a free-form "Other" answer for genuine flexibility.
- One focused question at a time when possible; related sub-questions can be grouped in a compact form, but avoid long questionnaires. Show previously answered assumptions summarised with edit links.
- Actions: submit answer, skip/choose default when safe, cancel. Preserve answers so users can revise earlier clarifications.
- After answer: reflect the updated understanding and continue; do not silently reinterpret or discard the answer.

## Accessibility and i18n

- Use real form controls/buttons with visible labels; group related choices with fieldset/legend or platform equivalent; keyboard and screen-reader operable; announce the question and any validation errors.
- Do not autofocus in a way that interrupts screen-reader reading; keep focus stable and move to new content appropriately.
- Localise prompts, options and examples; allow expansion, RTL and long option text; plain language, no trick wording.

## Implementation and validation

- Validate: ambiguity triggers real need; answers persist across turns and modality switches; keyboard/screen-reader works; options correct; skip safe path; long options/locales wrap without clipping; no repeated question.

## Related

Skill `ai-native-interface-design`, `content-design`, `forms-and-data-entry`; pattern `generated-review-form`; anti-pattern `chatbot-navigation-mirror`.
