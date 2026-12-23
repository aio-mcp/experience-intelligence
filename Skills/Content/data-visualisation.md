# Data Visualisation

Choosing and designing charts that answer a specific question accurately and accessibly. Load with design-foundations, visual-design, colour-theory and accessibility; pair with data-heavy-interfaces and information-architecture.

## Start with the question, not the chart

Before choosing a chart, write the question the visualisation must answer, the audience, the decision it supports, the data type (categorical, ordinal, continuous, temporal, geospatial, relational) and how many variables/series matter. Choose the encoding from the question — never choose a chart because it looks attractive.

| Question / data relationship | Appropriate visualisations | Cautions |
|---|---|---|
| Compare values across categories | Bar chart (vertical/horizontal), dot plot, lollipop | Start bar length at zero; order categories meaningfully (by value or natural order) |
| Change over time | Line chart, area chart (magnitude over time), step chart | Use lines for continuous time series; too many series becomes spaghetti — highlight/filter |
| Distribution of one variable | Histogram, density plot, box/violin plot, dot strip | Show sample size; bin width changes shape; box plots hide multimodality |
| Relationship between two variables | Scatter plot, bubble chart (third variable), connected scatter (time) | Avoid overplotting (opacity, sampling, density contours); bubble area must be proportional with clear legend |
| Part-to-whole | Stacked bar, 100% stacked bar, treemap, pie/donut only for few clear parts | Avoid many slices; pie angles are harder to compare precisely than bars |
| Hierarchical composition | Treemap, sunburst, stacked bars, tree | Nesting depth/area comparisons can be hard; label key nodes |
| Network / relationships | Node-link diagram, adjacency matrix, chord/arc | Legibility collapses with density; offer filtering/neighbourhood focus |
| Geospatial | Choropleth (rates/ratios, not raw counts if areas differ), proportional symbols, hexbin, point map | Normalise by population/area where needed; projection and legend clarity matter |
| Correlation matrix / many variables | Heatmap matrix, small multiples, parallel coordinates | Use perceptually ordered colour scales and clear labels |
| Flow / conversion | Sankey, funnel, waterfall | Label flows/stages; distinguish flow width meaning |
| Precise lookup | Table (with sorting/filtering) | A table is often the best "visualisation" |

For time series, a line chart is usually right; comparing unrelated categories is usually better as a bar chart; showing a single headline number may need no chart at all.

## Visual encoding, colour and scales

- Encode the most important quantitative comparison with the most accurate channel: position/length generally beat angle, area, colour/value or volume. Do not use area/radius to represent values without scaling area correctly; avoid bubbles where bars work.
- **Colour mapping:** use sequential palettes for ordered magnitude, diverging palettes only when there is a meaningful midpoint (e.g. zero change), and categorical palettes for unordered categories. Use colour-blind-safe, perceptual palettes; never rely on hue alone — add direct labels, patterns, shapes or position.
- **Axes and scales:** bars and area charts start at zero; line charts may use a non-zero baseline when justified but clearly label the scale and avoid exaggerating change. Use log scales only when orders of magnitude matter and label them clearly. Keep intervals and units consistent, label units/time zone, avoid dual y-axes unless essential (they invite false correlations) and never silently change baselines.
- **Legends and labels:** direct-label series where possible; provide legends when needed, axis titles/units, values on bars for few categories, annotations for events/thresholds, and a title that states the takeaway. Avoid rotated/truncated labels; support responsive label handling.
- **Uncertainty:** show error bars, confidence bands, sample sizes and missing data where decisions depend on them. Do not imply precision the data lacks; round appropriately.

## Interactivity, missing data and misleading patterns

- Provide interactive exploration only when it helps: hover/focus tooltips, crosshair, legend toggles, filtering, zoom/pan, brushing and linked views, detail-on-demand. Preserve state and provide keyboard alternatives; do not hide critical information only in hover tooltips.
- Always offer a non-visual path: accessible data table/summary, download data, text description of key insight and a labels/values view where feasible.
- **Missing data:** show gaps or explicit markers; do not interpolate silently or imply zero. Distinguish "not measured" from "measured zero". Note partial periods/sampling.
- **Avoid misleading visuals:** no 3D pie charts, no truncated axes on bars, no cherry-picked time windows, no misleading aggregation/smoothing, no overly wide bins, no rainbow/jet scales on data where order matters, no tiny multiples with incomparable scales, no truncated y-axis area charts.

## Accessibility

- Give every chart a meaningful title, summary/alt text describing the insight and key numbers, and a data table or machine-readable alternative. The accessible description should answer the same question for screen-reader users, not just say "bar chart".
- Ensure text, axes, gridlines and meaningful graphical objects meet WCAG non-text contrast (3:1 where applicable) and text contrast; do not rely on colour alone. Test in high contrast/forced-colors, dark/light themes and greyscale/colour-blind simulation.
- Make interactive elements keyboard reachable with visible focus and readable focus/tooltip content; tooltips should be hoverable/focusable/dismissible. Respect reduced-motion for animated transitions.
- Support reflow/zoom, responsive sizing, minimum readable label sizes and print/export where relevant.

## High-density information

- Use small multiples with shared scales for comparison, sparklines with context, heatmaps, aggregation and focus-plus-context rather than cramming many series into one chart.
- Prioritise the main insight; provide drill-down/filters for detail. Avoid chartjunk and excessive decoration that reduces data-ink ratio, but keep labels/context needed for interpretation.

## Design and validation workflow

1. State question, audience and decision.
2. Inspect data quality, types, distribution, missingness and units.
3. Choose chart/encoding and colour scale deliberately; justify the choice.
4. Design labels, annotations, legend, tooltip, empty/loading/error states and accessible alternative.
5. Implement with a suitable chart library; verify data accuracy against source.
6. Inspect rendered output across sizes/themes/zoom; test with keyboard, screen reader and colour-blind simulation; check against misleading patterns.

## Sources

- Financial Times Visual Vocabulary: https://github.com/Financial-Times/chart-doctor/tree/main/visual-vocabulary
- Data to Viz: https://www.data-to-viz.com/
- Datawrapper Academy: https://academy.datawrapper.de/
- ColorBrewer: https://colorbrewer2.org/
- Chartability (accessible charts): https://chartability.fizz.studio/
- WCAG 2.2 non-text contrast: https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html
- W3C WAI images and charts tutorials: https://www.w3.org/WAI/tutorials/images/
