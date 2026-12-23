# Trust, Privacy and Consent Design

Designing interfaces that make it clear what the application is doing, what information it accesses and what consequences an action has — especially when interfaces are generated dynamically or actions are performed by agents. Load with design-foundations, interaction-design and accessibility; pair with ai-native-interface-design for autonomous/agentic flows.

## Principles

- **User control:** people can understand, choose, refuse, change and reverse what happens to their data and their system.
- **Transparency:** show what is happening, what data/permissions are used, why, and for how long. Avoid surprises.
- **Informed consent:** consent is freely given, specific, informed, unambiguous and revocable. Never bundle unrelated consent or make refusal hard.
- **Least privilege / data minimisation:** request the narrowest scope, collect only what the task needs, retain it no longer than necessary.
- **Proportional friction:** reversible/low-risk actions should be easy with clear feedback and undo; irreversible/high-impact actions deserve explicit confirmation and step-up checks.
- **Honest defaults:** privacy-protective defaults; no dark patterns, confirmshaming, pre-checked consent, hidden costs or obstruction.

## Permission requests

- Request permissions **just-in-time** in context, not as a wall at first launch. Explain in plain language what will be accessed (files, camera, microphone, location, contacts, account data), why it is needed now, which scope and how long it applies.
- Use the narrowest scope; prefer one-time/while-in-use/selected-files options where the platform supports them.
- Handle denial gracefully with an alternative path or a clear explanation of what cannot be done; do not loop prompts or block unrelated tasks.
- Show active permissions/access indicators and a straightforward path to revoke them in app settings and OS settings.
- Do not request permissions for features the user did not invoke, and do not silently escalate access for agents or background tasks.

## Sensitive information and privacy indicators

- Classify data sensitivity: personal identifiers, credentials/secrets, health, biometric, financial, location, private messages, children's data. Minimise collection/display, mask by default where appropriate, and avoid leaking via notifications, previews, logs, URLs, analytics or autofill.
- Show clear privacy indicators when camera/microphone/location/screen are in use; make off states obvious and verifiable.
- Explain third-party sharing and external calls; link to policies at the right moment. Make retention/deletion understandable.
- Design privacy notices as layered explanations (short just-in-time notice plus detailed policy), not a wall of legalese.

## Destructive actions and confirmation design

- Define destructive actions broadly: deletion, permanent removal, overwriting, disconnecting/deauthorising, cancelling orders, sending money, external publication/messages, mass updates, account closure.
- Show **scope and consequence** concretely: names/counts/resources affected, whether recovery is possible, and what will remain. Do not use vague "Are you sure?" dialogs.
- Use confirmation proportional to risk:
  - reversible with undo: perform immediately and provide an Undo/recovery window;
  - costly/irreversible: explicit confirmation naming the action/consequence;
  - highly sensitive/irreversible: stronger confirmation (e.g. type-to-confirm the resource name, step-up authentication, preview/export) where justified — never as a substitute for a usable design.
- Action labels must name the action ("Delete 12 files", "Send invoice") rather than "Yes/No" or "OK/Cancel"; make the safe/cancel choice the default focus where appropriate, and style the destructive action distinctly without relying on colour alone.
- Avoid confirmation fatigue: too many routine confirms train users to click through. Prefer undo, dry runs and scoped previews. Never make the dangerous option visually dominant or preselected.

## Reversibility, undo and recovery

- Prefer reversible workflows: soft delete/trash with retention period, version history, snapshots, drafts, approval queues, dry-run previews and agent checkpoints.
- State clearly before an action if it cannot be undone; after an action, confirm what happened and how to recover it.
- For bulk operations, show per-item outcomes and allow retrying only failed items; do not silently partially delete/modify.
- Make undo discoverable in the result context and activity history, not buried in settings.

## Data deletion and account closure

- Explain exactly what will be deleted, what is retained (e.g. legal/financial records), what backups exist and when removal is permanent.
- Apply the same careful confirmation and maintain an audit receipt/confirmation message. Provide data export before closure where required/appropriate.
- Avoid deceptive flows that hide deletion, add unnecessary steps to delay users, or claim immediate deletion when soft deletion applies.

## Financial transactions and external communications

- Before charging, transferring, subscribing or sending external messages/posts/API requests, show a **final review**: amount, currency, fees, payee/recipient(s), recurrence, timing and cancellation terms.
- Prevent duplicate submissions (disable after submit with clear progress, idempotency handled server-side). Require appropriate authentication; do not rely on cognitive tests (WCAG 3.3.8 accessible authentication).
- If an external message or publication is reversible/deletable within a short window, explain that window; otherwise require explicit send/publish confirmation.
- For agent actions that spend money, send on the user's behalf, change access or publish, require explicit approval with the exact scope and content preview.

## Security-related UX

- Make security state understandable: signed-in account, active sessions, connected apps, recent sensitive activity, recovery options.
- Support password managers, paste, passkeys/passkeys-style strong authentication, one-time codes autofill and alternative authentication methods; do not block paste or require memorisation/puzzles without alternatives (WCAG 3.3.8).
- Warn before session expiry and allow extension; preserve work and avoid silent data loss.
- Avoid security theatre (fake padlocks, meaningless seals) and avoid blaming users; communicate account recovery clearly. Follow OWASP authentication/session guidance for implementation.

## Transparency in AI/agentic systems

- Show when the user is interacting with AI, what the agent can access/do, what it plans, which tools/sources it used and whether actions succeeded.
- Keep an activity log for consequential agent actions with timestamps, scope, approvals and rollback options. Do not hide autonomous changes.
- Provide explanations for actions affecting the user's data or money, and make it easy to stop/pause the agent, revoke access or delete stored context.

## Legal and standards awareness (not legal advice)

Requirements vary by jurisdiction and context: GDPR/UK GDPR (lawful basis, consent, data subject rights, transparency), ePrivacy (cookies/tracking), CCPA/CPRA (California), EU AI Act (transparency and high-risk obligations, phased application), platform store policies and sector rules (HIPAA, PCI DSS, financial regulation). Confirm obligations with legal/compliance owners and verify current law.

## Evaluation checklist

- Is each permission requested in context with a clear reason and minimal scope? Can it be denied and revoked easily?
- Do destructive actions show scope/consequence and offer undo/dry-run where possible? Is confirmation proportional and specific?
- Are sensitive data, AI actions and external communications transparent, logged and recoverable?
- Are defaults privacy-protective and free of dark patterns?
- Are confirmation/consent controls accessible by keyboard and screen reader, and localised?

## Sources

- WCAG 2.2 (3.3.4 Error Prevention, 3.3.8 Accessible Authentication): https://www.w3.org/TR/WCAG22/
- EU GDPR (Regulation (EU) 2016/679): https://eur-lex.europa.eu/eli/reg/2016/679/oj
- EU AI Act (Regulation (EU) 2024/1689): https://eur-lex.europa.eu/eli/reg/2024/1689/oj
- NIST AI Risk Management Framework: https://www.nist.gov/itl/ai-risk-management-framework
- Microsoft Guidelines for Human-AI Interaction: https://www.microsoft.com/en-us/haxtoolkit/ai-guidelines/
- Google PAIR People + AI Guidebook: https://pair.withgoogle.com/guidebook
- FTC "Bringing Dark Patterns to Light" (2022 staff report; summary hosted by Deceptive Design): https://www.deceptive.design/articles/bringing-dark-patterns-to-light/
- OWASP Authentication Cheat Sheet: https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html
- Deceptive Design (dark patterns): https://www.deceptive.design/
- See bundled reference `ai-and-trust-guidelines`.
