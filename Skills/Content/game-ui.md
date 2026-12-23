# Game UI and UX Design

Interfaces for games have different requirements from productivity applications. They must account for immersion, player attention, input devices, game state and the surrounding gameplay experience. Load with design-foundations, visual-design and interaction-design; load hud-design for in-game HUDs and accessibility for inclusive game options.

## What makes game UI different

- Players are focused on gameplay, often under time pressure, using controllers, keyboard/mouse or touch.
- Information must be readable at a glance, at varying viewing distances and display sizes/aspect ratios.
- Immersion matters: UI can pull players out of the experience if it is noisy, slow or stylistically inconsistent.
- Game state changes rapidly (combat, timers, resource values, objectives); feedback must keep pace.
- Menus exist around gameplay (main/pause menus, settings, inventory, dialogue, results) and often across multiple platforms.

## Core game UX principles

- Avoid interrupting gameplay unnecessarily; pause for menus only when needed and make resume instant.
- Make important information immediately readable and scannable.
- Use consistent interaction patterns across screens (button placement, confirm/cancel keys, navigation, focus styles).
- Ensure controls are discoverable — show controller/keyboard hints in context, teach through play, provide remapping.
- Provide clear feedback for player actions (state changes, selection, confirmation, failure, rewards).
- Design for different display resolutions and aspect ratios, including handheld, 16:9, ultrawide and 4:3 where supported; use safe zones and scalable layouts.
- Consider distance from the screen (TV/console across a room vs desktop vs handheld); size text/icons accordingly and allow UI scale adjustment.
- Account for controller focus and navigation as a first-class model; also support keyboard/mouse and touch properly.
- Avoid excessive menu depth; group related options and remember last-used tab/item.
- Provide remappable controls where appropriate, plus input alternatives (toggle vs hold, sensitivity, inversion, dead zones, mouse/keyboard bindings, touch layouts).
- Allow players to adjust interface scale, HUD visibility/opacity, subtitles, colour-blind modes, motion and audio where appropriate.

## Controller, keyboard/mouse and touch navigation

- **Controller:** maintain a visible focus indicator; define spatial navigation that matches screen layout; predictable focus memory when returning to a screen; clear confirm/back/cancel mappings; shoulder-button tab switching where appropriate; avoid focus getting lost in scroll regions or dynamic content. Default focus should land on a sensible primary action, not a destructive or random item. Support dead zones, repeat acceleration and simultaneous prompts.
- **Keyboard and mouse:** support both; typical PC game conventions (Esc for pause/back, Enter/Space confirm, mouse hover/click, wheel scrolling) plus remapping. Do not require the mouse for menus if controller/keyboard works, and vice versa.
- **Touch:** adequate targets, thumb-friendly placement, gesture alternatives, no hover-dependent info; adapt layout to phones/tablets and avoid tiny text.
- **Cross-platform consistency:** preserve conceptual layout and navigation logic across platforms while showing the correct glyphs/prompts for the active input device. Swap prompts dynamically when the input device changes.

## Common game interface areas

- **Main menu:** clear game title, primary action (Continue/Play) prominent, secondary modes (New Game, Load, Multiplayer, Settings, Quit) scannable; show relevant state (save summary, player profile) without clutter; respect platform requirements for quit/sign-in.
- **Pause menu:** quick resume, clear focus, access to Settings/Inventory/Objectives/Quit as appropriate; avoid deep nested pauses; pause timers/audio appropriately; support opening/closing with standard back/pause inputs.
- **Settings screens:** group Display, Audio, Controls, Gameplay, Accessibility, Language/Subtitles; provide sensible defaults, apply/preview where appropriate, reset to defaults; expose subtitles size/background/speaker labels, remapping, sensitivity, inversion, FOV, camera shake/motion blur toggles, colour-blind modes, HUD scale. Make changes persist and apply predictably.
- **Inventory and equipment:** clear item categories, stats/compare, equipped state, quantity, sorting/filtering, quick actions; avoid unnecessary submenus; provide detail without covering key comparisons; support drag/drop with controller/keyboard/touch alternatives or direct action menus.
- **Character screens:** show attributes, progression, equipment, abilities and status clearly; distinguish current vs preview/modified values; support keyboard/controller tabbing.
- **Quest and mission interfaces:** clear active/completed/available grouping, objectives with progress, location hints, rewards, tracked quest indicator, waypoint linkage; update immediately when state changes.
- **Maps:** legible at multiple scales, player position/orientation, legend, zoom/pan controls for input device, markers filterable, waypoints and tracked objectives; ensure icons are distinguishable without colour alone.
- **Dialogue interfaces:** speaker identification, readable advance/skip controls, history/log, response choices with consequences clear, timed choices give sufficient time/accessibility option to disable timers; subtitles/captions with size/background/speaker labels; support pause or log where appropriate.
- **Skill trees / progression:** show dependencies/branches clearly, available vs locked vs unlocked states, point costs, preview effects, reset/respec options, navigation with controller and keyboard; avoid requiring pixel precision.
- **In-game notifications:** concise, non-blocking, stacked/queued to avoid overwhelming; distinguish urgency; never obscure critical gameplay; offer log/history where useful.
- **Multiplayer interfaces:** clear party/lobby state, ready/not-ready, invites, friend lists, voice/chat controls, team composition, latency/connection status, leave/return flows, privacy and reporting tools. Handle disconnects/reconnects gracefully.
- **Matchmaking:** show search status, estimated time where available, cancel, queue/party info and failure/retry. Avoid trapping users in opaque waits.
- **Lobby systems:** clear player list, host/ready indicators, game/mode settings editable only by permitted users, chat/invite controls, launch/start conditions explicit. Support controller/keyboard and text input ergonomics.
- **Results and score screens:** clear outcome, key stats, progression/rewards, MVP/standing where appropriate; allow quick "play again" and return; support skip/continue cleanly; share/compare features where relevant.
- **Tutorials and onboarding:** teach through play where possible, short contextual prompts, skippable and replayable, avoid giant text dumps; test with players who have never seen the game; respect accessibility and input device differences.

## Diegetic versus non-diegetic interfaces

- **Diegetic:** interface elements that exist in the game world (in-world screens, signs, character glasses/visor displays, physical inventory objects, radio dialogue). They support immersion but must remain readable and usable under gameplay constraints.
- **Non-diegetic:** interface elements outside the fictional world (screen-space HUD, menu overlays, pause screens, system notifications). Prioritise clarity/readability.
- **Spatial:** information positioned within the game environment (waypoint markers, outlines, world-space health bars) that may not be represented as physical objects.
- **Meta:** presentation that sits between player and game world (screen effects, vignette, camera effects, audio cues, damage flashes, slow-motion).

Select the approach based on gameplay requirements, readability, immersion goals and input context. Many games blend types. Do not sacrifice readability or accessibility for diegetic purity.

## Accessibility in games

Follow Game Accessibility Guidelines and platform guidelines: remappable controls, subtitle/caption options, colour-blind modes, avoid relying on colour/audio alone, photosensitivity considerations, adjustable camera motion/shake/blur/FOV, difficulty assists, screen-reader support for menus where feasible, hold-to-toggle alternatives, visual cues for audio, and pause where possible. See accessibility skill.

## Sources

- Game Accessibility Guidelines: https://gameaccessibilityguidelines.com/
- Xbox Accessibility Guidelines: https://learn.microsoft.com/en-us/gaming/accessibility/guidelines
- Apple Human Interface Guidelines — Games: https://developer.apple.com/design/human-interface-guidelines/designing-for-games
- Android game development guidance: https://developer.android.com/games
- Microsoft game development and accessibility: https://learn.microsoft.com/en-us/gaming/accessibility/
- Nielsen Norman Group game UX articles: https://www.nngroup.com/ (search for games)
