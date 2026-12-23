# Platform Guidelines and Design System References

Quick reference for authoritative platform, design-system and domain guidance. Guidelines change with OS/framework releases: verify the current version before relying on specific components, measurements or behaviours.

## How to choose a source

1. Identify the target platform and framework (web, iOS, macOS, Android, Windows, game console/PC, etc.).
2. Consult the platform's primary Human Interface/Design guidelines for conventions.
3. Consult framework/component documentation for implementation details and current availability.
4. Check accessibility guidance for the platform.
5. Note the versions (OS/framework/spec date) relevant to the project.

## Apple platforms (iOS, iPadOS, macOS, watchOS, tvOS, visionOS)

| Resource | What to consult | URL |
|---|---|---|
| Apple Human Interface Guidelines | Principles (clarity, deference, depth), platform conventions, components, input, layout, typography, colour, icons, motion, accessibility | https://developer.apple.com/design/human-interface-guidelines/ |
| Apple accessibility | VoiceOver, Dynamic Type, AssistiveTouch, Switch Control, platform accessibility docs | https://developer.apple.com/accessibility/ |
| Apple Developer Documentation | SwiftUI, UIKit, AppKit, WatchKit, RealityKit/visionOS APIs and availability | https://developer.apple.com/documentation/ |
| SF Symbols | Platform icons and symbol variants | https://developer.apple.com/sf-symbols/ |

Look for: standard navigation (tab bars, sidebars, navigation stacks), toolbars, sheets/popovers/alerts, context menus, gestures, safe areas, Dynamic Type, Dark Mode, Reduce Motion, menu bar/window conventions on macOS.

## Android and Material Design

| Resource | What to consult | URL |
|---|---|---|
| Material Design 3 | Colour, typography, shape, elevation, motion, components, adaptive layouts, accessibility | https://m3.material.io/ |
| Android Design & Plan | Platform UX principles, navigation, layouts, notifications, permissions | https://developer.android.com/design |
| Android Accessibility | TalkBack, semantics, content descriptions, target sizes, testing | https://developer.android.com/guide/topics/ui/accessibility |
| Android app quality | Core quality guidelines, performance, compatibility | https://developer.android.com/docs/quality-guidelines |
| Material accessible design | Accessibility foundations and component guidance | https://m3.material.io/foundations/accessible-design/overview |

Look for: edge-to-edge layouts and insets, system back behaviour (including predictive back where applicable), bottom navigation vs navigation rail/drawer, Material components, 48dp touch targets, TalkBack semantics, notification channels, permission context.

## Microsoft platforms (Windows)

| Resource | What to consult | URL |
|---|---|---|
| Fluent 2 Design System | Design language, tokens, components, accessibility, motion | https://fluent2.microsoft.design/ |
| Windows app design | Layout, controls, input, navigation, style, accessibility | https://learn.microsoft.com/windows/apps/design/ |
| WinUI 3 | Native Windows UI framework documentation | https://learn.microsoft.com/windows/apps/winui/winui3/ |
| Microsoft Accessibility | Narrator, Magnifier, high contrast, UI Automation, accessible design | https://www.microsoft.com/accessibility |
| Inclusive Design Toolkit | Inclusive design methods and resources | https://inclusive.microsoft.design/ |

Look for: Windows navigation patterns (navigation view, tabs), command bars, context menus, window chrome, Fluent motion/elevation, high contrast themes, UI Automation properties, keyboard conventions, touch/pen/controller input.

## Web standards and patterns

| Resource | What to consult | URL |
|---|---|---|
| W3C WAI | Accessibility standards, WCAG, ARIA, evaluation | https://www.w3.org/WAI/ |
| WCAG 2.2 / Quick Reference | Conformance criteria and techniques | https://www.w3.org/TR/WCAG22/ · https://www.w3.org/WAI/WCAG22/quickref/ |
| WAI-ARIA APG | Keyboard and focus patterns for web widgets | https://www.w3.org/WAI/ARIA/apg/ |
| MDN Web Docs | HTML, CSS, ARIA, Web APIs and browser compatibility | https://developer.mozilla.org/ |
| WHATWG HTML Living Standard | Normative HTML semantics | https://html.spec.whatwg.org/multipage/ |
| W3C Internationalization | Language, direction, locale-sensitive content | https://www.w3.org/International/ |
| web.dev | Responsive design, performance, forms, accessibility | https://web.dev/ |

## Other platform/desktop guidelines

| Resource | Use for | URL |
|---|---|---|
| GNOME Human Interface Guidelines | Linux/GNOME desktop conventions | https://developer.gnome.org/hig/ |
| KDE Human Interface Guidelines | KDE desktop conventions | https://develop.kde.org/hig/ |
| GOV.UK Design System | Public-service web patterns, accessibility and content style | https://design-system.service.gov.uk/ |
| U.S. Web Design System | Government design system patterns | https://designsystem.digital.gov/ |

## Games and HUDs

| Resource | What to consult | URL |
|---|---|---|
| Game Accessibility Guidelines | Inclusive game UX/UI practices | https://gameaccessibilityguidelines.com/ |
| Xbox Accessibility Guidelines | Platform-specific game accessibility guidance | https://learn.microsoft.com/en-us/gaming/accessibility/guidelines |
| Apple HIG — Games | Game UI patterns across Apple platforms | https://developer.apple.com/design/human-interface-guidelines/designing-for-games |
| Android game development | Input, performance and platform guidance | https://developer.android.com/games |
| Microsoft game accessibility | Additional Xbox/Windows game accessibility resources | https://learn.microsoft.com/en-us/gaming/accessibility/ |

## UX research and usability

| Resource | Use for | URL |
|---|---|---|
| Nielsen Norman Group | Heuristics, research methods, interaction and IA articles | https://www.nngroup.com/articles/ |
| Baymard Institute | E-commerce and form usability research | https://baymard.com/ |
| GOV.UK Service Manual — user research | Practical research methods and ethics | https://www.gov.uk/service-manual/user-research |
| W3C WAI evaluation guidance | Accessibility evaluation methods | https://www.w3.org/WAI/test-evaluate/ |
| Interaction Design Foundation | Design discipline overviews and literature | https://www.interaction-design.org/literature |

## Design systems and tokens

- Material Design 3 tokens/design systems: https://m3.material.io/foundations/design-tokens/overview
- W3C Design Tokens Community Group: https://www.w3.org/community/design-tokens/
- Storybook documentation: https://storybook.js.org/docs
- Apple HIG, Fluent 2 and Material accessible design pages above.

## Research note

When platform guidance conflicts with project conventions or cross-platform consistency goals, document the trade-off. Platform-native expectations (navigation, shortcuts, permissions, controls) usually win for native apps unless there is a strong product reason otherwise.
