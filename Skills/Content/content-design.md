# Content Design and Microcopy

Interface text is part of the interaction design, not decoration added after layout. Load with design-foundations, interaction-design and accessibility; apply with forms-and-data-entry, information-architecture and internationalisation.

## Principles

- **Clear over clever:** every label, message and instruction should help the user understand or act. Avoid jargon, internal codenames, idioms, humour in high-stakes moments and vague verbs.
- **Specific and action-oriented:** say what the control does or what happened. A button labelled "Continue" is usually less useful than "Create project", "Save changes" or "Send invoice" when the destination/action is known.
- **Concise but complete:** remove unnecessary words, but keep the information needed to decide and recover. Do not trade clarity for brevity.
- **Consistent:** one term per concept across navigation, buttons, headings, messages, documentation and support; use a shared glossary/voice-and-tone guide.
- **Human and respectful:** write to the user directly ("Your changes are saved"), avoid blame ("Invalid input" → "Enter a date in YYYY-MM-DD format"), and match the seriousness of the moment.
- **Plain language:** common words, short sentences, active voice, one idea per sentence. Aim for a broad reading level unless the audience is genuinely specialist.
- **Translation-friendly:** write complete sentences, avoid ambiguity/pronouns with unclear referents, no wordplay/puns, no concatenated fragments, use placeholders with context, leave room for expansion. Design text and layout together.

## Tone and audience

- Define voice (consistent personality) and tone (adjusts to situation: calm in errors, celebratory in success without overdoing it, direct in destructive confirmations).
- Match technical level to the audience: developer documentation can use precise API terms; end-user settings should translate them. If both audiences share a UI, put plain-language labels first with technical detail available on demand.
- Error tone: neutral, helpful, non-judgmental. Never blame the user or use exclamation marks for failures.
- Destructive tone: unambiguous and sober; state exactly what will happen.

## Where copy does interaction work

- **Button labels:** start with a verb and name the object/outcome ("Delete 3 files", "Send invite", "Export CSV"). Use "Cancel" for dismissing; avoid generic "OK" where the action can be named. In destructive confirmations, label the destructive button with the action, not "Yes".
- **Navigation terminology:** use users' words and mental models, not internal team/architecture names. Keep nouns stable across nav, page titles and breadcrumbs. Avoid clever or metaphorical labels for primary navigation.
- **Error messages:** state what went wrong, why (if known), and what to do next. Put field-specific errors near the field and give an error summary for forms. Examples: "We couldn't save your changes because the file is read-only. Save a copy instead." rather than "Operation failed."
- **Validation messages:** specific constraint and example: "Password must be at least 12 characters" not "Invalid password". Validate at helpful times; don't scold while typing.
- **Helper text and hints:** explain format or consequences before error occurs; keep concise and tied to the field group. Placeholders are examples, never the only label.
- **Empty states:** explain what will appear here and why it is empty (zero data vs no filter results vs error), then offer the next action ("Create your first project" / "Clear filters"). Avoid cute empty copy that hides the cause.
- **Onboarding instructions:** teach the minimum needed to reach first value; short, contextual, skippable/replayable, focused on user goals not feature tours.
- **Tooltips:** short supplementary explanation for unfamiliar controls; never the sole source of critical instructions, and must be keyboard accessible/dismissible.
- **Confirmation dialogs:** title states the specific action/question ("Delete project?"), body states scope and consequence, buttons name the choices. Avoid "Are you sure?" with no context.
- **Notifications and toasts:** say what happened and what to do next; lead with the outcome, include resource name, keep brief; don't expose sensitive content on lock screens/previews.
- **Loading/progress text:** describe what is happening ("Uploading 3 of 8 files…") rather than generic "Loading…" where waiting matters.
- **Success messages:** confirm completion specifically ("Invite sent to alex@example.com · Undo") rather than generic "Success".
- **Search/empty results:** show query/scope and recovery ("No results for 'x' in Projects. Search all files or clear filters").
- **Consent/permission prompts:** explain what is requested, why now, what happens if denied, and how to change it later.

## Consistency and content maintenance

- Maintain a terminology list, voice/tone guidance and standard messages (errors, confirmations, empty states) alongside the design system.
- Inventory strings, remove duplication, define owner/review path, and include copy review in design/QA — not as a last-minute substitute.
- Localise through proper message resources; never concatenate translated fragments; support plural/gender variants and translator context.

## Accessibility and internationalisation

- Link text should make sense out of context (avoid "Click here"); use descriptive headings, labels and accessible names that match visible text (Label in Name).
- Plain language helps users with cognitive disabilities and second-language readers. Provide text alternatives for icons/status and ensure error messages are announced.
- Write with expansion headroom; avoid fixed-width labels; test long German-like strings, RTL and CJK.

## Quick rewrite examples

| Weak | Better |
|---|---|
| "Continue" | "Create project" |
| "Operation failed" | "Couldn't save changes — the connection dropped. Try again." |
| "Invalid email" | "Enter an email address in the format name@example.com" |
| "No data" | "No invoices yet. Create an invoice to get started." |
| "Are you sure?" | "Delete 3 invoices? This can't be undone." |
| "Yes" / "No" | "Delete 3 invoices" / "Keep invoices" |

## Sources

- GOV.UK content design: https://www.gov.uk/guidance/content-design
- GOV.UK writing for GOV.UK: https://www.gov.uk/guidance/content-design/writing-for-gov-uk
- Microsoft Writing Style Guide: https://learn.microsoft.com/style-guide/welcome/
- Apple Style Guide: https://support.apple.com/guide/applestyleguide/welcome/web
- Mailchimp Content Style Guide: https://styleguide.mailchimp.com/
- W3C WAI Writing for Web Accessibility: https://www.w3.org/WAI/tips/writing/
- Federal Plain Language Guidelines: https://www.plainlanguage.gov/guidelines/
- Nielsen Norman Group microcopy and error-message articles: https://www.nngroup.com/
