# Motion, Animation and Microinteractions

Motion communicates relationships, state changes and feedback. Load with design-foundations and interaction-design; pair with accessibility and the relevant platform skill.

## Principles

- **Purposeful:** every animation should explain something (where an element came from, what changed, what is interactive, what succeeded) or provide feedback. If it only decorates, question it.
- **Fast and unobtrusive:** motion must never delay task completion or make repeated use feel slower. Keep frequent microinteractions short; use longer motion only for meaningful spatial transitions.
- **Physical and continuous:** movement should follow plausible physics and preserve spatial continuity so users can track elements across states.
- **Hierarchical:** primary transitions use clear motion; secondary feedback is subtler. Avoid competing animations at the same time.
- **Accessible:** respect reduced-motion settings; avoid problematic flashing/strobing and large-area motion; don't use motion as the only feedback.

## Timing and easing

- Typical guidance: microinteractions/hover/press feedback ~100–200 ms; small component transitions ~150–250 ms; overlays/panels ~200–350 ms; larger spatial page transitions ~250–500 ms. These are starting points — tune to distance, size and frequency.
- Use easing curves meaningfully: ease-out for entering elements (fast start, gentle stop), ease-in for exiting, ease-in-out for on-screen movement, spring/spring-like curves for playful or interruptible gestures. Avoid linear motion for UI transitions except continuous progress/spinners or marquee motion.
- Entrance may start at 80–90% visible quickly; exits should be faster and not block the next action. Make animations interruptible and cancelable; respond immediately to new input.
- Avoid excessive bounce/elastic/parallax; it can distract, cause motion discomfort and feel slow in frequent tasks.

## Motion hierarchy and patterns

- **State transitions:** animate changes between default/hover/focus/pressed/selected/expanded/disabled subtly (colour/opacity/transform), primarily for feedback.
- **Feedback animations:** press ripples/scales, checkmarks, toggle knobs, validation shakes (used sparingly with text/error explanation), success/error indicators. Don't rely on animation alone.
- **Loading animations:** immediate feedback for short waits; spinners for indeterminate short waits; progress bars for determinate waits with meaningful progress; avoid fake progress. Skeletons should mirror final layout to reduce perceived wait and avoid layout shift; don't show skeleton shimmer indefinitely without error/timeout handling.
- **Page/route transitions:** clarify hierarchy (forward/back/up/down), keep transitions brief, preserve scroll/context, and avoid blocking navigation. On web, respect browser navigation expectations.
- **Element transitions:** shared-element/hero transitions, expanding cards, list reordering (FLIP technique), dialog/panel enter/exit. Maintain spatial continuity from trigger to destination and back.
- **Gesture animations:** drag, swipe, pinch and reorder should track the finger/pointer 1:1, show thresholds/affordances, allow cancellation and give clear commit/cancel feedback. Always provide a non-gesture alternative.
- **Microinteractions:** small, purposeful feedback loops around a single action (like, toggle, copy, refresh, send). Keep them quick, consistent and non-repeating annoyingly.

## Spatial continuity

Make it obvious where new content came from and where dismissed content goes. Morph/scale from the triggering control where appropriate; keep origin/destination consistent; avoid animating unrelated elements. For modal/dialog appearance, subtle scale/fade from trigger area is usually clearer than random slide; for navigation, direction should match hierarchy (forward slides in from end side, back reverses).

## Reduced motion and accessibility

- Honour `prefers-reduced-motion: reduce` on web and OS reduce-motion settings (iOS Reduce Motion, Android Remove animations, Windows Show animations). Provide in-app setting where animation is central (games, rich apps).
- Under reduced motion, replace large/parallax/zoom/slide/spin motion with instant state changes, short cross-fades or opacity changes. Keep essential feedback (such as loading/progress) but avoid vestibular triggers. Do not remove all feedback: replacement feedback should still make state changes perceivable.
- Avoid content that flashes more than three times per second (seizure risk), and avoid large-area high-contrast flicker. Auto-playing video/animation must be pausable/stoppable and not start unexpectedly with sound.
- Ensure animations don't prevent users from completing actions (e.g., waiting for exit animation before enabling next step); allow skip/interrupt.
- Make sure animation doesn't hide focus or cause focus loss; move focus appropriately.

## Performance

- Animate transform and opacity where possible (compositor-friendly); avoid animating layout properties (width/height/top/left/margin) that trigger reflow on every frame.
- Use CSS transitions/animations or platform animation APIs; for JS-driven motion, use requestAnimationFrame, the Web Animations API or platform animators; avoid layout thrash and excessive simultaneous animations.
- Test on low-end devices, with large lists/content and during scroll; target smooth 60 fps (or display refresh rate); provide graceful degradation if frames drop.
- Virtualise/lazy-load lists where needed; pause offscreen/background animations; avoid animating huge shadows/blur filters and heavy canvas effects without profiling.
- Preserve layout space to avoid cumulative layout shift; reserve dimensions for media and skeletons.

## Sources

- WCAG 2.2 — pause, stop, hide; three flashes; animation from interactions: https://www.w3.org/WAI/WCAG22/quickref/
- MDN prefers-reduced-motion: https://developer.mozilla.org/en-US/docs/Web/CSS/@media/prefers-reduced-motion
- MDN Web Animations API: https://developer.mozilla.org/en-US/docs/Web/API/Web_Animations_API
- Material Design 3 — motion: https://m3.material.io/styles/motion/overview
- Apple HIG — Motion: https://developer.apple.com/design/human-interface-guidelines/motion
- Microsoft Fluent 2 — Motion: https://learn.microsoft.com/windows/apps/design/motion/ (Windows motion guidance)
- web.dev animation performance: https://web.dev/articles/animations-guide

## Addendum — related skills

Also load `design-validation` for inspecting motion performance, reduced-motion behaviour and layout stability in the rendered interface.
