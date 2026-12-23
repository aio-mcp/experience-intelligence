# Anti-pattern: Chatbot Navigation Mirror

## What it looks like

A conversational/AI interface reproduces the application's entire navigation tree, menu structure or full configuration form in chat, requiring users to walk through many generic steps instead of expressing intent.

## Why it harms

- Violates the AI-native principle: expose only the information/controls needed for the current task, not the whole application's navigation.
- Forces users to learn internal structure through a slow text channel; increases turns, ambiguity and abandonment.
- Dumps irrelevant options/fields; hides task-relevant controls in walls of text; fails to use generated review UI where it would be clearer.

## Detection

Bot replies with long menus of every section/option; users must pick through navigation levels to do simple tasks; full settings form pasted into chat; no intent interpretation, defaults or contextual suggestions.

## Better approach

Start from the user's stated outcome; infer safe defaults; ask only focused clarifications; generate a minimal review/confirmation interface for decisions needing consent; expose only task-relevant options/controls and a route to full UI when needed. Consider whether a dashboard, command palette, generated form or direct execution is the better modality. See `ai-native-interface-design`; patterns `clarifying-question-card`, `generated-review-form`.
