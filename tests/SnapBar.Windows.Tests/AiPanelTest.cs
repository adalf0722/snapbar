using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    [DllImport("user32.dll")] private static extern void keybd_event(byte key, byte scan, uint flags, nuint extra);
    [DllImport("user32.dll")] private static extern void mouse_event(uint flags, uint dx, uint dy, uint data, nuint extra);
    [DllImport("user32.dll")] private static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] private static extern nint WindowFromPoint(Native.Point point);
    private static IEnumerable<T> Children<T>(DependencyObject item) where T : DependencyObject
    {
        if (item is T match) yield return match;
        for (var n = 0; n < VisualTreeHelper.GetChildrenCount(item); n++)
            foreach (var child in Children<T>(VisualTreeHelper.GetChild(item, n))) yield return child;
    }
    private static Button Button(Window window, string id) => Children<Button>(window).Single(b => AutomationProperties.GetAutomationId(b) == id);
    internal static MenuItem OpenMenuItem(Window window, string id, string buttonId = "AiPanelMore")
    {
        var button = Button(window, buttonId);
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        return button.ContextMenu.Items.OfType<MenuItem>().Single(item => AutomationProperties.GetAutomationId(item) == id);
    }
    internal static void SelectMenuItem(Window window, string id, string buttonId = "AiPanelMore")
    {
        var item = OpenMenuItem(window, id, buttonId);
        item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        window.UpdateLayout();
    }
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
                Check(preferences.TrySave(settings with { SelectedProfileId = compatible.Id, Profiles = settings.Profiles.Select(p => p.Id == compatible.Id ? compatible : p).ToArray(), QuickPromptIds = ["improve", "translate-en", "summary"] }, out _), "AI fixture uses isolated configured service without credentials");
                var client = new Client();
                var start = new ProcessStartInfo(TestPaths.AppExecutable) { UseShellExecute = false };
                start.ArgumentList.Add("--fixture");
                start.Environment["SNAPBAR_FOREGROUND_TEST_RUNNER_PID"] = Environment.ProcessId.ToString(System.Globalization.CultureInfo.InvariantCulture);
                fixture = Process.Start(start)!;
                async Task ForegroundFixture()
                {
                    Console.WriteLine("WAITING: activate SnapBar P0 — Test Fixture if necessary (up to 60 seconds)");
                    var until = DateTime.UtcNow.AddSeconds(60);
                    while (Native.GetIdentity(Native.GetForegroundWindow())?.ProcessId != fixture.Id)
                    {
                        if (fixture.HasExited || DateTime.UtcNow > until) throw new InvalidOperationException("AI test fixture must be foreground");
                        fixture.Refresh();
                        if (fixture.MainWindowHandle != 0) Native.SetForegroundWindow(fixture.MainWindowHandle);
                        await Task.Delay(50);
                    }
                }
                await ForegroundFixture(); await Task.Delay(150); fixture.Refresh();
                var element = AutomationElement.FromHandle(fixture.MainWindowHandle).FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.AutomationIdProperty, "EditableSample"));
                var value = (ValuePattern)element.GetCurrentPattern(ValuePattern.Pattern);
                controller = new(owner, TestPaths.ProbeExecutable); controller.ConfigureAi(preferences, client);
                controller.ConfigureActions(ActionCatalog.SetPlacement(new ActionSettings(), "ai", ActionPlacement.Bar));
                controller.Automatic = true;
                var fixtureBounds = element.Current.BoundingRectangle;
                var fixtureDpi = Native.GetDpiForWindow(fixture.MainWindowHandle) / 96d;
                var dragX = (int)(fixtureBounds.Left + 16 * fixtureDpi);
                var dragY = (int)(fixtureBounds.Top + 23 * fixtureDpi);
                var fixtureHandle = fixture.MainWindowHandle;
                var dragStartWindow = Native.GetAncestor(WindowFromPoint(new Native.Point { X = dragX, Y = dragY }), 2);
                Check(dragStartWindow == fixtureHandle, "First AI selection starts in the visible fixture");
                // Keep the dispatcher that installed the low-level mouse hook responsive during input injection.
                var (reached, dragged) = await Task.Run(async () =>
                {
                    var reached = SetCursorPos(dragX, dragY);
                    mouse_event(0x0002, 0, 0, 0, 0);
                    await Task.Delay(60);
                    var dragged = SetCursorPos(dragX + (int)(110 * fixtureDpi), dragY);
                    await Task.Delay(60);
                    mouse_event(0x0004, 0, 0, 0, 0);
                    return (reached, dragged);
                });
                Check(reached, "AI pointer reaches disposable text for the first selection");
                Check(dragged, "AI pointer completes the first selection drag");
                PopupWindow? firstBar = null;
                var toolbarDeadline = DateTime.UtcNow.AddSeconds(4);
                while ((firstBar = app.Windows.OfType<PopupWindow>().SingleOrDefault(window => window.IsVisible)) == null
                    && DateTime.UtcNow < toolbarDeadline) await Task.Delay(20);
                if (firstBar == null)
                {
                    var stages = SelectionDiagnostics.Shared.Snapshot().Select(item => $"{item.Stage}={item.Status}");
                    throw new InvalidOperationException("First native selection did not show the toolbar. " + string.Join(", ", stages));
                }
                await app.Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                var firstButton = firstBar.FindActionButton(TextAction.Ai);
                var firstPoint = firstButton.PointToScreen(new Point(firstButton.ActualWidth / 2, firstButton.ActualHeight / 2));
                Check(SetCursorPos((int)firstPoint.X, (int)firstPoint.Y), "AI pointer reaches the toolbar on its first presentation");
                await Task.Delay(300);
                var firstCalls = client.Calls;
                var firstStatus = "";
                void RecordFirstStatus(string status) => firstStatus = status;
                controller.Status += RecordFirstStatus;
                mouse_event(0x0002, 0, 0, 0, 0);
                mouse_event(0x0004, 0, 0, 0, 0);
                var firstDeadline = DateTime.UtcNow.AddSeconds(4);
                while (controller.ActiveAiWindow?.IsVisible != true && DateTime.UtcNow < firstDeadline) await Task.Delay(20);
                controller.Status -= RecordFirstStatus;
                panel = controller.ActiveAiWindow ?? throw new InvalidOperationException("First AI toolbar click did not open the panel. " + firstStatus);
                Check(panel.IsVisible && panel.TargetValid && client.Calls == firstCalls,
                    "AI opens from one native click on the first toolbar without sending a request");
                panel.Close(); panel = null;
                controller.Dispose(); controller = null;
                AiManagementTest.Run(directory, Check);
                await AiIconTest.RunAsync(directory, Check, Snapshot);
                await AiServicesTest.RunAsync(directory, Check, Snapshot);
                var snapshot = new SelectionSnapshot("ui", new(0, 1, 1), "# Literal source\n**keep original markers**", new(100, 100, 50, 20), false, 1, 43);
                panel = new(snapshot, preferences, client: client); panel.Show(); panel.Activate(); await Task.Delay(100);
                Border Pane(string id) => Children<Border>(panel).Single(b => AutomationProperties.GetAutomationId(b) == id);
                ToggleButton Pin(string id) => Children<ToggleButton>(panel).Single(b => AutomationProperties.GetAutomationId(b) == "AiPin_" + id);
                void TogglePin(string id)
                {
                    var pin = Pin(id);
                    pin.IsChecked = pin.IsChecked != true;
                    panel.UpdateLayout();
                }
                var originalPane = Pane("AiOriginalPane"); var resultPane = Pane("AiResultPane");
                Check(originalPane.IsVisible && !resultPane.IsVisible && !Button(panel, "AiCopy").IsVisible
                    && !Pane("AiCommandArea").IsVisible
                    && Children<FlowDocumentScrollViewer>(originalPane).Any(v => new TextRange(v.Document.ContentStart, v.Document.ContentEnd).Text.Contains("**keep original markers**")),
                    "AI opens with the literal original and defers the library, custom editor and result");
                Check(panel.CommandInput.IsVisible && panel.CommandInput.ActualHeight <= 40
                    && panel.CommandInput.TranslatePoint(new Point(0, panel.CommandInput.ActualHeight), panel).Y < originalPane.TranslatePoint(new Point(), panel).Y,
                    "AI custom rewrite starts as a single row above the original");
                Snapshot(panel, "original.png");
                void Press(UIElement target, Key key) => target.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice,
                    PresentationSource.FromVisual(panel), 0, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
                string? deliveredInstruction = null;
                client.Handler = (_, instruction, _) =>
                {
                    deliveredInstruction = instruction;
                    return Task.FromResult(new AiTextResult(false, Status: "authentication"));
                };
                panel.CommandInput.Focus();
                panel.CommandInput.Text = "摘要";
                panel.CommandInput.CaretIndex = panel.CommandInput.Text.Length;
                panel.UpdateLayout();
                Check(Pane("AiCommandSuggestions").IsVisible && panel.CommandInput.IsKeyboardFocused
                    && !Button(panel, "AiSuggested_summary").IsKeyboardFocused && client.Calls == 0,
                    "AI unified input shows an exact match without auto-selecting or sending it");
                Snapshot(panel, "matching-commands.png");
                var idleOriginalPosition = originalPane.TranslatePoint(new Point(), panel);
                var idleLibraryPosition = Button(panel, "AiSuggestedLibrary").TranslatePoint(new Point(), panel);
                Press(panel.CommandInput, Key.Enter);
                Check(deliveredInstruction == "摘要" && client.Calls == 1, "AI Enter in the unified input submits the exact custom text");
                Press(panel.CommandInput, Key.Down);
                var suggestedSummary = Button(panel, "AiSuggested_summary");
                Check(suggestedSummary.IsKeyboardFocused, "AI Down puts keyboard focus on the matching saved command");
                panel.UpdateLayout();
                var suggestions = Pane("AiCommandSuggestions");
                var originalPosition = originalPane.TranslatePoint(new Point(), panel);
                var libraryButton = Button(panel, "AiSuggestedLibrary");
                Press(suggestedSummary, Key.Right);
                Check(libraryButton.IsKeyboardFocused, "AI Right navigates from a matching command to the library");
                Press(libraryButton, Key.Left);
                Press(suggestedSummary, Key.Enter);
                Check(deliveredInstruction == preferences.Settings.Prompts.Single(prompt => prompt.Id == "summary").Instruction
                    && client.Calls == 2 && panel.CommandInput.Text == "摘要", "AI Enter on a focused suggestion runs the saved command and preserves the draft");
                panel.CommandInput.CaretIndex = panel.CommandInput.Text.Length;
                Press(panel.CommandInput, Key.Down);
                Press(Button(panel, "AiSuggested_summary"), Key.Escape);
                panel.UpdateLayout();
                Check(suggestions.IsVisible && suggestions.ActualHeight == 36 && panel.CommandInput.IsKeyboardFocused
                    && panel.CommandInput.Text == "摘要" && Button(panel, "AiSuggested_improve").IsVisible
                    && originalPane.TranslatePoint(new Point(), panel) == originalPosition,
                    "AI Escape restores the pinned row without clearing the draft or moving the original");
                const string longQuery = "摘要成三點，保留所有數字";
                panel.CommandInput.Text = longQuery;
                var noMatch = Children<TextBlock>(panel).Single(t => AutomationProperties.GetAutomationId(t) == "AiSuggestionsNoMatch");
                panel.UpdateLayout();
                Check(suggestions.IsVisible && noMatch.IsVisible && libraryButton.IsVisible && Button(panel, "AiDirectCommand").IsEnabled
                    && originalPane.TranslatePoint(new Point(), panel) == idleOriginalPosition
                    && libraryButton.TranslatePoint(new Point(), panel) == idleLibraryPosition,
                    "AI shows zero matches while keeping the library and custom rewrite available");
                Press(panel.CommandInput, Key.Enter);
                Check(deliveredInstruction == longQuery && client.Calls == 3,
                    "AI unmatched text still submits as a custom request");
                panel.CommandInput.Clear();
                var service = OpenMenuItem(panel, "AiServiceSettings");
                Check(AutomationProperties.GetHelpText(service).Contains(UiNames.Provider(compatible))
                    && AutomationProperties.GetHelpText(service).Contains("fixture-model"),
                    "AI service settings identify the active service in More actions");
                Button(panel, "AiPanelMore").ContextMenu.IsOpen = false;
                Check(await AiClipboardTest.CopyExactAsync(panel, "AiCopyOriginal", snapshot.Text), "AI original copy is available before generation");
                SelectMenuItem(panel, "AiShowCommands");
                Check(!Children<Expander>(panel).Single().IsExpanded, "AI library category filter starts collapsed");
                var initialCommands = Children<Button>(panel).Where(b => AutomationProperties.GetAutomationId(b).StartsWith("AiPrompt_", StringComparison.Ordinal)).ToArray();
                Check(initialCommands.Length == 7 && initialCommands.All(b => b.ActualHeight > 0)
                    && Children<Button>(panel).Any(b => AutomationProperties.GetAutomationId(b) == "AiPrompt_convert-zh-script"),
                    "AI standard window lists all seven default commands including script conversion");
                TextBlock Text(string id) => Children<TextBlock>(panel).Single(t => AutomationProperties.GetAutomationId(t) == id);
                Check(!Text("AiSourceStatus").IsVisible, "AI defers output status until there is a result");
                TogglePin("grammar");
                var savedPins = new AiPreferences(directory).Settings;
                Check(Pin("grammar").IsChecked == true && savedPins.QuickPromptIds == null
                    && savedPins.PinnedIds.SequenceEqual(new[] { "grammar", "improve", "translate-en", "summary", "shorten" }),
                    "AI uses one saved pin order and preserves previous toolbar choices and library pins");
                Snapshot(panel, "pinned-command.png");
                TogglePin("grammar");
                var savedOrder = preferences.Settings.PinnedIds;
                foreach (var id in savedOrder) TogglePin(id);
                Check(savedOrder.All(id => Pin(id).IsChecked == false)
                    && new AiPreferences(directory).Settings.PinnedIds.Length == 0
                    && Text("AiPinFeedback").Text == UiText.Get("SettingsFeedback_Unpinned", UiNames.Prompt(preferences.Settings.Prompts.Single(p => p.Id == savedOrder[^1]))),
                    "AI library visibly unpins every command, persists zero pins and confirms the last change");
                Snapshot(panel, "all-pins-cleared.png");
                Check(preferences.TrySave(preferences.Settings with { PinnedIds = savedOrder }, out _),
                    "AI fixture restores pins for later flyout checks");
                Button(panel, "AiPrompt_improve").Focus(); await Task.Delay(40);
                var pinTool = Pin("improve");
                Check(pinTool.Opacity == 1 && pinTool.Focus() && pinTool.IsKeyboardFocused,
                    "AI row management is revealed by keyboard focus and remains reachable");
                var category = (ComboBox)Children<Expander>(panel).Single().Content;
                var search = panel.CommandInput;
                category.SelectedItem = "寫作"; search.Text = "translate";
                Check(Children<Button>(panel).Any(b => AutomationProperties.GetAutomationId(b) == "AiPrompt_translate-en"), "AI search ignores current browsing category");
                panel.CommandInput.Focus();
                var callsBeforeIme = client.Calls;
                var initialInputY = panel.CommandInput.TranslatePoint(new Point(), panel).Y;
                var initialInputHeight = panel.CommandInput.ActualHeight;
                panel.CommandInput.Text = string.Join("\n", Enumerable.Repeat("Multiline instruction", 8)); panel.UpdateLayout();
                Check(panel.CommandInput.ActualHeight > initialInputHeight && panel.CommandInput.ActualHeight <= 120,
                    "AI instruction input grows for multiline text with a bounded height"); Snapshot(panel, "multiline-input.png");
                panel.CommandInput.Clear(); panel.UpdateLayout();
                panel.CommandInput.Focus();
                var composition = new TextComposition(InputManager.Current, panel.CommandInput, "測"); panel.CommandInput.Text = "composition fixture";
                panel.CommandInput.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice, composition) { RoutedEvent = TextCompositionManager.PreviewTextInputStartEvent });
                panel.CommandInput.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(panel), 0, Key.Enter) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
                Check(client.Calls == callsBeforeIme && !panel.Session.Busy, "AI IME composition confirmation Enter never submits a request");
                panel.CommandInput.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice, composition) { RoutedEvent = TextCompositionManager.PreviewTextInputEvent }); panel.CommandInput.Clear();
                category.SelectedItem = "全部分類";
                var firstResult = new TaskCompletionSource<AiTextResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                client.Handler = (_, _, _) => firstResult.Task;
                Button(panel, "AiPrompt_translate-en").RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Check(panel.Session.Busy && !resultPane.IsVisible,
                    "AI quick command starts generation without displaying an empty result");
                firstResult.SetResult(new(true, "A clearer English version."));
                var firstResultDeadline = DateTime.UtcNow.AddSeconds(3);
                while (panel.Session.Busy && DateTime.UtcNow < firstResultDeadline) await Task.Delay(10);
                Check(panel.Session.Current?.Text == "A clearer English version." && search.Text.Length == 0
                    && panel.Session.BasisId == panel.Session.Current.Id, "AI saved command prepares continuation from the result when there is no draft");
                panel.UpdateLayout();
                Check(Math.Abs(panel.CommandInput.TranslatePoint(new Point(), panel).Y - initialInputY) < 1,
                    "AI input position stays fixed when continuation controls appear");
                Check(Text("AiExecutionLabel").Text == "· 翻成英文" && !Button(panel, "AiPreviousVersion").IsVisible && !Button(panel, "AiNextVersion").IsVisible,
                    "AI first saved-command result uses its name and hides unnecessary history arrows"); Snapshot(panel, "saved-command-result.png");
                panel.Activate();
                var panelHandle = new WindowInteropHelper(panel).Handle;
                Native.SetForegroundWindow(panelHandle);
                panel.CommandInput.Focus();
                await Task.Delay(30);
                if (!panel.HasForeground)
                {
                    // Windows may deny programmatic foreground activation after a modal closes.
                    // Click only the verified fixture and restore the cursor after it handles the click.
                    var screen = panel.CommandInput.PointToScreen(new Point(20, 20));
                    var point = new Native.Point { X = (int)screen.X, Y = (int)screen.Y };
                    Check(Native.GetAncestor(WindowFromPoint(point), 2) == panelHandle, "AI shortcut fixture is the visible click target");
                    var restoreCursor = Native.GetCursorPos(out var cursor);
                    try
                    {
                        SetCursorPos(point.X, point.Y);
                        mouse_event(0x0002, 0, 0, 0, 0);
                        mouse_event(0x0004, 0, 0, 0, 0);
                        await Task.Delay(50);
                    }
                    finally { if (restoreCursor) SetCursorPos(cursor.X, cursor.Y); }
                }
                Check(panel.HasForeground && panel.CommandInput.IsKeyboardFocused, "AI shortcut fixture has the custom editor in the foreground");
                keybd_event(0x12, 0, 0, 0);
                try
                {
                    await Task.Delay(20);
                    keybd_event(0x52, 0, 0, 0);
                    keybd_event(0x52, 0, 2, 0);
                    await Task.Delay(20);
                }
                finally { keybd_event(0x12, 0, 2, 0); }
                var copyDeadline = DateTime.UtcNow.AddSeconds(2);
                while (!Children<TextBlock>(panel).Any(t => t.Text == UiText.Get("AiPanelWindow_067")) && DateTime.UtcNow < copyDeadline)
                    await Task.Delay(10);
                Check(await AiClipboardTest.ReadExactAsync("A clearer English version.", "Alt+R"), "AI Alt+R copies the exact result from the custom editor");
                var sourcePicker = Children<ComboBox>(panel).Single(box => AutomationProperties.GetAutomationId(box) == "AiRewriteSource");
                Check(sourcePicker.IsVisible && sourcePicker.Items.Count == 2 && sourcePicker.SelectedIndex == 1
                    && Equals(sourcePicker.ToolTip, "第 1 版 · 翻成英文"), "AI next-rewrite selector names the original and translated version and defaults to that result");
                sourcePicker.SelectedIndex = 0;
                string? seenSource = null;
                client.Handler = (source, _, _) => { seenSource = source; return Task.FromResult(new AiTextResult(false, Status: "authentication")); };
                Button(panel, "AiPrompt_translate-en").RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                Check(seenSource == snapshot.Text && panel.Session.BasisId == null && panel.Session.Current?.Id == 1,
                    "AI next-rewrite selector sends the original to a library command without replacing the displayed result");
                sourcePicker.SelectedIndex = 1;
                client.Handler = (source, _, _) => { seenSource = source; return Task.FromResult(new AiTextResult(true, "Clear English.")); };
                panel.CommandInput.Text = "再短一點"; await panel.SubmitAsync(panel.CommandInput.Text);
                Check(seenSource == "A clearer English version." && panel.Session.Current?.BasisLabel == "第 1 版", "AI next rewrite uses prior result rather than original");
                Check(Text("AiExecutionLabel").Text == "· 自訂指令" && Button(panel, "AiPreviousVersion").IsVisible,
                    "AI free instructions use a friendly label and multiple versions expose history");
                Button(panel, "AiToggleCommands").RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                panel.CommandInput.Focus();
                var delayed = new TaskCompletionSource<AiTextResult>(TaskCreationOptions.RunContinuationsAsynchronously);
                client.Handler = (_, _, _) => delayed.Task;
                panel.CommandInput.Text = "請把結果再縮短成一句";
                panel.UpdateLayout();
                var inputYBeforeRequest = panel.CommandInput.TranslatePoint(new Point(), panel).Y;
                var copyPositionBeforeRequest = Button(panel, "AiCopy").TranslatePoint(new Point(), panel);
                var pending = panel.SubmitAsync(panel.CommandInput.Text);
                panel.UpdateLayout();
                var rewriteStatus = Pane("AiRewriteStatus");
                var rewriteStatusText = Text("AiRewriteStatusText");
                var stopRewrite = Button(panel, "AiStopRewrite");
                var retryRewrite = Button(panel, "AiRetryRewrite");
                Check(rewriteStatus.IsVisible && rewriteStatusText.Text == "正在改寫…" && stopRewrite.IsVisible
                    && !suggestions.IsVisible && panel.CommandInput.IsReadOnly && panel.CommandInput.Text == "請把結果再縮短成一句",
                    "AI pending request shows one status row and keeps the submitted instruction read-only");
                Check(Math.Abs(panel.CommandInput.TranslatePoint(new Point(), panel).Y - inputYBeforeRequest) < 1
                    && Button(panel, "AiCopy").TranslatePoint(new Point(), panel) == copyPositionBeforeRequest,
                    "AI running status preserves the positions of the input and result actions");
                var callsWhileBusy = client.Calls;
                Press(panel.CommandInput, Key.Enter);
                Check(client.Calls == callsWhileBusy && originalPane.IsVisible && resultPane.IsVisible
                    && Button(panel, "AiCopyOriginal").IsEnabled && Button(panel, "AiCopy").IsEnabled,
                    "AI rejects duplicate submission while keeping both texts available for reading and copying");
                Snapshot(panel, "rewrite-running.png");
                delayed.SetResult(new(true, "third result")); await pending;
                panel.UpdateLayout();
                Check(!panel.CommandInput.IsReadOnly && panel.CommandInput.Text.Length == 0 && !rewriteStatus.IsVisible
                    && panel.Session.BasisId == panel.Session.Current?.Id && sourcePicker.SelectedIndex == 1,
                    "AI success restores editing and selects the new result as the next source");

                delayed = new(TaskCreationOptions.RunContinuationsAsynchronously);
                CancellationToken stoppedToken = default;
                client.Handler = (_, _, token) => { stoppedToken = token; return delayed.Task; };
                panel.CommandInput.Text = "保留這份草稿";
                var stopped = panel.SubmitAsync(preferences.Settings.Prompts.Single(prompt => prompt.Id == "summary").Instruction, "summary");
                panel.UpdateLayout();
                Check(rewriteStatusText.Text == "正在執行「摘要」…" && panel.CommandInput.IsReadOnly,
                    "AI saved-command status names the command while protecting the separate draft");
                stopRewrite.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent)); panel.UpdateLayout();
                Check(!stopped.IsCompleted && stoppedToken.IsCancellationRequested && !panel.CommandInput.IsReadOnly
                    && panel.CommandInput.Text == "保留這份草稿" && rewriteStatusText.Text == "已停止，上一版已保留。"
                    && panel.Session.Current?.Text == "third result",
                    "AI Stop restores editing and reports cancellation immediately without waiting for the provider");
                Snapshot(panel, "rewrite-stopped.png");

                var versions = panel.Session.Versions.Count;
                panel.CommandInput.Text = "請重寫最後一句";
                client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(false, Status: "timeout"));
                await panel.SubmitAsync(panel.CommandInput.Text);
                delayed.SetResult(new(true, "late result from stopped request")); await stopped;
                panel.UpdateLayout();
                Check(panel.Session.Versions.Count == versions && panel.Session.Current?.Text == "third result"
                    && rewriteStatusText.Text == "服務回應逾時。上一版已保留。" && retryRewrite.IsVisible
                    && !panel.CommandInput.IsReadOnly && panel.CommandInput.Text == "請重寫最後一句",
                    "AI failure exposes Retry, keeps the draft and result, and ignores a stopped request's late response");
                Snapshot(panel, "rewrite-failed.png");
                client.Handler = (source, instruction, _) =>
                {
                    seenSource = source;
                    deliveredInstruction = instruction;
                    return Task.FromResult(new AiTextResult(true, "third result"));
                };
                retryRewrite.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent)); panel.UpdateLayout();
                Check(seenSource == "third result" && deliveredInstruction == "請重寫最後一句" && panel.Session.Versions.Count == versions + 1
                    && !rewriteStatus.IsVisible && !panel.CommandInput.IsReadOnly,
                    "AI Retry submits the failed request from the same source and clears the notice on success");
                panel.CommandInput.Text = "new draft";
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
                SelectMenuItem(panel, "AiShowCommands");
                var hideCommands = Button(panel, "AiToggleCommands");
                var more = Button(panel, "AiPanelMore");
                var readerWidth = readerArea.ActualWidth;
                var copyButton = Button(panel, "AiCopy");
                var copyPosition = copyButton.TranslatePoint(new Point(), panel);
                Check(commandArea.IsAncestorOf(hideCommands) && hideCommands.IsVisible,
                    "AI collapse control belongs to the visible command pane");
                hideCommands.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); panel.UpdateLayout();
                Check(copyButton.TranslatePoint(new Point(), panel) == copyPosition,
                    "AI copy result has the same window position with the library open or closed");
                Check(!commandArea.IsVisible && readerArea.ActualWidth > readerWidth + 260
                    && originalPane.IsVisible && resultPane.IsVisible && panel.CommandInput.Text == "new draft" && panel.Session.Current?.Text == "third result",
                    "AI hiding commands expands comparison while preserving draft and history"); Snapshot(panel, "comparison-collapsed.png");
                Check(more.IsVisible && more.IsKeyboardFocused, "AI closing the library restores focus to More actions");
                panel.CommandInput.Focus();
                panel.CommandInput.Text = "摘要";
                panel.UpdateLayout();
                var candidatePane = Pane("AiCommandSuggestions");
                Check(candidatePane.IsVisible && candidatePane.TranslatePoint(new Point(), panel).Y
                    >= panel.CommandInput.TranslatePoint(new Point(0, panel.CommandInput.ActualHeight), panel).Y
                    && candidatePane.TranslatePoint(new Point(0, candidatePane.ActualHeight), panel).Y
                    <= copyButton.TranslatePoint(new Point(), panel).Y
                    && copyButton.TranslatePoint(new Point(), panel) == copyPosition,
                    "AI matching commands stay directly under the input without moving or covering output actions");
                Snapshot(panel, "matching-commands-with-result.png");
                panel.CommandInput.Text = "new draft";
                SelectMenuItem(panel, "AiShowCommands");
                Check(commandArea.IsVisible && search.IsKeyboardFocused && search.Text == "new draft",
                    "AI reopening the library keeps the shared draft and focuses the unified input");
                panel.CommandInput.Focus();
                Check(panel.CommandInput.IsKeyboardFocused && panel.CommandInput.Text == "new draft", "AI reopening the custom editor restores its draft");
                client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, "third result"));
                await panel.SubmitAsync(preferences.Settings.Prompts.Single(prompt => prompt.Id == "summary").Instruction, "summary"); panel.UpdateLayout();
                Check(panel.CommandInput.Text == "new draft" && Text("AiExecutionLabel").Text == "· 摘要",
                    "AI quick commands preserve a separate custom rewrite draft");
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
                Check(Text("AiSourceStatus").Text == "原選取已失效。" && Button(panel, "AiCopy").IsEnabled,
                    "AI invalidated selection shows a concise status beside its available copy action");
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

                await ForegroundFixture(); element.SetFocus();
                var initialSelection = ((TextPattern)element.GetCurrentPattern(TextPattern.Pattern)).DocumentRange.Clone();
                initialSelection.MoveEndpointByRange(TextPatternRangeEndpoint.End, initialSelection, TextPatternRangeEndpoint.Start);
                initialSelection.MoveEndpointByUnit(TextPatternRangeEndpoint.End, TextUnit.Character, 7);
                initialSelection.Select();
                var before = value.Current.Value;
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
                var extraPins = Enumerable.Range(1, 12)
                    .Select(index => new AiPrompt($"scroll-pin-{index}", $"Fixture pin {index}", $"Fixture instruction {index}", ""))
                    .ToArray();
                Check(preferences.TrySave(preferences.Settings with
                {
                    Prompts = [.. preferences.Settings.Prompts, .. extraPins],
                    PinnedIds = [.. preferences.Settings.PinnedIds, .. extraPins.Select(prompt => prompt.Id)]
                }, out _), "AI scroll fixture persists more pins than fit in the flyout");
                controller.ConfigureActions(ActionCatalog.SetPlacement(new ActionSettings(), "ai", ActionPlacement.Bar));
                await controller.CaptureAsync(false, 0, 0);
                var bar = Application.Current.Windows.OfType<PopupWindow>().Single(window => window.IsVisible);
                var aiButton = bar.FindActionButton(TextAction.Ai);
                Check(!Children<Button>(bar).Any(button => AutomationProperties.GetAutomationId(button) == "AiCommandsChevron"),
                    "AI toolbar uses one visible button for the panel and hover menu");
                (int X, int Y) Center(FrameworkElement item)
                {
                    var point = item.PointToScreen(new Point(item.ActualWidth / 2, item.ActualHeight / 2));
                    return ((int)point.X, (int)point.Y);
                }
                Button? Pinned(string id) => PresentationSource.CurrentSources.OfType<HwndSource>()
                    .Select(source => source.RootVisual).OfType<DependencyObject>().SelectMany(root => Children<Button>(root))
                    .FirstOrDefault(button => button.IsVisible && AutomationProperties.GetAutomationId(button) == "AiPinned_" + id);
                var awayFromAi = Center(Button(bar, "MoreActions"));
                Check(SetCursorPos(awayFromAi.X, awayFromAi.Y), "AI hover test starts outside the AI button");
                await Task.Delay(50);
                var hover = Center(aiButton);
                Check(SetCursorPos(hover.X, hover.Y), "AI pointer reaches the selection toolbar");
                await Task.Delay(520);
                var pinnedButton = Pinned("translate-en") ?? throw new InvalidOperationException("Hover did not show the pinned AI command");
                var pinRows = (StackPanel)pinnedButton.Parent;
                var pinScroll = PresentationSource.FromVisual(pinRows) is HwndSource pinSource
                    ? Children<ScrollViewer>(pinSource.RootVisual).Single(scroll => AutomationProperties.GetAutomationId(scroll) == "AiPinnedCommandsScroll")
                    : throw new InvalidOperationException("AI flyout does not have a native scroll container");
                Check(pinRows.Children.OfType<Button>().Select(AutomationProperties.GetAutomationId)
                    .SequenceEqual(preferences.Settings.PinnedIds.Select(id => "AiPinned_" + id))
                    && pinScroll.ScrollableHeight > 0 && pinScroll.ActualHeight <= 240 && controller.ActiveAiWindow == null,
                    "AI hover lists every pin in saved order inside a bounded scrollable flyout");
                var targetPoint = Center(pinnedButton);
                Check(SetCursorPos(targetPoint.X, targetPoint.Y), "AI pointer reaches the second layer");
                await Task.Delay(400);
                Check(pinnedButton.IsVisible && bar.Contains(targetPoint.X, targetPoint.Y)
                    && Native.GetIdentity(Native.GetForegroundWindow())?.ProcessId == fixture.Id,
                    "AI pointer can leave the main button and dwell in the flyout without losing source focus");
                var scrollDeadline = DateTime.UtcNow.AddSeconds(2);
                while (pinScroll.VerticalOffset < pinScroll.ScrollableHeight - 1 && DateTime.UtcNow < scrollDeadline)
                {
                    mouse_event(0x0800, 0, 0, unchecked((uint)-120), 0);
                    await Task.Delay(50);
                }
                var lastPin = Pinned(extraPins[^1].Id);
                if (lastPin == null)
                {
                    Native.GetCursorPos(out var cursor);
                    Console.WriteLine($"AI SCROLL DIAGNOSTIC offset={pinScroll.VerticalOffset}/{pinScroll.ScrollableHeight}; toolbar-visible={bar.IsVisible}; pointer-in-toolbar={bar.Contains(cursor.X, cursor.Y)}; source-foreground={Native.GetIdentity(Native.GetForegroundWindow())?.ProcessId == fixture.Id}");
                    throw new InvalidOperationException("The flyout closed before reaching the last pin");
                }
                targetPoint = Center(lastPin);
                var lastPinInFlyout = bar.Contains(targetPoint.X, targetPoint.Y);
                var scrollKeptSource = Native.GetIdentity(Native.GetForegroundWindow())?.ProcessId == fixture.Id;
                if (!lastPinInFlyout || !scrollKeptSource || pinScroll.VerticalOffset <= 0)
                    Console.WriteLine($"AI SCROLL DIAGNOSTIC offset={pinScroll.VerticalOffset}/{pinScroll.ScrollableHeight}; last-pin-in-flyout={lastPinInFlyout}; source-foreground={scrollKeptSource}");
                Check(pinScroll.VerticalOffset > 0 && lastPinInFlyout && scrollKeptSource,
                    "AI native wheel reaches the last pin and keeps the source in the foreground");
                Check(SetCursorPos(targetPoint.X, targetPoint.Y), "AI pointer reaches the pin revealed by scrolling");
                Check(Native.GetAncestor(WindowFromPoint(new Native.Point { X = targetPoint.X, Y = targetPoint.Y }), 2)
                    == ((HwndSource)PresentationSource.FromVisual(lastPin)).Handle, "AI flyout is the verified native click target");
                var callsBeforeClick = client.Calls;
                mouse_event(0x0002, 0, 0, 0, 0);
                mouse_event(0x0004, 0, 0, 0, 0);
                var flyoutDeadline = DateTime.UtcNow.AddSeconds(4);
                while (controller.ActiveAiWindow?.Session.Current == null && DateTime.UtcNow < flyoutDeadline) await Task.Delay(20);
                panel = controller.ActiveAiWindow ?? throw new InvalidOperationException("Pinned AI click did not open the panel");
                Check(client.Calls == callsBeforeClick + 1
                    && shortcutInstruction == extraPins[^1].Instruction
                    && panel.Session.Current?.Text == "Direct AI fixture result" && value.Current.Value == before
                    && !Pane("AiCommandSuggestions").IsVisible,
                    "AI flyout click runs exactly the selected pin and leaves the original unchanged");
                panel.Close(); panel = null; await ForegroundFixture(); element.SetFocus();
                await controller.CaptureAsync(false, 0, 0);
                async Task HoverAiAgain()
                {
                    var morePoint = Center(Button(bar, "MoreActions"));
                    if (!SetCursorPos(morePoint.X, morePoint.Y)) throw new InvalidOperationException("Could not move the pointer within the toolbar");
                    await Task.Delay(50);
                    var anchorPoint = Center(bar.FindActionButton(TextAction.Ai));
                    if (!SetCursorPos(anchorPoint.X, anchorPoint.Y)) throw new InvalidOperationException("Could not move the pointer onto AI");
                    await Task.Delay(520);
                }
                await HoverAiAgain();
                var reopened = Pinned("translate-en") != null && pinScroll.VerticalOffset == 0;
                Check(reopened && bar.HandleMenuKey(0x26), "AI hover menu returns to the first pin and accepts keyboard navigation");
                await Task.Delay(150);
                Check(pinScroll.VerticalOffset > 0 && bar.HandleMenuKey(0x1B), "AI keyboard navigation scrolls the last pin into view");
                await Task.Delay(250);
                Check(Pinned("translate-en") == null, "AI keyboard Escape closes the second layer");
                await HoverAiAgain();
                var stalePin = Pinned("translate-en") ?? throw new InvalidOperationException("AI stale-selection fixture could not open the flyout");
                var pattern = (TextPattern)element.GetCurrentPattern(TextPattern.Pattern);
                var previousRange = pattern.GetSelection().Single().Clone();
                var changedRange = pattern.DocumentRange.Clone();
                changedRange.MoveEndpointByRange(TextPatternRangeEndpoint.End, changedRange, TextPatternRangeEndpoint.Start);
                changedRange.MoveEndpointByUnit(TextPatternRangeEndpoint.End, TextUnit.Character, 1);
                changedRange.Select();
                var staleResult = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                void OnStaleStatus(string _) => staleResult.TrySetResult();
                controller.Status += OnStaleStatus;
                var callsBeforeStale = client.Calls;
                try
                {
                    stalePin.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                    await staleResult.Task.WaitAsync(TimeSpan.FromSeconds(4));
                    Check(client.Calls == callsBeforeStale && controller.ActiveAiWindow == null,
                        "AI refuses to run a pinned command when the original selection changes");
                }
                finally { controller.Status -= OnStaleStatus; previousRange.Select(); }
                client.Handler = (_, _, _) => Task.FromResult(new AiTextResult(true, "AI fixture replacement"));
                await controller.CaptureAsync(false, 0, 0); Check(controller.ActiveSelection is { Editable: true }, "AI captures an editable original selection");
                var selectedText = controller.ActiveSelection!.Text;
                var callsBeforePanel = client.Calls;
                bar.FindActionButton(TextAction.Ai).RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                var manualDeadline = DateTime.UtcNow.AddSeconds(4);
                while (controller.ActiveAiWindow == null && DateTime.UtcNow < manualDeadline) await Task.Delay(20);
                panel = controller.ActiveAiWindow ?? throw new InvalidOperationException("AI panel did not open");
                Check(client.Calls == callsBeforePanel && panel.Session.Current == null
                    && Pane("AiCommandSuggestions").IsVisible && Pane("AiCommandSuggestions").ActualHeight == 36
                    && !Pane("AiCommandArea").IsVisible
                    && Children<Button>(panel).Where(button => button.IsVisible)
                        .Select(AutomationProperties.GetAutomationId).Where(id => id.StartsWith("AiSuggested_", StringComparison.Ordinal))
                        .SequenceEqual(preferences.Settings.PinnedIds.Take(3).Select(id => "AiSuggested_" + id))
                    && Button(panel, "AiSuggestedLibrary").IsVisible && panel.CommandInput.IsKeyboardFocused,
                    "AI main button opens one row of pinned commands with input focus and no automatic execution");
                Snapshot(panel, "toolbar-entry-command-strip.png");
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
