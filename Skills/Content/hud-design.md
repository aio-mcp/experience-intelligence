# Heads-Up Display (HUD) Design

A HUD communicates important gameplay information while competing with gameplay for the player's attention. Load with design-foundations, game-ui, visual-design and interaction-design; load accessibility for inclusive options.

## Purpose

HUD elements exist to support player decisions and awareness, not to decorate the screen. Every element should help the player answer: What is my state? What threatens me? What can I do? Where should I go? What just changed?

## Typical HUD elements

- **Health and status indicators:** health bars/numbers, shield/armor, stamina, status effects, buffs/debuffs. Show changes with clear feedback and timers/stack counts where useful.
- **Resource meters:** mana, energy, ammo reserves, crafting materials, oxygen, fuel; proportional bars where magnitude matters, numeric values where precision matters.
- **Ammunition and equipment:** loaded/reserve ammo, current weapon/tool, fire mode, equipped items; switch feedback should be immediate.
- **Ability cooldowns:** radial/progress indicators, ready state, charges, keybind hints; distinguish ready/active/cooldown without colour alone.
- **Minimap and navigation:** player position/orientation, nearby objectives, allies/enemies, waypoint markers, compass bearing; clear legend and scale; readable at distance.
- **Objectives and mission information:** tracked objective, progress counters, timers, optional hints; avoid long text blocks during action.
- **Interaction prompts:** context action plus key/button glyph matching active input device; appear near the world target or in a consistent prompt zone; avoid covering the object of interest.
- **Damage and threat indicators:** directional hit arcs, damage numbers, low-health vignette/warning, incoming threat markers; must be distinguishable from other effects and not rely on colour alone; avoid overwhelming screen noise.
- **Environmental information:** time of day, weather, temperature, sector/zone, stealth state, oxygen, radiation, etc., only when gameplay-relevant.
- **Combat feedback:** hit markers, kill confirmations, combo counters, score/XP popups; ensure feedback is timely and legible against busy scenes.
- **Timers:** countdowns, match/round timers, objective timers; legible, non-jittery, warn at thresholds without annoyance; support pauses appropriately.
- **Notifications:** pickups, achievements, status changes, chat/event messages; queue and prioritise so they don't cover critical action.
- **Player statistics:** K/D, score, accuracy, resources, XP/progression; in competitive games ensure readability at a glance and consistency with scoreboard.
- **Multiplayer status:** team health, downed/eliminated states, ping/connection quality, voice/chat status; show only what supports coordination.
- **Contextual HUD elements:** prompts, markers, tutorials, aiming reticles, markers with timers; show when relevant and fade/hide when not needed.

## HUD composition

Teach the LLM to consider:

- **Screen real estate:** reserve HUD zones and keep the central play area clear where possible; use corners/edges for persistent status and context prompts near the point of attention.
- **Safe zones:** keep critical info inside title-safe/action-safe areas across TVs/monitors/handhelds and aspect ratios; allow HUD margin adjustments.
- **Visual hierarchy:** primary survival/combat info (health, ammo) most prominent; secondary (resources, minimap) next; tertiary (flavour notifications) subdued. Group related elements by proximity.
- **Peripheral awareness:** use screen edges/periphery for status players monitor passively; reserve central vision for gameplay, reticles and immediate threats. Peripheral cues need enough motion/contrast to notice without stealing focus.
- **Information density:** show what players need now; hide or fade low-priority info; provide HUD opacity/visibility options and scalable HUD for different displays/distance.
- **Contrast against changing backgrounds:** use backing panels, outlines, shadows, text strokes or adaptive contrast so HUD remains readable over bright, dark, noisy or moving scenes; test in crowded combat.
- **Icon recognition:** consistent icon style, clear silhouettes, familiar symbols; pair icons with labels/numbers where ambiguous; provide icon/colour-blind alternatives.
- **Colour coding:** semantic and consistent (e.g. health, shield, danger) but never rely on colour alone; provide patterns/icons/labels and colour-blind options.
- **Motion and animation:** use pulses/flashes for important changes, keep ambient motion minimal; avoid strobing or photosensitive patterns; respect reduce-motion settings.
- **Contextual visibility:** not every HUD element needs to remain visible at all times. Auto-hide enemy/ally markers when not relevant, collapse objectives during combat, fade passive status when full, show prompts only in range, allow players to toggle/tune.
- **Occlusion:** HUD must not cover important gameplay elements (player character, enemies, crosshair/target, interaction point). Offer HUD layout/opacity/scale and test at different resolutions/FOV.
- **Display scaling and aspect ratio:** anchor HUD to safe anchors/constraints, test 16:9, 16:10, 21:9, 4:3 and handheld/split-screen; scale text/icons appropriately for viewing distance.

HUD elements should communicate information efficiently without unnecessarily distracting the player.

## Diegetic versus non-diegetic HUD

- **Diegetic:** interface exists within the game's fictional world — e.g. in-world visor/glasses HUD, wrist device, ship cockpit instruments, radio subtitle through a character's earpiece, physical gauges. Best when immersion is paramount, but readability can suffer and effects may require lore justification.
- **Non-diegetic:** elements presented outside the fictional world — e.g. classic screen-space health bar, ammo counter, minimap overlay, objective list. Best for clarity and rapid reading; can break immersion if stylistically intrusive.
- **Spatial:** information positioned within the game environment but not necessarily a physical object — e.g. waypoint markers in the world, floating health bars, outlines on objectives, world-space damage numbers. Helps direct attention to the world; manage occlusion, depth and scale with distance.
- **Meta:** information communicated through effects or presentation sitting between the player and the game world — e.g. screen vignette for low health, desaturation, damage flash, audio cues, slow motion, motion blur. Powerful for feel but must be accessible and optional where problematic.

Choose based on gameplay requirements: fast competitive action usually needs immediate non-diegetic/spatial clarity; immersive sims/horror may favour diegetic elements; hybrid approaches are common. Never sacrifice readability, accessibility or player control for stylistic purity.

## Evaluation checklist

- Can health/ammo/objective state be read within a glance during combat?
- Is the central gameplay area unobstructed at all supported aspect ratios?
- Do indicators remain legible over bright, dark and busy scenes?
- Are alerts distinguishable by shape/text/motion as well as colour?
- Do players have HUD scale/opacity/visibility and reduce-motion/colour-blind options?
- Do prompts show the correct input glyph and appear near the relevant target?
- Are low-priority notifications queued and non-blocking?
- Is there photosensitivity risk from flashing/strobing? If yes, redesign or provide warnings/options.

## Sources

- Game Accessibility Guidelines: https://gameaccessibilityguidelines.com/
- Xbox Accessibility Guidelines: https://learn.microsoft.com/en-us/gaming/accessibility/guidelines
- Apple HIG — Games: https://developer.apple.com/design/human-interface-guidelines/designing-for-games
- Microsoft game accessibility guidance: https://learn.microsoft.com/en-us/gaming/accessibility/
- WCAG 2.2 (for contrast, flashing, motion and colour-independence principles applied to HUDs): https://www.w3.org/TR/WCAG22/
