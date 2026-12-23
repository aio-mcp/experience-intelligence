# Anti-pattern: Silent Agent Action

## What it looks like

An AI/agent system performs consequential actions — modifying data, sending messages, spending money, changing permissions — without showing intent, requesting approval, reporting what changed or offering rollback.

## Why it harms

- Erodes trust and user control; users cannot predict or correct behaviour.
- Can cause data loss, financial/legal consequences or external communications that cannot be recalled.
- Hides partial failures and makes auditing impossible; violates permission/consent expectations.

## Detection

Agent executes writes/external calls immediately after ambiguous request; no plan preview, permission scope, progress, result summary, undo or activity log; UI stays unchanged after backend mutates.

## Better approach

Separate preparation from execution; show exact scope/consequence for high-impact actions and request specific approval; request narrow permissions just-in-time; report progress/results/failures; provide undo/rollback and audit history; explain why. Low-risk reversible steps may proceed with visible status and undo. See `ai-native-interface-design`, `trust-and-consent-design`; pattern `agent-action-preview-and-approval`; pattern `undo-with-recovery-window`.
