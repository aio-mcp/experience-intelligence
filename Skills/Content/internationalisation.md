# Internationalisation and Localisation

Internationalisation (i18n) is an architectural and design consideration, not simply translating text after implementation. Localisation (l10n) adapts a product for a specific locale. Load with design-foundations; pair with accessibility, responsive-design and forms-and-data-entry.

## Core standards and concepts

- **Unicode and UTF-8:** store and exchange text in Unicode; use UTF-8 end-to-end (database, API, files, HTML). Handle supplementary characters (emoji, CJK extensions) and combining marks correctly; avoid assumptions that one code point equals one user-perceived character or one byte.
- **Locale identifiers / language tags:** use BCP 47 tags (`en`, `en-GB`, `zh-Hans-CN`, `ar-EG`, `sr-Latn-RS`). Distinguish language from region: a language does not uniquely identify a country/format; a locale combines language and regional conventions. Never infer formatting solely from language, and never assume one language maps to one locale or script.
- **Resource-based localisation:** externalise all user-facing strings (including validation, errors, notifications, accessibility labels, alt text, empty states, date/time formats, plural fragments, app/store metadata). Avoid string concatenation of translated sentence fragments; use full sentences with placeholders/ICU MessageFormat or platform equivalents so grammar can change.
- **Pluralisation and gender/grammar:** use locale-aware plural rules (CLDR plural categories: zero/one/two/few/many/other) via ICU/Intl/Platform APIs rather than `if count == 1`. Support grammatical gender/declension variations where needed, and never hard-code word order.
- **Formatting:** use locale-aware APIs (Intl on web/JS, ICU, .NET CultureInfo, Apple/Rust/Java equivalents) for dates, times, numbers, decimals, grouping, currencies, measurement units, percentages, lists and relative time. Do not manually format with fixed separators/symbols. Currency symbols have variable position/width; include currency code where clarity matters.
- **Time zones and calendars:** store instants in UTC, display in user's chosen time zone; avoid ambiguous local times; show zone labels where users collaborate across zones. Support locale calendars (Gregorian, Buddhist, Japanese, Islamic, Hebrew, etc. where relevant), first day of week, weekend definitions and date order. Do not assume Sunday/Monday week start or month/day order.
- **Text expansion and contraction:** translated strings can be much longer or shorter than source. Design flexible layouts (no fixed-width buttons/containers that clip, no text baked into images). German/Finnish often expand; CJK may be more compact; plan for at least ~30–40% expansion where possible and test with actual translations.
- **Font coverage:** choose fonts with glyphs for target scripts/languages or robust fallback chains; test diacritics, CJK, Arabic/Hebrew, Devanagari, Thai, emoji. Avoid relying on one font for all scripts; consider line-height differences.
- **Cultural conventions:** colours, icons, gestures, imagery, humour, examples, names, addresses, honorifics and symbols carry cultural meaning. Validate with native reviewers; avoid assumptions based on your own culture.

## Right-to-left and bidirectional text

- Support RTL layout logically: mirror navigation direction, reading order, icons with direction (back/forward arrows, progress) and asymmetrical controls where appropriate; keep media/numbers/logos unmirrored.
- Use logical CSS properties and flow-relative values: `margin-inline-start/end`, `padding-inline-start/end`, `inset-inline-start/end`, `border-inline-start`, `text-align: start/end`, `gap` in logical directions; avoid hard-coded left/right in reusable layouts. Use `dir="rtl"` / `dir="auto"` and `unicode-bidi`/`isolate` correctly for mixed-direction text.
- Mixed LTR/RTL strings (URLs, code, brand names, numbers, file names) need isolation (`<bdi>`, `dir` attributes or Unicode isolates) to avoid reordering bugs. Test whole-app RTL mirroring, not just translated strings.
- Numbers, dates, phone numbers and identifiers often remain LTR within RTL sentences; use bidi controls/formatting appropriately.

## Internationalisation architecture

- Externalise strings from day one; use stable message keys with translator context/descriptions, screenshots or comments. Avoid key names that leak default English grammar.
- Design for language switching (settings, per-user preference, fallback chain) without losing state; persist locale-aware preferences sensibly.
- Locale-aware sorting/collation (Intl.Collator/ICU) and searching (case folding, diacritic handling, accent-insensitive options, tokenisation for CJK). Do not compare locale strings with naive `<`/`>` or lowercase for user-visible sorting.
- Locale-aware input and validation: accept varied phone/address/postal formats, names with one or multiple parts, non-Latin digits where appropriate, decimal comma vs point, different date entry orders. Avoid rigid validation that rejects valid international data.
- Request/transmission formats use stable standards (ISO 8601/RFC 3339 timestamps with offsets, ISO 4217 currency codes, BCP 47 language tags, E.164 where appropriate); format for display in the user's locale.
- Translation resources must stay maintainable: versioned, reviewed, with plural/gender variants, do-not-translate lists, length constraints documented and automated checks for missing/unused keys.

## Testing i18n

- Pseudo-localisation (accented/expanded strings) to catch truncation, wrapping and hard-coded text.
- Actual translations for key languages including RTL (Arabic/Hebrew), CJK, German and a long-word language; inspect layouts, dialogs, tables, forms, charts and emails.
- Locale matrix testing for dates/times, numbers, currency, time zones, calendars, sorting and search.
- Verify locale switching, fallback behaviour, missing-key handling and accessibility labels/ARIA text are localised too.
- Check fonts/glyph coverage, text direction, input formatting and validation with international sample data.

## Sources

- W3C Internationalization: https://www.w3.org/International/ and Q&A: https://www.w3.org/International/questions/
- Unicode Standard: https://www.unicode.org/ ; UAX #9 Bidi: https://www.unicode.org/reports/tr9/
- CLDR: https://cldr.unicode.org/ ; ICU: https://icu.unicode.org/
- BCP 47 (RFC 5646): https://www.rfc-editor.org/rfc/rfc5646
- MDN Intl: https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Intl
- MDN CSS logical properties: https://developer.mozilla.org/en-US/docs/Web/CSS/CSS_logical_properties_and_values
- Fluent localization syntax: https://projectfluent.org/ ; ICU MessageFormat: https://unicode-org.github.io/icu/userguide/format_parse/messages/
