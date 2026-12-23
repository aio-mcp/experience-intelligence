# Anti-pattern: Colour-Only Status

## What it looks like

Error, success, warning, selection, required or disabled states communicated only by changing colour (red border, green text, coloured dot) with no text, icon/shape, pattern or accessible state.

## Why it harms

- Users with colour-vision deficiency, low vision, monochrome/high-contrast modes or poor displays cannot distinguish states.
- Meaning is lost for screen readers unless the state is also semantic (`aria-invalid`, status message, error text).
- Colour can carry different cultural/contextual meanings and fails in greyscale print.

## Detection

Screenshots in grayscale/colour-blind simulations; DOM/accessibility tree lacking state/labels; red/green-only error/success; selected rows differing only by tint.

## Better approach

Pair colour with text/icon/shape/pattern/underline and programmatic state; ensure WCAG contrast for text/non-text/focus; write explicit messages. Example: error field = red border + error icon + message + `aria-invalid`/`aria-describedby`; status = label + icon + colour. See `colour-theory`, `accessibility`; patterns `inline-validation-with-error-summary`, `accessible-data-table`.
