# UX Research and Usability

How to understand users and evaluate design decisions with evidence rather than taste. Load with design-foundations; apply findings through interaction-design and relevant platform skills.

## Evidence discipline

- Distinguish what is known from what is assumed. When real user feedback is unavailable, describe design reasoning as a **hypothesis** to validate, not as proven usability.
- Do not invent research findings, personas quotes or statistics. If you use a provisional persona or journey, label it as a hypothesis based on available context.
- The designer's intuition is not a substitute for user evidence. What looks intuitive to a developer may be unfamiliar to users.
- Prefer direct observation of real tasks (usability testing, analytics, support data, interviews) over opinion. Use multiple methods for important decisions.

## Understanding users and tasks

- **User personas:** concise, evidence-based archetypes of key user groups with goals, context, experience level, constraints and pain points. Avoid demographic filler; focus on behaviours and needs that change design decisions.
- **User journeys:** map stages, touchpoints, goals, actions, thoughts/emotions, friction and opportunities across the end-to-end experience, including before/after the product.
- **User stories and job stories:** express needs in user language (`As a …, I want …, so that …` or `When …, I want …, so I can …`) with acceptance criteria. Prioritise by frequency, impact and risk.
- **Task analysis:** break down real tasks into steps, decisions, information needs, error risks and success criteria. Design flows around these tasks, not around internal system structure.
- **User flows:** model entry points, decision branches, success paths, failure/recovery paths, empty/loading states and exit points. Validate the flow rather than isolated screens.
- **Information architecture:** organise content/navigation by users' mental models and tasks, with clear labels and hierarchy. Use card sorting/tree testing when structure is uncertain.
- **Mental models:** understand what users expect based on prior tools/platforms; match conventions where useful and clearly teach deviations.

## Cognitive and interaction principles

- **Cognitive load:** minimise unnecessary mental effort; chunk information, use recognition, remove redundant decisions, keep task-relevant info visible and provide sensible defaults.
- **Recognition versus recall:** show options/labels/history instead of requiring memory; keep commands discoverable.
- **Hick's Law:** more choices increase decision time; group, prioritise, recommend and progressively disclose where appropriate (without hiding necessary options).
- **Fitts's Law:** targets that are larger and closer to the pointer/cursor are faster to acquire; put frequent actions in easy reach, respect edge/corner advantages where platform conventions allow, and keep related controls near each other.
- **Gestalt principles:** proximity, similarity, common region, continuity, closure, figure/ground — use them deliberately for grouping and hierarchy; unintended grouping confuses.
- **Nielsen's 10 usability heuristics:** visibility of system status; match between system and real world; user control and freedom; consistency and standards; error prevention; recognition rather than recall; flexibility and efficiency of use; aesthetic and minimalist design; help users recognise/diagnose/recover from errors; help and documentation. Treat them as evaluation lenses, not a checklist to tick superficially.
- **Accessibility needs:** include disabled users, older users, low-literacy, situational limitations (bright light, one hand, slow network), cognitive differences and assistive technology in research and testing.
- **Error prevention:** design to make errors hard (constraints, good defaults, confirmation for destructive actions, undo); when errors occur, make recovery clear and preserve user work.

## Onboarding and feedback

- Teach just enough at the moment of need; avoid blocking tours that prevent task completion. Make onboarding skippable/replayable where appropriate.
- Use contextual hints, progressive disclosure, sensible defaults and sample data to help users reach first success quickly.
- Provide discoverable ways to give feedback/support and learn shortcuts/advanced features; measure onboarding success by task completion, not tour completion.

## Usability evaluation methods

- **Usability testing:** ask representative users to complete realistic tasks in a prototype/product; observe actions and think-aloud; measure task success, time, errors and satisfaction; avoid leading questions. A small number of participants finds many major issues quickly, but decisions with high stakes need stronger evidence.
- **Heuristic evaluation:** experts review against established heuristics, accessibility standards and platform guidelines; combine multiple evaluators to reduce blind spots. Findings are hypotheses for validation.
- **A/B testing:** compares variants on pre-defined metrics with sufficient sample size and statistical rigour; use for outcome optimisation when appropriate, not as an excuse to ship inaccessible designs. Watch guardrail metrics and segment effects.
- **Analytics and funnel analysis:** identify drop-off, error hotspots and path frequency; pair with qualitative research to understand why.
- **Task completion, learnability, efficiency, error rate, time on task and user satisfaction (e.g. SUS):** choose measures aligned with the task before testing; report them honestly with limitations.
- **Accessibility testing with assistive-technology users:** essential alongside standards checks.

## Reporting and prioritisation

- Tie recommendations to observed evidence or clearly labelled hypothesis.
- Prioritise by severity: blocks task completion / harms users / causes errors / slows users / cosmetic. Separate must-fix from nice-to-have.
- Document study participants/sample limitations, what was tested, what wasn't and next validation steps.
- Do not confuse preference with usability; users may request solutions that conflict with their actual behaviour. Understand the underlying need.

## Sources

- Nielsen Norman Group — 10 Usability Heuristics: https://www.nngroup.com/articles/ten-usability-heuristics/
- Nielsen Norman Group — research methods: https://www.nngroup.com/articles/
- Interaction Design Foundation: https://www.interaction-design.org/literature
- GOV.UK Service Manual — user research: https://www.gov.uk/service-manual/user-research
- Usability.gov (archived) / Digital.gov UX: https://digital.gov/topics/user-experience/
- W3C WAI evaluation and testing: https://www.w3.org/WAI/test-evaluate/
- Baymard Institute e-commerce UX research: https://baymard.com/

## Addendum — related skills

Also load `information-architecture` for structuring taxonomy/navigation from research, `content-design` for copy testing and plain-language microcopy, and `design-validation` for validating rendered prototypes against usability criteria.
