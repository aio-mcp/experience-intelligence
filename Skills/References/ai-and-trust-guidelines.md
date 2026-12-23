# AI-Native Interface and Trust Guidelines — Reference Sources

Authoritative and recognised sources for designing AI/agentic interfaces, consent, privacy and trust-related UX. Use alongside the skills `ai-native-interface-design` and `trust-and-consent-design`. Verify current versions/requirements before relying on legal or version-sensitive details; this reference is awareness, not legal advice.

## Human-AI interaction and agentic UX

| Source | Use for | URL |
|---|---|---|
| Google PAIR — People + AI Guidebook | Human-centred AI design patterns: user needs, mental models, explainability, feedback, errors, trust | https://pair.withgoogle.com/guidebook |
| Microsoft HAX Toolkit / Guidelines for Human-AI Interaction | 18 validated human-AI interaction guidelines and design methods | https://www.microsoft.com/en-us/haxtoolkit/ai-guidelines/ |
| Apple Human Interface Guidelines | Platform conventions for intelligent features, permissions, privacy and generated content; consult current HIG topics | https://developer.apple.com/design/human-interface-guidelines/ |
| NIST AI Risk Management Framework (AI RMF 1.0) | Govern/map/measure/manage AI risks, transparency and human oversight | https://www.nist.gov/itl/ai-risk-management-framework |
| NIST AI 600-1 Generative AI Profile | Risk management for generative AI systems | https://nvlpubs.nist.gov/nistpubs/ai/NIST.AI.600-1.pdf |
| OECD AI Principles | Inclusive, human-centred, transparent and accountable AI | https://oecd.ai/en/ai-principles |
| EU AI Act (Regulation (EU) 2024/1689) | Transparency, high-risk AI obligations, human oversight (phased application) | https://eur-lex.europa.eu/eli/reg/2024/1689/oj |
| EU GDPR (Regulation (EU) 2016/679) | Lawful basis, consent, transparency, data subject rights | https://eur-lex.europa.eu/eli/reg/2016/679/oj |
| ICO guidance on AI and data protection | UK data-protection risk and best practice for AI | https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/artificial-intelligence/guidance-on-ai-and-data-protection/ |
| W3C WCAG 2.2 | Accessible authentication (3.3.8), error prevention (3.3.4), status messages (4.1.3), keyboard/focus/contrast | https://www.w3.org/TR/WCAG22/ |
| W3C WAI-ARIA Authoring Practices Guide | Accessible patterns for dialogs, comboboxes, live regions and generated controls | https://www.w3.org/WAI/ARIA/apg/ |

## Trust, consent, dark patterns and security UX

| Source | Use for | URL |
|---|---|---|
| FTC — Bringing Dark Patterns to Light (2022 staff report; summary hosted by Deceptive Design) | Deceptive design patterns, consent manipulation, subscription traps | https://www.deceptive.design/articles/bringing-dark-patterns-to-light/ |
| Deceptive Design (Harry Brignull) | Catalog and explanations of dark patterns | https://www.deceptive.design/ |
| OWASP Authentication Cheat Sheet | Secure, usable authentication flows and storage | https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html |
| California AG — CCPA | California consumer privacy rights (if applicable) | https://oag.ca.gov/privacy/ccpa |
| W3C WAI — Accessible authentication guidance | Cognitive-function tests and alternatives | https://www.w3.org/WAI/WCAG22/Understanding/accessible-authentication-minimum.html |
| Microsoft HAX / PAIR (above) | Explaining agent actions, uncertainty and user control | See links above |

## Content design, information architecture, data visualisation and validation (extended sources)

| Source | Use for | URL |
|---|---|---|
| GOV.UK content design | Plain-language, user-needs-led interface writing | https://www.gov.uk/guidance/content-design |
| Microsoft Writing Style Guide | Product/UI writing conventions and terminology | https://learn.microsoft.com/style-guide/welcome/ |
| Apple Style Guide | Apple interface terminology and style conventions | https://support.apple.com/guide/applestyleguide/welcome/web |
| Mailchimp Content Style Guide | Practical voice, tone and microcopy examples | https://styleguide.mailchimp.com/ |
| W3C WAI Writing for Web Accessibility | Accessible link, heading, label, alt-text writing | https://www.w3.org/WAI/tips/writing/ |
| Nielsen Norman Group — Information Architecture | IA research, navigation and findability | https://www.nngroup.com/topic/information-architecture/ |
| Rosenfeld, Morville & Arango — *Information Architecture* | Foundational IA methods and theory | ISBN 978-1-4919-1586-8 (O'Reilly, 2015) |
| Financial Times Visual Vocabulary | Choosing charts by data relationship | https://github.com/Financial-Times/chart-doctor/tree/main/visual-vocabulary |
| Data to Viz | Chart selection and caveats | https://www.data-to-viz.com/ |
| ColorBrewer | Perceptually informed, colour-blind-friendly palettes | https://colorbrewer2.org/ |
| Chartability | Accessible data visualisation heuristics | https://chartability.fizz.studio/ |
| Playwright visual comparisons | Screenshot-based visual regression testing | https://playwright.dev/docs/test-snapshots |
| Storybook visual testing | Component visual tests and review workflow | https://storybook.js.org/docs/writing-tests/visual-testing |
| web.dev — Cumulative Layout Shift | Measuring unintended layout shifts | https://web.dev/articles/cls |
| W3C WCAG-EM | Accessibility evaluation methodology | https://www.w3.org/WAI/test-evaluate/conformance/wcag-em/ |
| W3C ACT Rules | Test rules for accessibility conformance | https://www.w3.org/WAI/standards-guidelines/act/rules/ |

## Usage reminders

- Show intent before consequential agent execution; require explicit, specific consent proportional to risk; make actions reversible/auditable where possible.
- Never infer legal compliance from this list; confirm requirements with legal/compliance owners and current official texts.
- Prefer primary platform/standards documentation for version-sensitive details.
