# Design Documentation Sources

Authoritative sources to consult before making platform-specific, accessibility, internationalisation or interaction-design decisions. Prefer primary documentation and recognised standards over blog posts or secondary summaries. Third-party articles may supplement research but should not override authoritative specifications without a defensible reason.

Always record the source URL, relevant version/publication date where it matters, and which design decision it supports. Platform guidelines and specifications evolve: verify current versions before relying on version-sensitive details. Retrieve progressively for the decision at hand; do not fetch every document by default.

## General design, UX and accessibility

| Source | Use for | URL |
|---|---|---|
| W3C / WAI | Web accessibility standards, WCAG, WAI-ARIA, evaluation guidance | https://www.w3.org/WAI/ |
| WCAG 2.2 | Requirement baseline; Quick Reference for criteria and techniques | https://www.w3.org/TR/WCAG22/ · https://www.w3.org/WAI/WCAG22/quickref/ |
| WCAG 3 (draft) | Track evolving standard only; not binding unless project adopts it | https://www.w3.org/TR/wcag-3.0/ |
| WAI-ARIA 1.2 | Roles, states, properties | https://www.w3.org/TR/wai-aria-1.2/ |
| WAI-ARIA Authoring Practices Guide (APG) | Keyboard/focus patterns for custom widgets | https://www.w3.org/WAI/ARIA/apg/ |
| W3C Internationalization | Language, script, direction, locale guidance | https://www.w3.org/International/ |
| MDN Web Docs | HTML/CSS/JS/ARIA/APIs, practical browser references | https://developer.mozilla.org/ |
| WHATWG HTML Living Standard | Normative HTML semantics and behaviour | https://html.spec.whatwg.org/multipage/ |
| Nielsen Norman Group | Usability heuristics, UX research and interaction articles | https://www.nngroup.com/articles/ |
| Baymard Institute | Large-scale e-commerce/form usability research | https://baymard.com/ |
| The A11Y Project | Practical accessibility checklists and patterns | https://www.a11yproject.com/ |
| WebAIM | Accessibility guidance and contrast checker | https://webaim.org/ |
| Inclusive Components | Accessible component pattern guidance | https://inclusive-components.design/ |
| GOV.UK Design System / Service Manual | Evidence-based public-service patterns and research guidance | https://design-system.service.gov.uk/ · https://www.gov.uk/service-manual |
| U.S. Web Design System | Government design system and accessibility patterns | https://designsystem.digital.gov/ |
| web.dev | Responsive design, performance, forms, accessibility courses | https://web.dev/ |

## Apple platforms

| Source | Use for | URL |
|---|---|---|
| Apple Human Interface Guidelines | Design principles, platform and component conventions (iOS, iPadOS, macOS, watchOS, tvOS, visionOS) | https://developer.apple.com/design/human-interface-guidelines/ |
| Apple Accessibility | VoiceOver, Dynamic Type, AssistiveTech and inclusive design | https://developer.apple.com/accessibility/ |
| Apple Developer Documentation | Platform APIs, SwiftUI/UIKit/AppKit/WatchKit/visionOS | https://developer.apple.com/documentation/ |
| SF Symbols | Platform iconography | https://developer.apple.com/sf-symbols/ |

Note: HIG pages change with OS releases; check the current OS version and availability of components.

## Microsoft platforms

| Source | Use for | URL |
|---|---|---|
| Microsoft Fluent 2 | Design language, tokens, components, accessibility | https://fluent2.microsoft.design/ |
| Windows app design | Windows UX, controls, input, layout, accessibility | https://learn.microsoft.com/windows/apps/design/ |
| WinUI 3 | Native Windows UI framework guidance | https://learn.microsoft.com/windows/apps/winui/winui3/ |
| Microsoft Accessibility | Narrator, Magnifier, UI Automation, accessible app design | https://www.microsoft.com/accessibility |
| Inclusive Design Toolkit | Microsoft inclusive design methods | https://inclusive.microsoft.design/ |

## Android and Material Design

| Source | Use for | URL |
|---|---|---|
| Material Design 3 | Components, colour, type, motion, layout, accessibility | https://m3.material.io/ |
| Android Design & Plan | Android platform design guidance | https://developer.android.com/design |
| Android Accessibility | Semantics, TalkBack, targets, testing | https://developer.android.com/guide/topics/ui/accessibility |
| Android app quality / core app quality | Platform quality and compatibility guidance | https://developer.android.com/docs/quality-guidelines |

## Internationalisation and standards

| Source | Use for | URL |
|---|---|---|
| W3C Internationalization | Language tags, bidi, script, locale-aware content | https://www.w3.org/International/ |
| Unicode Standard / UAX #9 | Unicode, bidirectional algorithm | https://www.unicode.org/ · https://www.unicode.org/reports/tr9/ |
| CLDR | Locale data (formats, plural rules, week data) | https://cldr.unicode.org/ |
| ICU | Locale-aware formatting, plural, collation | https://icu.unicode.org/ |
| BCP 47 (RFC 5646) | Language tag structure | https://www.rfc-editor.org/rfc/rfc5646 |
| MDN Intl | Browser locale-aware APIs | https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl |

## Games and HUDs

| Source | Use for | URL |
|---|---|---|
| Game Accessibility Guidelines | Inclusive game design across motor, cognitive, visual, auditory needs | https://gameaccessibilityguidelines.com/ |
| Xbox Accessibility Guidelines | Platform-specific game accessibility requirements and best practices | https://learn.microsoft.com/en-us/gaming/accessibility/guidelines |
| Apple HIG — Games | Game design conventions across Apple platforms | https://developer.apple.com/design/human-interface-guidelines/designing-for-games |
| Android game development | Input, performance and platform guidance | https://developer.android.com/games |
| Microsoft game accessibility | Xbox/Windows game accessibility resources | https://learn.microsoft.com/en-us/gaming/accessibility/ |

## Research workflow reminders

1. Identify the platform, framework and versions in the project before consulting sources.
2. Consult the primary standard/guideline for each significant decision.
3. Check dates/versions on standards and platform docs; note when something is a draft or deprecated.
4. Distinguish mandatory requirements (WCAG AA, platform requirements, legal obligations) from heuristics, opinion and emerging research.
5. Record sources alongside the design decision they support. Keep fetched content only as current as the decision requires.
6. When sources conflict, prefer the binding/project-required standard and explain the trade-off.
