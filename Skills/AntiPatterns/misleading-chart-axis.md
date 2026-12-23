# Anti-pattern: Misleading Chart Axis or Encoding

## What it looks like

Bar/area charts truncated at a non-zero baseline; inconsistent or unlabelled scales; dual y-axes implying relationships; 3D/pie/area distortions; rainbow colour on ordered data; cherry-picked time ranges; missing units/sources; hover-only values; no accessible alternative.

## Why it harms

- Exaggerates or understates differences and invites false conclusions.
- Users cannot compare series reliably or reproduce values; colour/vision accessibility fails.
- Undermines trust in data and decisions made from dashboards or reports.

## Detection

Check bar/area baselines; axis ticks/units/labels; scales across small multiples; series colour/labels; data source/time window; grayscale/colour-blind view; keyboard/screen-reader/table alternative.

## Better approach

Start bars/areas at zero; label axes/units/time zone/source; use honest consistent scales (label log/non-zero line axes clearly); direct-label or provide legends; use colour-blind-safe palettes with patterns/labels; show uncertainty/missing data; provide accessible summary/table and keyboard tooltips. Start from the question and choose the chart by data relationship. See `data-visualisation`, `colour-theory`, `accessibility`.
