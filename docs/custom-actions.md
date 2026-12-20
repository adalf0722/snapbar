# SnapBar Custom Actions — authoring guide for users and AI agents

This guide describes SnapBar's custom action execution and interchange format. Use it to design, generate, review, test, and share actions that users can import directly into SnapBar on Windows.

## Authoring workflow

When a user asks for a custom action, establish the task, expected input and output, installed runtimes, and any external services or side effects. Choose the simplest action type that accomplishes the task.

Deliver a **single, self-contained `.snapbaraction` file** containing the complete action, including its script where applicable. Include a short description of its behavior, runtime prerequisites, any permissions or destinations, and sample inputs with expected results. Use the user's preferred language for names and instructions.

- Keep all action-specific logic in the `content` field. Prefer built-in language libraries and avoid calling separate `.ps1`, `.py`, `.js`, batch files, or other helper scripts. SnapBar exports the definition only, so external scripts, relative paths, and locally installed modules make a shared action harder to use.
- If a task genuinely needs an external executable, package, file, or service, disclose the dependency and setup instructions. Ask the user before adding an unexpected dependency. Never silently download or install code when an action runs.
- Default to a result window for text transformations so users can inspect and copy the result. Use direct replacement only when requested and appropriate for the workflow.
- Generate an importable definition and explain how to test it. Distinguish code you have actually tested from code awaiting verification on the user's machine.

## Choose an action type

| Type | `kind` | Typical uses | Input / prerequisite |
| --- | ---: | --- | --- |
| URL | 0 | Search, translation in a browser, issue lookup | Exactly one `***` placeholder in an HTTP(S) URL |
| PowerShell | 1 | Text transformations, Windows and .NET operations | `$env:POPCLIP_TEXT`; built-in Windows PowerShell by default |
| JavaScript | 2 | JSON, regular expressions, text formatting | `process.env.POPCLIP_TEXT`; Node.js |
| Python | 3 | Data conversion, parsing, text processing | `os.environ.get('POPCLIP_TEXT', '')`; Python 3 |
| Launch App | 4 | Open a desktop application with discrete arguments | Absolute `.exe` path; optional selection placeholders |

URL actions open the resolved address in the default browser. SnapBar percent-encodes the selected text automatically. Keep the destination host fixed and prefer HTTPS. A URL template is limited to 2,048 UTF-16 code units, and the resolved address to 8,192. The placeholder belongs after the scheme and authority, for example `https://example.com/search?q=***`. The separate built-in Search setting uses `{query}` instead.

Launch App actions pass each element of `arguments` as an individual process argument, expanding `{selection}` to raw selected text or `{selection:url}` to percent-encoded text. Set `useSelection` to `true` exactly when the arguments contain one of these case-sensitive placeholders. Use actual argument boundaries without adding shell quotes. Check how the target executable interprets arguments, especially values beginning with `-` or `/`. Avoid launching general-purpose shells with untrusted selection arguments.

## Importable file format

Use a UTF-8 JSON file with a `.snapbaraction` extension, a top-level `version` and one `action` object. Use numeric enum values and camelCase property names. Version `2` is the current export format for URL and script actions, and version `3` is required for Launch App actions. Version `1` is readable for legacy selection-based non-launch actions.

```json
{
  "version": 2,
  "action": {
    "id": "custom-9e77ca0b562a4cf5a3cd4fd7c41fd1de",
    "name": "Format JSON",
    "kind": 2,
    "icon": "terminal",
    "content": "try {\n  const data = JSON.parse(process.env.POPCLIP_TEXT ?? '');\n  process.stdout.write(JSON.stringify(data, null, 2));\n} catch {\n  console.error('Invalid JSON input.');\n  process.exitCode = 1;\n}",
    "output": 4,
    "timeoutSeconds": 10,
    "interpreterPath": null,
    "useSelection": true
  }
}
```

| Field | Contract |
| --- | --- |
| `id` | `custom-` followed by a 32-digit hexadecimal GUID without hyphens. SnapBar generates a new ID on import. |
| `name` | Nonblank, up to 32 UTF-16 code units, no control characters. |
| `kind` | Numeric action type from the table above. |
| `icon` | Icon identifier, e.g. `terminal`, `globe`, `search`, `spark`. Invalid identifier syntax falls back to `spark`. |
| `content` | Complete inline script, URL template, or absolute `.exe` path. General limit is 32,768 UTF-16 code units. URL templates have the shorter limit specified above. |
| `output` | Numeric output mode from the next table. Use `0` for URL and Launch App actions. |
| `timeoutSeconds` | Integer from 1 to 300 for scripts. Default 10. Use 10 for URL and Launch App, which do not use this script timeout. |
| `interpreterPath` | `null` for automatic runtime discovery, or the absolute path of an existing compatible `.exe`. Use `null` for URL and Launch App. |
| `useSelection` | `true` to pass the selection. Scripts with `false` receive an empty string. URL actions require `true`. |
| `arguments` | Required only for Launch App. Array of strings, possibly empty. Omit for other action types. |

Keep the whole file at most 256 KiB. Use a JSON serializer to escape script newlines, quotes and backslashes correctly. Do not include comments, trailing commas, duplicate property names, Markdown fences, credentials, or placeholder paths in a file presented as ready to use. Launch App arguments cannot contain NUL and have a combined limit of 32,768 UTF-16 code units including separators, before and after substitution; Windows can impose additional command-line limits.

## Script input and output

Read the selection exclusively as data from `POPCLIP_TEXT`. SnapBar supplies an environment variable, with a maximum script input length of 32,768 UTF-16 code units and no NUL characters. The selection may include Unicode, spaces, line breaks, quotes, and shell metacharacters. An action can disable selection input to run with an empty string.

Write the intended result to standard output (stdout), and concise, non-sensitive error information to standard error (stderr). Exit with zero for success and a nonzero exit code for failure. A successful process that writes stderr may still route its result and display a diagnostic, so signal failures explicitly. Finish the entire transformation before emitting its result. Preserve significant whitespace and avoid adding a final newline unless the task calls for it.

| `output` | Mode | Behavior |
| ---: | --- | --- |
| 0 | None | Completes without routing stdout. Useful for actions with an intentional side effect. |
| 1 | Clipboard | Copies stdout to the Windows clipboard. |
| 2 | ReplaceSelection | Revalidates the editable source and selection before pasting stdout into the original target. Empty output is not pasted. |
| 3 | Hud | Shows a short-lived result notification. |
| 4 | Window | Shows a persistent plain-text result window, with copy and Apply when available. Recommended default. |
| 5 | Markdown | Shows a persistent Markdown result window, with copy and Apply when available. Copy and Apply use the original output text. |

Output routing is a SnapBar feature for scripts. The script itself must avoid unnecessary clipboard, keyboard, file, or network operations. If the source is no longer valid, automatic write-back can be blocked. Result windows can remain available after focus changes, with Apply dependent on source revalidation. Selection-independent actions can also use supported direct shortcuts without a selection when they do not request `ReplaceSelection`.

## Runtime behavior and performance

- PowerShell defaults to Windows PowerShell (`powershell.exe`), runs without a profile or interactive prompts, and uses a UTF-8 bootstrap with process execution-policy bypass. Write Windows PowerShell 5.1-compatible code unless explicitly targeting `pwsh.exe` through `interpreterPath`.
- SnapBar finds `python.exe` and `node.exe` in its inherited `PATH`. Python requires version 3 and uses UTF-8, unbuffered output. JavaScript runs as a local Node.js script with CommonJS support. Use a fully qualified interpreter path if runtime discovery fails, and restart SnapBar after changing environment variables if needed.
- SnapBar saves the inline source to a temporary file for each run, launches a fresh interpreter, captures UTF-8 stdout and stderr separately, and attempts to remove temporary files. Do not assume a particular working directory, persistent interpreter state, or a project-local module directory.
- Keep scripts short and non-interactive, with bounded input processing and output. Prefer the standard library, avoid repeated subprocesses and network requests for local work, and use a URL or Launch App action when it already meets the need.
- Set a realistic timeout. SnapBar terminates the script process tree using a Windows Job Object on completion, cancellation or timeout. Each captured stream is limited to 262,144 UTF-16 code units. Exceeding that limit or timing out fails the run. An explicitly launched application has separate behavior: SnapBar starts the process without capturing its output or applying the script timeout.
- For authorized HTTP requests, specify an independent request timeout shorter than the action timeout, limit response size, and surface useful errors without echoing sensitive input or headers. Do not retry side-effecting requests blindly.

## Safety and sharing

Scripts and launched programs execute with the current Windows user's permissions. Process timeouts, output limits, and selection revalidation are execution guardrails. They do not restrict filesystem access, network access, environment variables, subprocess permissions, or undo actions a script has already performed.

As an action author or AI agent, follow these practices:

- Treat all selected text and external responses as untrusted data. Never evaluate them as code or interpolate them into shell commands, executable names, SQL, or templates that interpret code. Use parsers, parameterized queries, fixed executables and separate argument arrays.
- Prefer local transformations. For actions that send text externally, identify the destination, data sent, purpose, and possible charges before delivery. Use only destinations authorized by the user. URL encoding protects URL structure but is not encryption.
- Keep secrets out of the action file, stdout, stderr and URLs. If a service requires credentials, document a user-managed environment variable or another explicit credential source; do not expect SnapBar's built-in AI service keys to be exposed to scripts.
- Avoid changing files, opening arbitrary paths, writing the clipboard directly, simulating keyboard input, or modifying system settings unless required by the user's task. Validate targets and use literal paths. For destructive or irreversible operations, require an explicit user decision before generating or testing a live action, and offer a dry-run mode where appropriate.
- Inspect every imported definition before executing it, including the interpreter path, arguments, full script, and any external calls. Importing or saving a definition does not execute it. Testing a script or Launch App action does execute it with real user permissions and can cause side effects.
- Test with disposable sample text. Diagnostic output can show captured stdout and stderr to the user; avoid dumping selected text, credentials, or environment details into errors. Review diagnostics before sharing them.

## Self-contained examples

The JSON formatter above is a complete JavaScript action. Use the following standalone snippets as the `content` for additional actions, with `version: 2`, `useSelection: true` and `output: 4`, a unique ID and a descriptive name. All three examples use only the corresponding runtime's built-in libraries.

### PowerShell — collapse whitespace

```powershell
$ErrorActionPreference = 'Stop'
$text = $env:POPCLIP_TEXT
$result = ($text -replace '\s+', ' ').Trim()
[Console]::Write($result)
```

Input `  Hello   SnapBar  ` produces `Hello SnapBar`. Newlines and tabs are deliberately collapsed to spaces.

### Python — count lines and Unicode code points

```python
import os

text = os.environ.get('POPCLIP_TEXT', '')
print(f'Lines: {len(text.splitlines())}\nCode points: {len(text)}', end='')
```

Input `你好` produces `Lines: 1` and `Code points: 2` on separate lines. The code-point count includes whitespace and is distinct from the count of user-perceived grapheme clusters.

### JavaScript — format JSON

```javascript
try {
  const data = JSON.parse(process.env.POPCLIP_TEXT ?? '');
  process.stdout.write(JSON.stringify(data, null, 2));
} catch {
  console.error('Invalid JSON input.');
  process.exitCode = 1;
}
```

Input `{"name":"SnapBar","enabled":true}` produces indented JSON; invalid JSON fails with a diagnostic. JavaScript numbers may lose precision when parsing integers outside the safe integer range, so use a suitable parser or another runtime when exact numeric preservation is required.

### URL — look up a selected word in a browser

Use `kind: 0`, `output: 0`, `useSelection: true` and the template `https://en.wiktionary.org/wiki/***` as `content`. Input `hello world` resolves with `hello%20world` in the URL path. Running the action opens the browser and shares the query with that destination.

### Launch App — search with Everything

See the complete [Everything Search action](examples/everything-search.snapbaraction) for a version 3 definition. It requires Everything to be installed at the specified path; users with a different installation location must edit the executable path. `arguments` is `["-url", "es:{selection:url}"]`. The existing app interprets these arguments and performs the search.

## Import, test and share

1. Open SnapBar settings, then **Action bar → Import…** (動作列 → 匯入…). Select the `.snapbaraction` file, inspect the JSON in the review window, and confirm the import. Alternatively use **New action** (新增動作) and enter the definition manually.
2. Open the action's editor. Check the action type, the full inline content, the runtime path, the output mode and selection setting. For Launch App, also check the executable and every argument.
3. Enter sample text in the editor. Test with ordinary input, empty or whitespace input when relevant, multiline text, Traditional Chinese and emoji, quotes and shell metacharacters, and malformed input if the action parses a structured format. Verify output and errors, including exact whitespace using the editor's whitespace display. Use reasonable maximum-size inputs if the task may involve large text.
4. URL tests preview the destination without opening it. Script tests run the script and show captured results without routing the output into the user's document or clipboard. Launch App tests actually start the application with the previewed arguments. Use disposable data for anything with side effects.
5. Save and enable the action, then select disposable text in an editable app such as Notepad, press the configured SnapBar shortcut (default `Ctrl + Alt + V`) and choose the action. Verify the requested output mode in actual use. For replacements, also check that an invalid or changed selection cannot be overwritten.
6. Export the finished action from its menu in Action bar settings. Share the single `.snapbaraction` file together with a short description of any runtime or external dependencies and representative test cases. The exported file contains the full inline source, so inspect it for credentials and user-specific paths first.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Runtime unavailable | Install the required runtime, check the inherited PATH, or enter the correct absolute interpreter executable path. |
| Module missing | Use the standard library if possible. Otherwise install the documented dependency into the interpreter selected for this action. |
| Script fails | Review its exit code and editor diagnostics. Check malformed input, runtime compatibility, and whether the code handles errors explicitly. |
| Timeout or output too large | Bound processing and output, shorten external calls, or adjust the timeout within the supported range. |
| Unexpected line breaks | Write to stdout without an implicit trailing newline and check the whitespace preview. |
| Import rejected | Check valid JSON, file size, numeric enums, version, required fields, ID syntax, and duplicate fields. |
| Replace unavailable | Re-select text in an editable source and run the action again. Focus, selection identity, and source permissions must pass revalidation. |
| Launch fails | Confirm the `.exe` path exists and its arguments match the application's own command-line interface. |

## Implementation reference

When working against a specific SnapBar checkout or release, verify the supported schema and execution contract against its implementation:

- [Custom action definition, validation and interchange](../src/SnapBar.Core/CustomActions.cs)
- [Windows script and application runner](../src/SnapBar.Windows/CustomActionRunner.cs)
- [Web destination policy](../src/SnapBar.Core/WebActionPolicy.cs)
- [Editor and test workflow](../src/SnapBar.App/ActionEditorWindow.cs)
- [Output routing](../src/SnapBar.App/ActionOutputRouter.cs) and [selection revalidation](../src/SnapBar.App/SelectionController.CustomActions.cs)
- [Action runner tests](../tests/SnapBar.Windows.Tests/CustomActionRunnerTest.cs) and [action definition tests](../tests/SnapBar.Tests/ActionCatalogTests.cs)
