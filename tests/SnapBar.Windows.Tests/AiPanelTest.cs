using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SnapBar.App;
using SnapBar.Core;
using SnapBar.Windows;

internal static class AiPanelTest
{
    [DllImport("user32.dll")] private static extern bool OpenClipboard(nint window);
    [DllImport("user32.dll")] private static extern bool CloseClipboard();
    private static IEnumerable<T> Children<T>(DependencyObject item) where T : DependencyObject
    {
        if (item is T match) yield return match;
        for (var n = 0; n < VisualTreeHelper.GetChildrenCount(item); n++)
            foreach (var child in Children<T>(VisualTreeHelper.GetChild(item, n))) yield return child;
    }
    private static Button Button(Window window, string id) => Children<Button>(window).Single(b => AutomationProperties.GetAutomationId(b) == id);
    private static void Snapshot(Window window, string name)
    {
        window.UpdateLayout(); var content = (FrameworkElement)VisualTreeHelper.GetChild(window, 0);
        var image = new RenderTargetBitmap(Math.Max(1, (int)content.ActualWidth), Math.Max(1, (int)content.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        var visual = new DrawingVisual();
        using (var drawing = visual.RenderOpen())
        {
            var bounds = new Rect(0, 0, content.ActualWidth, content.ActualHeight);
            drawing.DrawRectangle(window.Background, null, bounds);
        }
        image.Render(visual); image.Render(content); var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(image));
        var directory = Path.Combine(TestPaths.Repository, "artifacts", "ai-panel"); Directory.CreateDirectory(directory);
        using var stream = File.Create(Path.Combine(directory, name)); png.Save(stream);
    }
    private sealed class Client : IAiTextClient
    {
        public int Calls;
        public Func<string, string, CancellationToken, Task<AiTextResult>> Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, "A clearer English version."));
        public Task<AiTextResult> ExecuteAsync(AiProviderProfile profile, string key, string source, string instruction, CancellationToken token) { Calls++; return Handler(source, instruction, token); }
    }
    public static int Run(bool preview = false)
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown }; var exit = 1; var passed = 0;
        var directory = Path.Combine(Path.GetTempPath(), "snapbar-ai-panel-" + Guid.NewGuid().ToString("N"));
        void Check(bool condition, string name) { if (!condition) throw new InvalidOperationException(name); passed++; Console.WriteLine("PASS " + name); }
        app.Startup += async (_, _) =>
        {
            AiPanelWindow? panel = null; Window? unrelated = null; Process? fixture = null; SelectionController? controller = null; HwndSource? owner = null;
            using var backup = new ClipboardBackup(); var captured = false;
            try
            {
                owner = new HwndSource(new HwndSourceParameters("SnapBar AI checks") { Width = 1, Height = 1, WindowStyle = 0 });
                if (!OpenClipboard(owner.Handle)) throw new InvalidOperationException("Clipboard busy");
                try { Check(backup.Capture() == "ok", "AI fixture preserves original clipboard"); captured = true; } finally { CloseClipboard(); }
                var preferences = new AiPreferences(directory); var settings = preferences.Settings;
                var compatible = settings.Profiles.Single(p => p.Id == "compatible") with { Model = "fixture-model" };
                Check(preferences.TrySave(settings with { SelectedProfileId = compatible.Id, Profiles = settings.Profiles.Select(p => p.Id == compatible.Id ? compatible : p).ToArray() }, out _), "AI fixture uses isolated configured service without credentials");
                var client = new Client();
                AiManagementTest.Run(directory, Check);
                await AiIconTest.RunAsync(directory, Check, Snapshot);
                await AiServicesTest.RunAsync(directory, Check, Snapshot);
                var snapshot = new SelectionSnapshot("ui", new(0, 1, 1), "# Literal source\n**keep original markers**", new(100, 100, 50, 20), false, 1, 43);
                panel = new(snapshot, preferences, client: client); panel.Show(); panel.Activate(); await Task.Delay(100);
                Check(Children<TextBlock>(panel).Any(x => AutomationProperties.GetAutomationId(x) == "AiActiveProvider"
                        && x.IsVisible && x.Text == UiNames.Provider(compatible))
                    && Children<TextBlock>(panel).Any(x => AutomationProperties.GetAutomationId(x) == "AiActiveModel"
                        && x.IsVisible && x.Text == "fixture-model"),
                    "AI panel visibly names the saved provider and model");
                Border Pane(string id) => Children<Border>(panel).Single(b => AutomationProperties.GetAutomationId(b) == id);
                var originalPane = Pane("AiOriginalPane"); var resultPane = Pane("AiResultPane");
                Check(originalPane.IsVisible && resultPane.IsVisible && !Button(panel, "AiCopy").IsEnabled
                    && Children<FlowDocumentScrollViewer>(originalPane).Any(v => new TextRange(v.Document.ContentStart, v.Document.ContentEnd).Text.Contains("**keep original markers**")), "AI opens with literal original and an explained result placeholder");
                Check(await AiClipboardTest.CopyExactAsync(panel, "AiCopyOriginal", snapshot.Text), "AI original copy is available before generation");
                Check(!Children<Expander>(panel).Single().IsExpanded, "AI category filter starts collapsed"); Snapshot(panel, "original.png");
                var list = Children<ScrollViewer>(panel).Single(s => AutomationProperties.GetAutomationId(s) == "AiCommandList");
                var initialCommands = Children<Button>(panel).Where(b => AutomationProperties.GetAutomationId(b).StartsWith("AiPrompt_", StringComparison.Ordinal)).ToArray();
                Check(initialCommands.Length == 7 && initialCommands.All(b => b.ActualHeight > 0)
                    && Children<Button>(panel).Any(b => AutomationProperties.GetAutomationId(b) == "AiPrompt_convert-zh-script"),
                    "AI standard window lists all seven default commands including script conversion");
                TextBlock Text(string id) => Children<TextBlock>(panel).Single(t => AutomationProperties.GetAutomationId(t) == id);
                Check(Text("AiSourceStatus").Text.Contains("複製原文") && !Text("AiSourceStatus").Text.Contains("複製結果"),
                    "AI readonly original status refers to original text");
                var initialInputY = panel.CommandInput.TranslatePoint(new Point(), panel).Y;
                var initialInputHeight = panel.CommandInput.ActualHeight;
                panel.CommandInput.Text = string.Join("\n", Enumerable.Repeat("Multiline instruction", 8)); panel.UpdateLayout();
                Check(panel.CommandInput.ActualHeight > initialInputHeight && panel.CommandInput.ActualHeight <= 120,
                    "AI instruction input grows for multiline text with a bounded height"); Snapshot(panel, "multiline-input.png");
                panel.CommandInput.Clear(); panel.UpdateLayout();
                Button(panel, "AiPrompt_improve").Focus(); await Task.Delay(40);
                var pinTool = Button(panel, "AiPin_improve");
                Check(pinTool.Opacity == 1 && pinTool.Focus() && pinTool.IsKeyboardFocused,
                    "AI row management is revealed by keyboard focus and remains reachable"); panel.CommandInput.Focus();
                var composition = new TextComposition(InputManager.Current, panel.CommandInput, "測"); panel.CommandInput.Text = "composition fixture";
                panel.CommandInput.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice, composition) { RoutedEvent = TextCompositionManager.PreviewTextInputStartEvent });
                panel.CommandInput.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(panel), 0, Key.Enter) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
                Check(client.Calls == 0 && !panel.Session.Busy, "AI IME composition confirmation Enter never submits a request");
                panel.CommandInput.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice, composition) { RoutedEvent = TextCompositionManager.PreviewTextInputEvent }); panel.CommandInput.Clear();
                var category = (ComboBox)Children<Expander>(panel).Single().Content; category.SelectedItem = "寫作"; panel.CommandInput.Text = "translate";
                Check(Children<Button>(panel).Any(b => AutomationProperties.GetAutomationId(b) == "AiPrompt_translate-en"), "AI search ignores current browsing category");
                await panel.SubmitAsync("Translate to English", "translate-en");
                Check(panel.Session.Current?.Text == "A clearer English version." && panel.CommandInput.Text.Length == 0 && panel.Session.BasisId == panel.Session.Current.Id, "AI completion consumes submitted search and prepares continuation");
                panel.UpdateLayout();
                Check(Math.Abs(panel.CommandInput.TranslatePoint(new Point(), panel).Y - initialInputY) < 1,
                    "AI input position stays fixed when continuation controls appear");
                Check(Text("AiExecutionLabel").Text == "· 翻成英文" && !Button(panel, "AiPreviousVersion").IsVisible && !Button(panel, "AiNextVersion").IsVisible,
                    "AI first saved-command result uses its name and hides unnecessary history arrows"); Snapshot(panel, "saved-command-result.png");
                string? seenSource = null; client.Handler = (source, _, _) => { seenSource = source; return Task.FromResult(new AiTextResult(true, "Clear English.")); };
                panel.CommandInput.Text = "再短一點"; await panel.SubmitAsync(panel.CommandInput.Text);
                Check(seenSource == "A clearer English version." && panel.Session.Current?.BasisLabel == "第 1 版", "AI next rewrite uses prior result rather than original");
                Check(Text("AiExecutionLabel").Text == "· 自訂指令" && Button(panel, "AiPreviousVersion").IsVisible,
                    "AI free instructions use a friendly label and multiple versions expose history");
                var delayed = new TaskCompletionSource<AiTextResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                client.Handler = (_, _, _) => delayed.Task; panel.CommandInput.Text = "pending"; var pending = panel.SubmitAsync("pending");
                panel.UpdateLayout();
                Check(Math.Abs(panel.CommandInput.TranslatePoint(new Point(), panel).Y - initialInputY) < 1,
                    "AI progress and stop controls preserve input position while processing");
                panel.CommandInput.Text = "new draft";
                Children<FrameworkElement>(panel).Single(t => AutomationProperties.GetAutomationId(t) == "AiOriginalText").Focus();
                Check(originalPane.IsVisible && resultPane.IsVisible, "AI pending request keeps original and previous result visible together");
                delayed.SetResult(new(true, "third result")); await pending;
                Check(panel.CommandInput.Text == "new draft" && panel.Session.BasisLabel == "第 2 版" && originalPane.IsVisible && resultPane.IsVisible,
                    "AI completion preserves new draft and rewrite basis while showing both texts");
                var versions = panel.Session.Versions.Count; client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(false, Status: "authentication"));
                await panel.SubmitAsync("failure"); Check(panel.Session.Versions.Count == versions && panel.Session.Current?.Text == "third result", "AI failure preserves the latest completed result");
                panel.UpdateLayout();
                Check(!Button(panel, "AiReplace").IsVisible && Button(panel, "AiCopy").IsVisible, "AI readonly source offers copying without replacement");
                Check(Button(panel, "AiCopy").Background == ActionUi.Accent && Button(panel, "AiCopy").Foreground == Brushes.White,
                    "AI readonly result has an emphasized copy action with readable contrast");
                Snapshot(panel, "readonly-result.png"); panel.Width = 680; panel.Height = 500; panel.UpdateLayout(); Snapshot(panel, "small.png");
                Check(panel.CommandInput.ActualWidth > 200 && Button(panel, "AiCopy").ActualWidth > 0, "AI minimum window preserves command and footer controls");
                Check(originalPane.ActualHeight > 60 && resultPane.ActualHeight > 100
                    && resultPane.TranslatePoint(new Point(), panel).Y >= originalPane.TranslatePoint(new Point(0, originalPane.ActualHeight), panel).Y,
                    "AI narrow reader stacks two usable panes without hiding either text");
                panel.Width = 1100; panel.Height = 650; panel.UpdateLayout();
                Check(resultPane.TranslatePoint(new Point(), panel).X > originalPane.TranslatePoint(new Point(originalPane.ActualWidth, 0), panel).X
                    && Math.Abs(resultPane.TranslatePoint(new Point(), panel).Y - originalPane.TranslatePoint(new Point(), panel).Y) < 1,
                    "AI wide reader places original and result side by side"); Snapshot(panel, "comparison-wide.png");
                panel.Width = 800; panel.Height = 650;
                panel.UpdateLayout();
                var readerArea = Pane("AiReaderArea");
                var commandArea = Pane("AiCommandArea");
                var hideCommands = Button(panel, "AiToggleCommands");
                var showCommands = Button(panel, "AiShowCommands");
                var readerWidth = readerArea.ActualWidth;
                var hidePosition = hideCommands.TranslatePoint(new Point(), panel);
                Check(commandArea.IsAncestorOf(hideCommands) && hideCommands.IsVisible && !showCommands.IsVisible,
                    "AI collapse control belongs to the visible command pane");
                hideCommands.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); panel.UpdateLayout();
                Check(!commandArea.IsVisible && readerArea.ActualWidth > readerWidth + 260
                    && originalPane.IsVisible && resultPane.IsVisible && panel.CommandInput.Text == "new draft" && panel.Session.Current?.Text == "third result",
                    "AI hiding commands expands comparison while preserving draft and history"); Snapshot(panel, "comparison-collapsed.png");
                Check(showCommands.IsVisible && showCommands.IsKeyboardFocused
                    && (showCommands.TranslatePoint(new Point(), panel) - hidePosition).Length < 6,
                    "AI collapsed command entry keeps its position and receives keyboard focus");
                showCommands.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); panel.UpdateLayout();
                Check(commandArea.IsVisible && !showCommands.IsVisible && panel.CommandInput.IsKeyboardFocused && panel.CommandInput.Text == "new draft",
                    "AI showing commands restores input focus and draft");
                var longInstruction = string.Join("\n", Enumerable.Repeat("保留原意並改善語氣，不添加未提供的資訊。", 250));
                client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, "third result"));
                await panel.SubmitAsync(longInstruction); panel.UpdateLayout();
                ContentControl Reader() => Children<ContentControl>(panel).Single(c => AutomationProperties.GetAutomationId(c) == "AiResultContent");
                Check(Reader().ActualHeight >= 100, "AI long instruction leaves normal result reader usable");
                panel.Width = 680; panel.Height = 500; panel.UpdateLayout();
                Check(Reader().ActualHeight >= 100, "AI long instruction leaves minimum-size result reader usable"); Snapshot(panel, "long-instruction.png");
                Button(panel, "AiInstructionDetails").RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                var details = panel.OwnedWindows.Cast<Window>().Single(); details.UpdateLayout();
                Check(Children<TextBox>(details).Single(t => AutomationProperties.GetAutomationId(t) == "AiFullInstruction") is { IsReadOnly: true } full
                    && full.Text == longInstruction && full.VerticalScrollBarVisibility == ScrollBarVisibility.Auto,
                    "AI full instruction remains readable in owned scrollable plain-text window"); details.Close();
                panel.Width = 800; panel.Height = 650;
                delayed = new(TaskCreationOptions.RunContinuationsAsynchronously); client.Handler = (_, _, _) => delayed.Task;
                pending = panel.SubmitAsync("late"); panel.InvalidateTarget(); delayed.SetResult(new(true, "late ignored")); await pending;
                Check(panel.Session.Current?.Text == "third result" && !panel.TargetValid, "AI invalidated target rejects a client completion that ignored cancellation");
                Check(await AiClipboardTest.CopyExactAsync(panel, "AiCopyOriginal", snapshot.Text), "AI invalidated source still offers exact original copying");
                Check(await AiClipboardTest.CopyExactAsync(panel, "AiCopy", "third result"), "AI result copy stays independent from original reading and copying");
                Check(Text("AiSourceStatus").Text.Contains("複製結果"), "AI invalidated result status matches its copy action");
                var settingsDialog = new AiSettingsWindow(preferences) { Owner = panel }; settingsDialog.Show(); settingsDialog.Activate();
                var settingsHandle = new WindowInteropHelper(settingsDialog).Handle; Native.SetForegroundWindow(settingsHandle);
                Console.WriteLine("WAITING: activate SnapBar · AI 設定 if necessary (up to 60 seconds)");
                var settingsDeadline = DateTime.UtcNow.AddSeconds(60);
                while (Native.GetForegroundWindow() != settingsHandle)
                { if (DateTime.UtcNow > settingsDeadline) throw new InvalidOperationException("AI settings fixture must be foreground"); await Task.Delay(50); }
                Check(panel.HasForeground, "AI owned service settings remain part of panel foreground"); Snapshot(settingsDialog, "service-settings.png"); settingsDialog.Close();
                var savedPrompt = new AiPrompt("fixture-prompt", "測試指令", "Return concise text.", "自訂", "fixture");
                Check(preferences.TrySave(preferences.Settings with { Prompts = preferences.Settings.Prompts.Append(savedPrompt).ToArray(), PinnedIds = preferences.Settings.PinnedIds.Append(savedPrompt.Id).ToArray() }, out _)
                    && new AiPreferences(directory).Settings.Prompts.Any(p => p.Id == savedPrompt.Id), "AI prompt and pin persist independently of session text");
                var stored = File.ReadAllText(Path.Combine(directory, "ai.json")); Check(!stored.Contains("third result") && !stored.Contains("new draft") && !stored.Contains(snapshot.Text), "AI persisted settings omit source drafts and results");
                panel.Close(); panel = null;

                await AiPromptEditorTest.RunAsync(preferences, directory, Check, Snapshot);
                await AiToolboxTest.RunAsync(directory, Check, Snapshot);
                await AiComparisonTest.RunAsync(directory, Check, Snapshot);

                panel = new(snapshot, preferences, client: client); panel.Show(); panel.Activate();
                var english = string.Join(" ", Enumerable.Repeat("A reading panel should keep natural spacing between words as a paragraph wraps across several lines. The document can become longer without stretching each line to meet the right edge. Readers should be able to follow the text and reach its final sentence.", 4)) + " Final English sentence.";
                var chinese = string.Concat(Enumerable.Repeat("閱讀長文時，文字應自然換行，保留原有內容及標點。較長的結果可以捲動閱讀，最後一行也應完整顯示。", 12)) + "中文最後一句。";
                var markdown = "# Reading example\n\n" + english + "\n\n## 中文段落\n\n" + chinese + "\n\n- Keep **bold** text and `inline code`.\n- Preserve the second list item.\n\n> A quoted sentence remains readable.\n\nFinal Markdown sentence.";
                foreach (var sample in new[] { (Name: "english", Text: english), (Name: "chinese", Text: chinese), (Name: "markdown", Text: markdown) })
                {
                    client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, sample.Text));
                    await panel.SubmitAsync("Long reading fixture"); panel.UpdateLayout();
                    await panel.Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                    var viewer = Children<FlowDocumentScrollViewer>(Children<ContentControl>(panel).Single(c => AutomationProperties.GetAutomationId(c) == "AiResultContent")).Single(); viewer.ApplyTemplate(); panel.UpdateLayout();
                    Check(viewer.Document.TextAlignment == TextAlignment.Left && viewer.Document.Blocks.OfType<Paragraph>().All(p => p.TextAlignment == TextAlignment.Left),
                        "AI long " + sample.Name + " stays left aligned after viewer template initialization");
                    Snapshot(panel, "long-" + sample.Name + ".png");
                    var scroll = Children<ScrollViewer>(viewer).Single(); scroll.ScrollToBottom(); panel.UpdateLayout();
                    await panel.Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                    var end = viewer.Document.ContentEnd.GetNextInsertionPosition(LogicalDirection.Backward)!.GetCharacterRect(LogicalDirection.Backward);
                    var bottom = ((FrameworkElement)scroll.Content).TransformToAncestor(scroll).TransformBounds(end);
                    Check(scroll.ScrollableHeight > 0 && Math.Abs(scroll.VerticalOffset - scroll.ScrollableHeight) < 1
                        && !bottom.IsEmpty && bottom.Top >= 0 && bottom.Bottom <= scroll.ActualHeight + 1,
                        "AI long " + sample.Name + " exposes the complete last line at scroll end"); Snapshot(panel, "long-" + sample.Name + "-bottom.png");
                }
                Check(await AiClipboardTest.CopyExactAsync(panel, "AiCopy", markdown), "AI long Markdown copying preserves the exact raw response");
                panel.Width = 680; panel.Height = 500; panel.UpdateLayout();
                var smallViewer = Children<FlowDocumentScrollViewer>(Children<ContentControl>(panel).Single(c => AutomationProperties.GetAutomationId(c) == "AiResultContent")).Single(); var smallScroll = Children<ScrollViewer>(smallViewer).Single();
                smallScroll.ScrollToBottom(); panel.UpdateLayout();
                await panel.Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                var last = smallViewer.Document.ContentEnd.GetNextInsertionPosition(LogicalDirection.Backward)!.GetCharacterRect(LogicalDirection.Backward);
                var smallBottom = ((FrameworkElement)smallScroll.Content).TransformToAncestor(smallScroll).TransformBounds(last);
                Check(smallViewer.Document.TextAlignment == TextAlignment.Left && !smallBottom.IsEmpty && smallBottom.Top >= 0 && smallBottom.Bottom <= smallScroll.ActualHeight + 1,
                    "AI minimum-size Markdown reader keeps alignment and its final line visible"); Snapshot(panel, "long-markdown-small-bottom.png");
                panel.Close(); panel = null;

                var start = new ProcessStartInfo(TestPaths.AppExecutable) { UseShellExecute = false }; start.ArgumentList.Add("--fixture"); fixture = Process.Start(start)!;
                async Task ForegroundFixture()
                {
                    fixture.Refresh(); Native.SetForegroundWindow(fixture.MainWindowHandle);
                    Console.WriteLine("WAITING: activate SnapBar P0 — Test Fixture if necessary (up to 60 seconds)");
                    var until = DateTime.UtcNow.AddSeconds(60);
                    while (Native.GetIdentity(Native.GetForegroundWindow())?.ProcessId != fixture.Id)
                    { if (fixture.HasExited || DateTime.UtcNow > until) throw new InvalidOperationException("AI test fixture must be foreground"); await Task.Delay(50); fixture.Refresh(); }
                }
                await ForegroundFixture(); await Task.Delay(150); fixture.Refresh();
                var element = AutomationElement.FromHandle(fixture.MainWindowHandle).FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.AutomationIdProperty, "EditableSample"));
                var value = (ValuePattern)element.GetCurrentPattern(ValuePattern.Pattern); var before = value.Current.Value;
                client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, "AI fixture replacement"));
                controller = new(owner, TestPaths.ProbeExecutable); controller.ConfigureAi(preferences, client);
                var shortcutPrompt = preferences.Settings.Prompts.First();
                string? shortcutInstruction = null;
                client.Handler = (_, instruction, _) => { shortcutInstruction = instruction; return Task.FromResult(new AiTextResult(true, "Direct AI fixture result")); };
                await controller.CaptureAsync(false, 0, 0, TextAction.Ai, shortcutPrompt.Id);
                panel = controller.ActiveAiWindow ?? throw new InvalidOperationException("Direct AI shortcut did not open the panel");
                var directDeadline = DateTime.UtcNow.AddSeconds(4);
                while (panel.Session.Busy && DateTime.UtcNow < directDeadline) await Task.Delay(20);
                Check(shortcutInstruction == shortcutPrompt.Instruction && panel.Session.Current?.Text == "Direct AI fixture result"
                    && value.Current.Value == before, "direct AI shortcut runs only the selected command and leaves the source unchanged");
                panel.Close(); panel = null; await ForegroundFixture(); element.SetFocus();
                client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, "AI fixture replacement"));
                await controller.CaptureAsync(false, 0, 0); Check(controller.ActiveSelection is { Editable: true }, "AI captures an editable original selection");
                var selectedText = controller.ActiveSelection!.Text;
                await controller.ExecuteAsync(TextAction.Ai); panel = controller.ActiveAiWindow ?? throw new InvalidOperationException("AI panel did not open");
                async Task ForegroundPanel()
                {
                    panel.Activate(); Console.WriteLine("WAITING: activate SnapBar · AI 改寫 if necessary (up to 60 seconds)"); var until = DateTime.UtcNow.AddSeconds(60);
                    while (!panel.HasForeground) { if (DateTime.UtcNow > until) throw new InvalidOperationException("AI panel must be foreground"); await Task.Delay(50); }
                }
                await ForegroundPanel(); await Task.Delay(250);
                Check(controller.ActiveSelection != null && panel.TargetValid, "AI foreground timer preserves source while native panel owns focus");
                var managementCompletion = new TaskCompletionSource<AiTextResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                client.Handler = (_, _, _) => managementCompletion.Task;
                var managementRequest = panel.SubmitAsync("Disposable management request");
                var management = new Window { Title = "SnapBar management fixture", Width = 420, Height = 260, Content = new TextBox { Text = "Disposable management content" } };
                void ShowManagement(SettingsCategory category) { management.Show(); management.Activate(); }
                preferences.SettingsHost = management; preferences.SettingsRequested += ShowManagement;
                try
                {
                    Check(panel.RequestManagement(SettingsCategory.AiCommands), "AI management action routes to the registered settings host");
                    await Task.Delay(250);
                    Check(panel.HasCaptureForeground && !panel.HasForeground && !panel.Topmost && panel.Session.Busy
                        && panel.TargetValid && controller.ActiveSelection != null,
                        "AI registered management foreground preserves pending capture without granting panel foreground");
                    managementCompletion.SetResult(new(true, "Disposable management result")); await managementRequest;
                    var managerHandle = new WindowInteropHelper(management).Handle;
                    Check(panel.Session.Current?.Text == "Disposable management result" && value.Current.Value == before
                        && Native.GetForegroundWindow() == managerHandle,
                        "AI completion in settings preserves result without writing or stealing settings focus");
                    await ForegroundPanel();
                    Check(panel.TargetValid && controller.ActiveSelection != null,
                        "AI returning directly from settings retains the validated source session");
                    panel.RequestManagement(SettingsCategory.AiServices); await Task.Delay(250);
                    var sequenceBeforeManagementApply = Native.GetClipboardSequenceNumber();
                    await panel.ApplyAsync();
                    Check(panel.Session.Current?.Text == "Disposable management result" && value.Current.Value == before
                        && Native.GetForegroundWindow() == managerHandle && Native.GetClipboardSequenceNumber() == sequenceBeforeManagementApply,
                        "AI completion in settings preserves result while Apply cannot write copy or steal settings focus");
                }
                finally
                {
                    preferences.SettingsRequested -= ShowManagement; preferences.SettingsHost = null;
                    management.Close();
                }
                panel.Close(); panel = null;
                await ForegroundFixture(); element.SetFocus();
                var managementRange = ((TextPattern)element.GetCurrentPattern(TextPattern.Pattern)).DocumentRange.Clone();
                managementRange.MoveEndpointByRange(TextPatternRangeEndpoint.End, managementRange, TextPatternRangeEndpoint.Start);
                managementRange.MoveEndpointByUnit(TextPatternRangeEndpoint.End, TextUnit.Character, selectedText.Length); managementRange.Select();
                await controller.CaptureAsync(false, 0, 0);
                Check(controller.ActiveSelection?.Text == selectedText, "AI fresh capture follows a deliberately rejected off-panel Apply");
                await controller.ExecuteAsync(TextAction.Ai); panel = controller.ActiveAiWindow!; await ForegroundPanel();
                Check(panel.Topmost, "AI panel restores its topmost placement when reactivated after settings");
                client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, "AI fixture replacement"));
                await panel.SubmitAsync("rewrite"); Snapshot(panel, "editable-result.png");
                await panel.ApplyAsync(); await Task.Delay(200);
                var rangeMatches = value.Current.Value == "AI fixture replacement" + before[selectedText.Length..];
                var sourceForeground = Native.GetIdentity(Native.GetForegroundWindow())?.ProcessId == fixture.Id;
                var clipboardMatches = Clipboard.GetText() == "AI fixture replacement";
                if (!rangeMatches || !sourceForeground || !clipboardMatches)
                    Console.WriteLine($"APPLY DIAGNOSTIC range-matches={rangeMatches}; source-foreground={sourceForeground}; clipboard-matches={clipboardMatches}; panel-visible={panel.IsVisible}; target-valid={panel.TargetValid}");
                Check(rangeMatches && sourceForeground && clipboardMatches,
                    "AI replacement revalidates restores source and changes only original selected range");
                panel = null; value.SetValue(before); element.SetFocus();
                var range = ((TextPattern)element.GetCurrentPattern(TextPattern.Pattern)).DocumentRange.Clone();
                range.MoveEndpointByRange(TextPatternRangeEndpoint.End, range, TextPatternRangeEndpoint.Start); range.MoveEndpointByUnit(TextPatternRangeEndpoint.End, TextUnit.Character, 7); range.Select();
                await controller.CaptureAsync(false, 0, 0); await controller.ExecuteAsync(TextAction.Ai); panel = controller.ActiveAiWindow!;
                await ForegroundPanel(); await panel.SubmitAsync("rewrite");
                delayed = new(TaskCreationOptions.RunContinuationsAsynchronously); client.Handler = (_, _, _) => delayed.Task; pending = panel.SubmitAsync("late external");
                unrelated = new Window { Title = "SnapBar unrelated AI fixture", Content = new TextBox { Text = "Disposable unrelated text" }, Width = 300, Height = 180 };
                unrelated.Show(); unrelated.Activate(); await Task.Delay(250); var unrelatedHandle = new WindowInteropHelper(unrelated).Handle;
                Check(controller.ActiveSelection == null && !panel.TargetValid, "AI external foreground invalidates target and cancels pending generation");
                var sequence = Native.GetClipboardSequenceNumber(); delayed.SetResult(new(true, "late must not apply")); await pending; await panel.ApplyAsync();
                Check(panel.Session.Current?.Text == "AI fixture replacement" && value.Current.Value == before
                    && Native.GetForegroundWindow() == unrelatedHandle && Native.GetClipboardSequenceNumber() == sequence,
                    "AI stale completion cannot replace copy or steal unrelated foreground");
                unrelated.Close(); unrelated = null;
                if (preview)
                {
                    panel.Activate(); Console.WriteLine("PREVIEW: AI fixture panel uses fake responses; close panel to finish.");
                    var done = new TaskCompletionSource(); panel.Closed += (_, _) => done.TrySetResult(); await done.Task;
                }
                exit = 0;
            }
            catch (Exception error) { Console.WriteLine("FAIL " + error); }
            finally
            {
                unrelated?.Close(); panel?.Close(); controller?.Dispose();
                if (fixture is { HasExited: false }) { fixture.CloseMainWindow(); await fixture.WaitForExitAsync(); } fixture?.Dispose();
                if (captured && owner != null)
                {
                    var locked = false;
                    for (var i = 0; i < 20 && !locked; i++) { locked = OpenClipboard(owner.Handle); if (!locked) await Task.Delay(20); }
                    if (!locked) { exit = 1; Console.WriteLine("FAIL AI fixture could not lock clipboard for restore"); }
                    else { try { if (!backup.Restore()) { exit = 1; Console.WriteLine("FAIL AI fixture clipboard restore failed"); } } finally { CloseClipboard(); } }
                }
                owner?.Dispose();
                var tempRoot = Path.GetFullPath(Path.GetTempPath());
                if (Directory.Exists(directory) && Path.GetFullPath(directory).StartsWith(tempRoot, StringComparison.OrdinalIgnoreCase)
                    && Path.GetFileName(directory).StartsWith("snapbar-ai-panel-", StringComparison.Ordinal)) Directory.Delete(directory, true);
                Console.WriteLine($"{passed} passed, {(exit == 0 ? 0 : 1)} failed"); app.Shutdown();
            }
        };
        app.Run(); return exit;
    }
}
