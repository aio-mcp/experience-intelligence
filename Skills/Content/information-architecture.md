# Information Architecture and Navigation

Organising content and functionality so users can find, understand and move between things using their own mental models. Load with design-foundations and ux-research; apply with web-design, desktop-design, mobile-design, content-design and ai-native-interface-design.

## Core principle: user mental model over system architecture

Organise around the user's goals, tasks and language — not the application's internal architecture, database schema or org chart.

- Internal model: `Administration > System > Integrations > Payment Gateway > Endpoint Configuration`.
- User mental model: `Billing > Payment methods > Connect payment provider`.

Functionality should be grouped by what users are trying to accomplish and the concepts they recognise, even if that means one user-facing area composes several backend modules. Conversely, avoid exposing internal module boundaries as navigation.

## Organisation and taxonomy

- **Hierarchical organisation:** group content into a clear parent/child structure. Prefer meaningful breadth over deep chains: each level should have a clear purpose and enough siblings to be scannable, without overwhelming menus.
- **Categorisation and taxonomies:** define categories from research (card sorting, interviews, search logs, support data) and user vocabulary. Avoid overlapping categories with ambiguous membership; use cross-links/facets when an item belongs in several places.
- **Naming conventions:** labels determine findability. Use familiar, concrete nouns/verbs, consistent terminology and parallel phrasing across siblings. Avoid internal jargon, acronyms without expansion, vague "Miscellaneous/Other" buckets and mixed nouns/verbs.
- **Faceted classification:** for large catalogues, separate dimensions (type, status, date, owner, topic) and expose filters rather than building a deep tree.
- **Content relationships:** show related items, prerequisites, parents/children, "used by", recent/favourites and cross-references so users can navigate by association, not only hierarchy.

## Navigation models

Choose based on content size, task frequency, user expertise and platform:

- **Global + local navigation:** global exposes top-level product areas; local exposes sections/pages under the current area. Keep them visually and semantically distinct.
- **Hierarchical (tree) navigation:** good for nested content/workspaces; needs clear current-location indicator, expand/collapse and keyboard support.
- **Hub-and-spoke / task navigation:** landing hubs focus on primary tasks and status; good for dashboards and admin tools. Avoid endless hubs that add a click without information.
- **Search-first navigation:** best when content is large, long-tail or users know what they want. Pair with browse/facets for exploration and provide strong no-result recovery.
- **Contextual navigation:** inline links, related items, quick actions and contextual sidebars help users move within a task without climbing the global hierarchy. Don't duplicate every global path contextually.
- **Command palette / quick launcher:** complements navigation for experts; not a replacement for discoverable primary paths.
- **Matrix / mode navigation:** when users switch between workspaces or roles, make the current context explicit and preserve state.

## Findability and information scent

- **Findability:** can users locate known items and discover unknown ones? Test with real tasks, not just whether a tree exists.
- **Information scent:** labels, previews, counts and context should give users confidence that a link leads where they need. Weak/vague labels cause backtracking and search dependence.
- **Progressive disclosure:** show top-level choices first and reveal detail on demand; ensure hidden options remain discoverable through clear labels, search or "more" affordances. Do not hide essential navigation behind mystery icons or hover.
- **Navigation depth and breadth:** every extra level adds effort and lost context. Aim for the flattest structure that remains comprehensible. Use breadcrumbs and back behaviour to make depth recoverable.
- **Current location:** show where the user is through selected states, page titles, breadcrumbs and landmarks; keep `aria-current`/platform equivalents in sync.

## Specific navigation elements

- **Breadcrumbs:** show the hierarchical path for multi-level structures, not as a substitute for browser/app back; make ancestors clickable, current page non-link, and support long paths gracefully.
- **Tabs and segmented controls:** use for peer views within a context (not for navigation across top-level app areas if it breaks platform conventions); keep labels short and state clear.
- **Sidebars/drawers:** good for persistent section navigation on desktop/tablet; on mobile adapt to drawer/bottom navigation with clear open/close and focus management.
- **Search and filters:** keep search visible when search is a primary mode; provide suggestions/history, result counts, active facets and clear recovery on no results. Let users browse by facets even without a query.
- **Footer/help/utility navigation:** secondary legal, account, support and settings links belong where users expect them; don't overload primary navigation with everything.

## Complex application navigation

- Separate stable primary navigation (workspaces, major areas) from contextual navigation (selected item, folder, document) and from commands (toolbar/command palette/context menus).
- Preserve context when drilling into details: remember scroll, filters, selection and tab state on return.
- Support deep links and reproducible state where useful (URLs on web, document/workspace IDs in desktop apps) so users can share and return.
- Multi-document/workspace apps need clear identifiers, recent items, close/cleanup behaviour and workspace switching without losing work.
- Avoid duplicating the same destination under multiple names in different menus unless there is a clear user-model reason; keep terminology consistent across menus, shortcuts and search.

## Research and validation

- **Card sorting** (open/closed) to learn user groupings and labels; **tree testing** to validate findability in a proposed hierarchy before visual design.
- Use search logs, analytics (search exits, backtracking), support questions and usability tests to refine IA.
- Verify navigation with keyboard/screen reader, at narrow widths and with long/localised labels.

## Sources

- Nielsen Norman Group — Information architecture: https://www.nngroup.com/topic/information-architecture/
- Nielsen Norman Group — card sorting: https://www.nngroup.com/articles/card-sorting-definition/
- Rosenfeld, Morville & Arango, *Information Architecture: For the Web and Beyond*, 4th ed. (O'Reilly, 2015), ISBN 978-1-4919-1586-8.
- W3C WAI-ARIA Authoring Practices Guide (navigation patterns): https://www.w3.org/WAI/ARIA/apg/
- GOV.UK Design System navigation patterns: https://design-system.service.gov.uk/
- MDN ARIA navigation role and landmarks: https://developer.mozilla.org/en-US/docs/Web/Accessibility/ARIA
