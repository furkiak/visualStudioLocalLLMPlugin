# Changelog

All notable changes to the Local LLM Plugin for Visual Studio.

## [Unreleased]

### Fixed
- On a small screen, such as a 1080p laptop at 150%, the Settings window was taller than the screen and its Save button could be out of reach. Every window now fits the screen; the assistant also fits a 1080p screen at 200%.

## [4.1.0] — 2026-12-23

### Changed
- The assistant no longer blocks Visual Studio. It is an independent window with its own UI thread: keep it open next to the editor, edit, build and debug while an answer is being written.
- Press Ctrl+1 again while it is open to bring it to the front and hand it the new selection. The conversation continues.
- It has its own taskbar button and minimizes on its own instead of taking Visual Studio with it.

### Added
- If the code was edited after the assistant read it, Apply does not overwrite it. The window says so, stays open and copies the result to the clipboard.
- A test project (`tests/LLLMPluginModern.Tests`, 87 xUnit tests) for the Markdown reader, `<think>` filtering, text tools, prompt building, endpoint normalization and the settings service, including the 3.x migration. The build workflow runs it before a release or Marketplace publish.

## [4.0.1] — 2026-12-12

### Fixed
- At high display scales (e.g. 250%) Windows' own minimize / maximize / close buttons showed through the title bar and covered the model picker (#6).
- The assistant window can be minimized: it minimizes Visual Studio with it and comes back when Visual Studio is restored (#6).
- Long provider and model names are trimmed in the title bar; the full model name is the tooltip (#6).

## [4.0.0] — 2026-10-11

### Added
- Liquid Glass interface for every window: glass surfaces, capsule buttons, traffic-light window controls, aurora backdrop and an animated glow while the model writes. Dark and light themes follow the Visual Studio theme; Windows 11 acrylic backdrop.
- Streaming answers for Ollama, LM Studio / OpenAI-compatible servers, OpenAI, Anthropic and Google Gemini, with cancellation (Esc).
- Conversations with follow-up questions, Regenerate and Use as input.
- Quick actions: Explain, Refactor, Fix bugs, Optimize, Document, Unit tests, Review.
- Markdown rendering, code cards with Copy/Apply, and a separate thought process for reasoning models.
- Insert below (Ctrl+Shift+Enter), partial apply of highlighted text, column-selection apply.
- Text tools: sort A→Z / Z→A, reverse lines, remove empty lines, trim trailing whitespace, UPPERCASE, lowercase.
- Settings: per-provider profiles, model list, connection test, temperature, max tokens, idle timeout, system prompt, theme and translucency.
- Editor right-click menu entry; Visual Studio 2026 and Arm64 support.

### Changed
- Editor changes go through the Visual Studio editor API as a single undo transaction; only code is applied, indentation is matched and line endings are kept.
- API keys are encrypted with Windows DPAPI and stored per provider; the Gemini key is sent in a header.
- Removed the dependency-injection container and polyfill packages that could conflict inside Visual Studio.
- Default models updated; retired defaults are replaced when 3.x settings are migrated.

### Fixed
- Visual Studio could crash when a request failed; the busy state could get stuck.
- Shift+Enter could insert “AI Thinking…” or an error message into the code.
- Requests to local models timed out after 100 seconds.
- `localhost` endpoints were ignored for OpenAI and Anthropic.
- Switching providers carried the previous API key over.
- Text tools dropped the final line break; Remove duplicates removed blank lines.
- Enter sent the prompt while editing code; Ctrl+Enter did nothing.
- A corrupt settings file broke the extension; applying to non-text documents crashed.

## [3.0.0]
- Rebuilt with MVVM; added Gemini, OpenAI and Anthropic providers.

## [1.2.5]
- Support for Visual Studio 2015, 2017 and 2019.
