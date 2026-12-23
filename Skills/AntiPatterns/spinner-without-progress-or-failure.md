# Anti-pattern: Spinner Without Progress or Failure

## What it looks like

A generic indefinite spinner or "Loading…" for every operation, including long-running tasks, with no stage information, elapsed context, cancellation, timeout or meaningful failure/retry path.

## Why it harms

- Users cannot tell whether work is progressing, stuck or failed; perceived wait increases and trust drops.
- Blocks the interface or hides other tasks unnecessarily; no way to cancel or recover.
- Screen-reader users may receive no status updates, or an endless busy state without explanation.

## Detection

Long async operations with only a spinner; no progress/status text; no cancel/retry; static error replaced by silent spinner; loading skeleton never resolves; spinner remains after failure.

## Better approach

Acknowledge immediately; show stage-level or determinate progress when known, descriptive status when not; allow backgrounding/cancel; report partial results and failures with recovery actions; use skeletons matching final layout for content loading; announce status politely to AT; avoid blocking unrelated work. See `interaction-design`, `motion-design`, `ai-native-interface-design`; pattern `empty-state-with-next-action`.
