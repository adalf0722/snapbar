# SnapBar

[繁體中文](README.md) · English · [SnapBar website](https://adalf0722.github.io/snapbar/en/)

**Select text. Keep your next action close.**

SnapBar is an open-source text-selection toolbar for Windows. Highlight text, press **Ctrl + Alt + V**, and copy or search beside your selection. Add your own search URLs and scripts to the toolbar.

**[Download the Windows x64 preview](https://github.com/adalf0722/snapbar/releases)** · Portable ZIP · MIT licensed

![Select NETSDK1045, press Ctrl + Alt + V to open SnapBar, and choose Search beside the text. The browser uses the same error code as the query.](site/assets/search-demo.gif)

Three-second demo. The toolbar is captured from SnapBar. The click and search results are illustrated.

## Why I built SnapBar

I wanted the next action to be right beside the text you just selected. If I hit an unfamiliar word in a document, I want to read the definition and pick up where I left off. If I hit an error code, I want to search for the exact text. Taking a few steps out of each task makes it easier to stay focused on the work.

⭐ If you like this project, please give it a star! [Open SnapBar on GitHub](https://github.com/adalf0722/snapbar)

## Get started

1. Open a preview release, expand **Assets**, and download `SnapBar-*-win-x64.zip`.
2. Extract the entire ZIP to one folder, then open `SnapBar.App.exe`. The unsigned, portable preview includes the .NET runtime.
3. Your first manual launch opens a practice window. Select a few sample words, press the shortcut shown, then click **Search** in the real toolbar (or **⋯**). Search sends those sample words to your search service and opens your browser. No AI account is needed.
4. After searching, the same window shows a completion message, an optional automatic-toolbar switch and tray instructions. **Maybe later** closes practice and opens settings; **Start using SnapBar** returns to the system tray. Reopen practice under **About and support → Get started**. Upgrades and background login launches do not automatically show it.
5. To use SnapBar in your work, select a sentence in Notepad or a browser, press **Ctrl + Alt + V** (or your configured shortcut), then choose **Copy** or **Search**.

Choose your language directly in practice or under **General → 語言 / Language**. New installations follow your Windows display language, with English used for unsupported languages. Existing installations keep Traditional Chinese until you change it.

Enable **Show toolbar automatically** under **General** to show the toolbar after dragging or double-clicking to select text. The default is manual activation. You can change the toolbar shortcut or assign direct Search, Copy, and OCR shortcuts under General.

Changing language updates settings and the tray immediately. Editor and result windows that are already open keep their language and contents; reopen them to use the new language. Your shortcuts, custom actions, AI instructions and OCR language priority remain unchanged.

## What you can do

- **Copy, cut, paste and search.** Read-only sources can still support Copy and Search. Select a complete HTTP/HTTPS URL or an absolute file path to use **Open link** or **Show in folder** from **⋯**.
- **Arrange your toolbar.** Pin up to nine actions, change their order, hide unused actions, or switch between icons and labels. Actions that do not fit move into **⋯**. You can also customize the search URL.
- **Rewrite with AI.** Configure your provider endpoint, model and any required API key under **AI services**. Then choose **AI rewrite** from **⋯**. Review or copy the result; replacement is offered only when the source is editable and revalidation succeeds. Provider charges may apply. Local compatible services can work without a key.
- **Look up words offline.** Import a StarDict 2.4.2 dictionary through the dictionary manager for the Dictionary action. Keep its `.ifo`, `.idx`, and `.dict` or `.dict.dz` together. UTF-8 plain-text definitions and phonetics are supported; dictionaries are supplied by you. Enable multiple dictionaries and view results by source.
- **Capture text with OCR.** Choose the OCR capture action from the tray menu or assign an OCR shortcut. Drag a rectangle on one screen; Esc cancels. Traditional Chinese and English recognition runs locally. Models are included; the OCR engine also needs the [Microsoft Visual C++ x64 runtime](https://learn.microsoft.com/en-us/cpp/windows/latest-supported-vc-redist). Correct the result before copying or searching it.

## Custom actions

Turn repeated text-processing tasks into one-click workflows, including formatting JSON, converting timestamps, cleaning up text, searching internal tools, and passing selected text to other applications.

- Create URL, PowerShell, Python 3, JavaScript (Node.js), and Launch App actions. Windows PowerShell is available by default on Windows. Python and JavaScript require their respective runtimes.
- Scripts receive selected text through `POPCLIP_TEXT`. Show results as plain text or Markdown, copy them to the clipboard, display a brief notification, or replace a revalidated selection.
- Open **Settings → Action bar → New action** to edit and test with sample text, or import and export `.snapbaraction` files. Scripts run with your Windows user permissions, so review the code and where it sends data before testing.

**[Custom Actions guide for users and AI agents](docs/custom-actions.md)** documents the import format, runtime contract, examples, safety practices, and testing workflow. Share it with ChatGPT, Codex, or another AI agent to generate a self-contained `.snapbaraction` file with the complete script embedded, ready to import and share.

Example prompt. “Follow the SnapBar Custom Actions guide to create an offline JSON formatter as a `.snapbaraction` file using JavaScript. Show the result in a window and include test cases.”

## If the toolbar does not appear

1. Click the SnapBar tray icon and open **About and support → Get started** to practice on sample text. The separate test window is still available in the diagnostics section for advanced checks.
2. Check the toolbar shortcut under **General**. If another app has reserved it, choose a different combination.
3. If only one app is affected, check selection compatibility under **Compatibility**. Sublime Text support needs explicit first-time setup of guarded key bindings; the choice is saved.

Passwords are rejected. Selection support varies between apps. If focus or selection changes, reselect the text before trying to replace it. Excluded apps skip automatic detection but remain available through the manual shortcut.

To report a selection problem, open **About and support → Diagnostics and tests**, click **Record the next 2 minutes**, and repeat the steps that caused the issue. If SnapBar closes unexpectedly, restart it and check the same page for an unexpected-exit notice. Click **Export diagnostics** to review and save a JSON report you can attach to your issue. The report excludes selected text and clipboard contents and stays local until you choose to share it.

## Background operation and updates

Closing settings leaves SnapBar running in the system tray. Click the tray icon to return to settings. Use **Quit SnapBar** to exit completely. Pausing automatic detection leaves the manual shortcut available.

Before updating, quit the previous copy from its tray menu, extract the new ZIP completely, and start the new executable. Settings and encrypted AI keys remain under the same Windows account. Login startup is optional under General; re-enable it after moving the application folder. There is no automatic updater.

## Your data

SnapBar first tries Windows UI Automation. Compatibility capture can temporarily use the clipboard and attempt to restore it; temporary text may appear in Windows clipboard history. Settings do not store selected source text or clipboard contents.

Search and URL actions send text to the chosen browser destination. Scripts receive text when executed. AI requests send text only when you explicitly run an instruction; keys are encrypted for your Windows account. OCR images stay in local memory, and dictionary lookup stays local.

## License

SnapBar is licensed under the [MIT License](LICENSE), which permits use, modification, distribution, and commercial use provided the copyright and license notices are retained. Third-party components and assets remain under their respective licenses; see [third-party notices](THIRD-PARTY-NOTICES.md), also included in the distribution.

## Help and development

- [Report an issue](https://github.com/adalf0722/snapbar/issues)
- [Package instructions](packaging/README.en.md)
- [Development and release guide (Traditional Chinese)](docs/development.md)
- [Validation record (Traditional Chinese)](docs/p0-validation.md)
