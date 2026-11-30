using System.Runtime.InteropServices;
using System.Net.Http;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using SnapBar.Core;
using SnapBar.Windows;

namespace SnapBar.App;

internal sealed partial class AiPanelWindow : Window
{
    private const double ReaderHeaderHeight = 32;
    private readonly UiLanguage language = UiText.Capture();
    private string[] categoryValues = [];
    private readonly AiPreferences preferences;
    private readonly IAiTextClient client;
    private readonly bool ownsClient;
    private readonly Func<string, Task<bool>>? apply;
    private readonly SelectionSnapshot? selection;
    private readonly Func<bool>? localCanApply;
    private readonly TextBox input;
    private readonly FrameworkElement original;
    private readonly TextBlock hint, count, status, version, execution, rewritePlaceholder, rewriteReadOnlyLabel, pinFeedback;
    private readonly Button direct, previous, next, copy, replace, more;
    private readonly Button copyOriginal;
    private readonly DispatcherTimer copyOriginalFeedback;
    private readonly MenuItem serviceSettings;
    private readonly DockPanel outputActions;
    private readonly List<ContextMenu> panelMenus = [];
    private readonly Grid commandRows;
    private readonly StackPanel commandViews;
    private readonly List<Button> commandViewButtons = [];
    private readonly List<Button> commandButtons = [];
    private readonly Dictionary<long, string> instructionNames = [];
    private readonly ComboBox category, rewriteSource;
    private readonly ContentControl resultContent;
    private readonly Border resultCard;
    private readonly Border commandArea, originalCard;
    private readonly Grid comparison;
    private readonly TextBlock resultHeading;
    private readonly DockPanel resultMetadata;
    private readonly ContentControl originalContent;
    private readonly ToggleButton difference;
    private readonly Border originalMetadataRow;
    private readonly TextBlock originalMetadata;
    private readonly GridSplitter readerSplitter;
    private bool? readerSideBySide;
    private bool? readerHasResult;
    private readonly Grid main;
    private readonly Expander filter;
    private readonly TextBlock deletionText;
    private readonly Border deletionNotice;
    private CancellationTokenSource? request;
    private AiProviderProfile lastProfile;
    private string? renderedText;
    private bool syncing, syncingRewriteSource, composing, closed, targetValid = true, applying;
    private long interactionRevision;
    private Window? managementWindow;
    internal AiSession Session { get; }
    internal TextBox CommandInput => input;
    internal bool TargetValid => targetValid;

    internal AiPanelWindow(SelectionSnapshot selection, AiPreferences preferences, Func<string, Task<bool>>? apply = null,
        IAiTextClient? client = null, bool showInitialCommands = false)
        : this(selection.Text, preferences, selection, null, apply, client, showInitialCommands) { }

    internal AiPanelWindow(string text, AiPreferences preferences, Func<bool> canApply, Func<string, Task<bool>> apply, IAiTextClient? client = null)
        : this(text, preferences, null, canApply, apply, client) { }

    private AiPanelWindow(string text, AiPreferences preferences, SelectionSnapshot? selection, Func<bool>? localCanApply,
        Func<string, Task<bool>>? apply, IAiTextClient? client, bool showInitialCommands = false)
    {
        this.selection = selection; this.localCanApply = localCanApply; this.preferences = preferences; this.apply = apply; ownsClient = client == null;
        this.client = client ?? new AiTextClient(); lastProfile = preferences.SelectedProfile; Session = new(text);
        ActionUi.Setup(this, language.Get("AiPanelWindow_000"), 800, 650); MinWidth = 680; MinHeight = 500; Topmost = true;
        var root = new DockPanel { Margin = new(20, 12, 20, 16) };
        var header = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top };
        more = ToolbarButton(() => { }, "more");
        more.MinWidth = 40;
        AutomationProperties.SetAutomationId(more, "AiPanelMore");
        var libraryEntry = MenuCommand("AiPanel_CommandLibrary", "AiShowCommands", ShowCommands);
        serviceSettings = MenuCommand("AiPanel_ServiceSettings", "AiServiceSettings", ShowSettings);
        AttachMenu(more, "AiPanel_More", libraryEntry, serviceSettings);
        more.MinHeight = 36;
        header.Children.Add(more);
        main = new Grid(); main.ColumnDefinitions.Add(new() { Width = new(0) }); main.ColumnDefinitions.Add(new() { Width = new(0) }); main.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) });
        var rail = new DockPanel();
        var railHeader = new StackPanel(); var heading = new DockPanel();
        var add = QuietButton(language.Get("AiPanelWindow_003"), () => EditPrompt(null), "plus"); add.Padding = new(6); add.MinHeight = 28;
        DockPanel.SetDock(add, Dock.Right); heading.Children.Add(add);
        var manageCommands = QuietButton(language.Get("AiPanel_ManageCommands"), () => RequestManagement(SettingsCategory.AiCommands));
        manageCommands.ToolTip = language.Get("AiPanelWindow_005"); AutomationProperties.SetName(manageCommands, language.Get("AiPanelWindow_006"));
        AutomationProperties.SetAutomationId(manageCommands, "ManageAiCommands"); DockPanel.SetDock(manageCommands, Dock.Right); heading.Children.Add(manageCommands);
        var commandTitle = language.Get("AiPanel_CommandLibrary");
        var hideCommandsLabel = language.Get("AiPanel_HideCommands");
        var hideCommands = QuietButton("", HideCommands, "hide-left-pane");
        hideCommands.MinWidth = 28;
        hideCommands.BorderBrush = ActionUi.Line;
        hideCommands.Margin = new(0, 0, 6, 0);
        hideCommands.ToolTip = hideCommandsLabel;
        AutomationProperties.SetName(hideCommands, hideCommandsLabel);
        AutomationProperties.SetAutomationId(hideCommands, "AiToggleCommands");
        DockPanel.SetDock(hideCommands, Dock.Left);
        heading.Children.Add(hideCommands);
        heading.Children.Add(ActionUi.Heading(commandTitle, 14)); railHeader.Children.Add(heading);
        input = ActionUi.Input("", 8192); input.MinHeight = 36; input.MaxHeight = 104; input.MinLines = 1; input.MaxLines = 5;
        input.AcceptsReturn = true; input.TextWrapping = TextWrapping.Wrap;
        input.VerticalContentAlignment = VerticalAlignment.Top;
        input.VerticalScrollBarVisibility = ScrollBarVisibility.Auto; AutomationProperties.SetAutomationId(input, "AiCommandInput");
        AutomationProperties.SetName(input, language.Get("AiPanel_RewritePlaceholder"));
        input.ToolTip = language.Get("AiPanel_CustomRewriteKeys");
        var editor = new DockPanel { Margin = new(0, 0, 0, 8) };
        DockPanel.SetDock(header, Dock.Right); editor.Children.Add(header);
        direct = ActionUi.Button(language.Get("AiPanel_RunRewrite"), () => _ = SubmitAsync(input.Text), primary: true);
        direct.VerticalAlignment = VerticalAlignment.Top; direct.Margin = new(0);
        direct.ToolTip = language.Get("AiPanel_CustomRewriteKeys");
        AutomationProperties.SetAutomationId(direct, "AiDirectCommand");
        rewriteReadOnlyLabel = ActionUi.Text(language.Get("AiPanel_RewriteReadOnly"), 12, ActionUi.Muted);
        rewriteReadOnlyLabel.HorizontalAlignment = HorizontalAlignment.Center;
        var submitSlot = new Grid { Margin = new(8, 0, 7, 0), VerticalAlignment = VerticalAlignment.Top };
        submitSlot.Children.Add(direct); submitSlot.Children.Add(rewriteReadOnlyLabel);
        DockPanel.SetDock(submitSlot, Dock.Right); editor.Children.Add(submitSlot);
        rewritePlaceholder = ActionUi.Text(language.Get("AiPanel_RewritePlaceholder"), 13, ActionUi.Muted);
        rewritePlaceholder.Margin = new(10, 8, 10, 0);
        rewritePlaceholder.VerticalAlignment = VerticalAlignment.Top;
        rewritePlaceholder.IsHitTestVisible = false;
        var rewriteShell = new Grid();
        rewriteShell.Children.Add(input); rewriteShell.Children.Add(rewritePlaceholder); editor.Children.Add(rewriteShell);
        DockPanel.SetDock(editor, Dock.Top); root.Children.Add(editor);
        commandViews = new StackPanel { Orientation = Orientation.Horizontal, Margin = new(0, 6, 0, 0) };
        foreach (var view in new[] { "All", "Pinned", "Recent" })
        {
            var viewId = view;
            var viewButton = QuietButton(language.Get("AiPanel_View" + view), () => { commandView = viewId; RenderCommands(); });
            viewButton.Tag = view; AutomationProperties.SetAutomationId(viewButton, "AiCommandsView" + view);
            commandViewButtons.Add(viewButton); commandViews.Children.Add(viewButton);
        }
        railHeader.Children.Add(commandViews);
        category = new ComboBox { MinHeight = 30, Margin = new(0, 6, 0, 0) };
        filter = new Expander { Header = language.Get("AiPanelWindow_017"), Content = category, Margin = new(0, 6, 0, 4), IsExpanded = false };
        filter.Resources["ControlButtonLine"] = Brushes.Transparent;
        railHeader.Children.Add(filter); DockPanel.SetDock(railHeader, Dock.Top); rail.Children.Add(railHeader);
        var commandFooter = new StackPanel();
        pinFeedback = ActionUi.Text("", 12, ActionUi.Muted);
        pinFeedback.Margin = new(4, 6, 0, 0);
        AutomationProperties.SetAutomationId(pinFeedback, "AiPinFeedback");
        AutomationProperties.SetLiveSetting(pinFeedback, AutomationLiveSetting.Polite);
        commandFooter.Children.Add(pinFeedback);
        var deletionLine = new DockPanel(); var restoreCommand = QuietButton(language.Get("AiPanelWindow_018"), () => { if (!preferences.TryRestoreDeleted(out var error)) hint!.Text = error == null ? "" : UiText.Current(error, language.Culture); });
        AutomationProperties.SetAutomationId(restoreCommand, "AiRestoreDeletedPrompt"); DockPanel.SetDock(restoreCommand, Dock.Right); deletionLine.Children.Add(restoreCommand);
        deletionText = ActionUi.Text("", 12, ActionUi.Muted); AutomationProperties.SetAutomationId(deletionText, "AiDeletedPromptNotice"); deletionLine.Children.Add(deletionText);
        deletionNotice = new Border { Child = deletionLine, Margin = new(0, 8, 0, 0) }; commandFooter.Children.Add(deletionNotice);
        count = ActionUi.Text("", 12, ActionUi.Muted); count.Margin = new(4, 6, 0, 0); commandFooter.Children.Add(count); DockPanel.SetDock(commandFooter, Dock.Bottom); rail.Children.Add(commandFooter);
        commandRows = new Grid { VerticalAlignment = VerticalAlignment.Top };
        commandRows.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) });
        var commandScroll = new ScrollViewer { Content = commandRows, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        AutomationProperties.SetAutomationId(commandScroll, "AiCommandList"); rail.Children.Add(commandScroll);
        commandArea = ActionUi.Card(rail, new(14)); commandArea.Visibility = Visibility.Collapsed;
        AutomationProperties.SetAutomationId(commandArea, "AiCommandArea"); main.Children.Add(commandArea);
        var right = new DockPanel(); var readerArea = ActionUi.Card(right, new(16));
        AutomationProperties.SetAutomationId(readerArea, "AiReaderArea"); Grid.SetColumn(readerArea, 2); main.Children.Add(readerArea);
        outputActions = new DockPanel { Margin = new(0, 0, 0, 8) };
        var sourceGroup = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        var sourceLabel = language.Get("AiPanel_RewriteSource");
        var sourceCaption = ActionUi.Text(sourceLabel, 13, ActionUi.Muted);
        sourceCaption.Margin = new(0, 0, 8, 0);
        sourceGroup.Children.Add(sourceCaption);
        rewriteSource = new ComboBox { Width = 176, MinHeight = 34, DisplayMemberPath = nameof(RewriteSourceChoice.Label) };
        AutomationProperties.SetAutomationId(rewriteSource, "AiRewriteSource");
        AutomationProperties.SetName(rewriteSource, sourceLabel);
        rewriteSource.SelectionChanged += (_, _) => ChangeRewriteSource();
        sourceGroup.Children.Add(rewriteSource);
        DockPanel.SetDock(sourceGroup, Dock.Left); outputActions.Children.Add(sourceGroup);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Margin = new(12, 0, 0, 0) };
        copy = ActionUi.Button(language.Get("AiPanelWindow_048"), Copy, "copy");
        replace = ActionUi.Button(language.Get(selection == null ? "Ocr_Apply" : "AiPanelWindow_020"), () => _ = ApplyAsync(), primary: true);
        AutomationProperties.SetAutomationId(copy, "AiCopy"); AutomationProperties.SetAutomationId(replace, "AiReplace");
        copy.Margin = new(0); replace.Margin = new(0, 0, 8, 0);
        copy.ToolTip = language.Get("AiPanel_CopyResultKeys");
        actions.Children.Add(replace); actions.Children.Add(copy); DockPanel.SetDock(actions, Dock.Right); outputActions.Children.Add(actions);
        status = ActionUi.Text("", 12, ActionUi.Muted);
        status.TextAlignment = TextAlignment.Right;
        status.Margin = new(12, 0, 0, 0); outputActions.Children.Add(status);
        DockPanel.SetDock(outputActions, Dock.Top); root.Children.Add(outputActions);
        AutomationProperties.SetAutomationId(status, "AiSourceStatus");
        var body = new DockPanel();
        hint = ActionUi.Text("", 12, ActionUi.Muted);
        AutomationProperties.SetLiveSetting(hint, AutomationLiveSetting.Polite);
        var hintStyle = new Style(typeof(TextBlock));
        var emptyHint = new Trigger { Property = TextBlock.TextProperty, Value = "" };
        emptyHint.Setters.Add(new Setter(VisibilityProperty, Visibility.Collapsed));
        hintStyle.Triggers.Add(emptyHint);
        pinFeedback.Style = hintStyle;
        hint.Style = hintStyle;
        DockPanel.SetDock(hint, Dock.Top); right.Children.Add(hint);
        original = AiMarkdownView.Literal(text); AutomationProperties.SetAutomationId(original, "AiOriginalText");
        var originalBody = new DockPanel();
        var originalHeader = new DockPanel { Margin = new(4, 0, 4, 0), Height = ReaderHeaderHeight };
        copyOriginal = ReaderIconButton("copy", language.Get("AiPanelWindow_047"), () => Copy(originalText: true));
        AutomationProperties.SetAutomationId(copyOriginal, "AiCopyOriginal");
        copyOriginalFeedback = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.2) };
        copyOriginalFeedback.Tick += (_, _) => ResetOriginalCopyFeedback();
        DockPanel.SetDock(copyOriginal, Dock.Right); originalHeader.Children.Add(copyOriginal);
        originalHeader.Children.Add(ActionUi.Heading(language.Get("AiPanelWindow_023"), 14));
        DockPanel.SetDock(originalHeader, Dock.Top); originalBody.Children.Add(originalHeader);
        originalMetadata = ActionUi.Text(language.Get("AiPanel_OriginalMetadata"), 12, ActionUi.Muted);
        originalMetadataRow = new Border { Child = originalMetadata, Margin = new(4, 0, 4, 0), Height = ReaderHeaderHeight };
        DockPanel.SetDock(originalMetadataRow, Dock.Top); originalBody.Children.Add(originalMetadataRow);
        originalContent = new ContentControl { Content = original, HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        originalBody.Children.Add(originalContent);
        var resultBody = new DockPanel();
        var resultTitle = new DockPanel { Margin = new(4, 0, 4, 0), Height = ReaderHeaderHeight };
        var differenceLabel = language.Get("AiPanel_ShowDifferences");
        var differenceContent = new StackPanel { Orientation = Orientation.Horizontal };
        var differenceIcon = ActionUi.Icon("text-difference", size: 16);
        differenceIcon.Margin = new(0, 0, 5, 0);
        differenceContent.Children.Add(differenceIcon);
        differenceContent.Children.Add(ActionUi.Text(differenceLabel, 12));
        difference = new ToggleButton
        {
            Style = (Style)FindResource("AiToggleControl"), Content = differenceContent,
            MinHeight = ReaderHeaderHeight, Padding = new(8, 0, 8, 0), BorderBrush = ActionUi.Line, Background = Brushes.White
        };
        AutomationProperties.SetName(difference, differenceLabel);
        ToolTipService.SetShowOnDisabled(difference, true);
        difference.Checked += DifferenceChanged;
        difference.Unchecked += DifferenceChanged;
        AutomationProperties.SetAutomationId(difference, "AiToggleDifferences"); DockPanel.SetDock(difference, Dock.Right); resultTitle.Children.Add(difference);
        resultHeading = ActionUi.Heading(language.Get("AiPanel_CurrentResult"), 14);
        resultHeading.TextWrapping = TextWrapping.NoWrap; resultHeading.TextTrimming = TextTrimming.CharacterEllipsis;
        resultHeading.Margin = new(0, 0, 6, 0); resultTitle.Children.Add(resultHeading);
        DockPanel.SetDock(resultTitle, Dock.Top); resultBody.Children.Add(resultTitle);
        var resultHeader = resultMetadata = new DockPanel { Margin = new(4, 0, 4, 0), Height = ReaderHeaderHeight };
        var history = new StackPanel { Orientation = Orientation.Horizontal };
        previous = QuietButton("‹", () => MoveRewriteHistory(-1)); previous.ToolTip = language.Get("AiPanelWindow_025");
        next = QuietButton("›", () => MoveRewriteHistory(1)); next.ToolTip = language.Get("AiPanelWindow_026");
        AutomationProperties.SetAutomationId(previous, "AiPreviousVersion"); AutomationProperties.SetAutomationId(next, "AiNextVersion");
        version = ActionUi.Text("", 12, ActionUi.Muted); history.Children.Add(previous); history.Children.Add(version); history.Children.Add(next);
        DockPanel.SetDock(history, Dock.Left); resultHeader.Children.Add(history);
        var details = ReaderIconButton("info", language.Get("AiPanelWindow_029"), ShowInstruction);
        details.Margin = new(4, 0, 0, 0);
        AutomationProperties.SetAutomationId(details, "AiInstructionDetails");
        var commandInfo = new Grid { HorizontalAlignment = HorizontalAlignment.Left, Margin = new(4, 0, 0, 0) };
        commandInfo.ColumnDefinitions.Add(new());
        commandInfo.ColumnDefinitions.Add(new() { Width = GridLength.Auto });
        Grid.SetColumn(details, 1); commandInfo.Children.Add(details);
        execution = ActionUi.Text("", 12, ActionUi.Muted); execution.TextWrapping = TextWrapping.NoWrap;
        AutomationProperties.SetAutomationId(execution, "AiExecutionLabel");
        execution.TextTrimming = TextTrimming.CharacterEllipsis;
        commandInfo.Children.Add(execution); resultHeader.Children.Add(commandInfo);
        DockPanel.SetDock(resultHeader, Dock.Top); resultBody.Children.Add(resultHeader);
        resultContent = new ContentControl { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        AutomationProperties.SetAutomationId(resultContent, "AiResultContent");
        resultBody.Children.Add(resultContent); resultCard = new Border { Child = resultBody };
        AutomationProperties.SetAutomationId(resultCard, "AiResultPane");
        originalCard = new Border { Child = originalBody };
        AutomationProperties.SetAutomationId(originalCard, "AiOriginalPane");
        comparison = new Grid(); comparison.Children.Add(originalCard); comparison.Children.Add(resultCard); body.Children.Add(comparison);
        readerSplitter = new GridSplitter { Background = Brushes.Transparent, ShowsPreview = true, ResizeBehavior = GridResizeBehavior.PreviousAndNext,
            ToolTip = language.Get("AiPanel_ResizeReader"), Focusable = true };
        AutomationProperties.SetAutomationId(readerSplitter, "AiReaderSplitter");
        AutomationProperties.SetName(readerSplitter, language.Get("AiPanel_ResizeReader"));
        readerSplitter.DragCompleted += (_, _) => SaveReaderRatio();
        readerSplitter.PreviewKeyUp += (_, e) => { if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down) SaveReaderRatio(); };
        comparison.Children.Add(readerSplitter);
        comparison.SizeChanged += (_, _) => LayoutComparison();
        right.Children.Add(body);
        suggestions = new Border { Height = 36, Margin = new(0, 0, 0, 8) };
        var commandStrip = new Grid();
        commandStrip.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) });
        commandStrip.ColumnDefinitions.Add(new() { Width = GridLength.Auto });
        suggestionLibrary = ActionUi.Button(language.Get("AiPanel_AllCommands"), ToggleSuggestedLibrary);
        suggestionLibrary.Margin = new(8, 0, 0, 0);
        suggestionLibrary.Padding = new(10, 0, 10, 0);
        suggestionLibrary.PreviewKeyDown += CommandKey;
        AutomationProperties.SetAutomationId(suggestionLibrary, "AiSuggestedLibrary");
        Grid.SetColumn(suggestionLibrary, 1);
        for (var i = 0; i < 3; i++)
            suggestionItems.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star), MaxWidth = 176 });
        suggestionItems.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) });
        commandStrip.Children.Add(suggestionItems);
        commandStrip.Children.Add(suggestionLibrary);
        suggestions.Child = commandStrip;
        suggestions.Visibility = Visibility.Collapsed;
        AutomationProperties.SetAutomationId(suggestions, "AiCommandSuggestions");
        var (rewriteStatusHost, stop, retry) = BuildRewriteStatus();
        stopRewrite = stop;
        retryRewrite = retry;
        root.Children.Insert(root.Children.IndexOf(editor) + 1, rewriteStatusHost);
        root.Children.Add(main); Content = root;
        preferences.Changed += OnPreferencesChanged;
        preferences.UndoChanged += RenderCommands;
        input.TextChanged += (_, _) =>
        {
            if (!syncing)
            {
                Session.Draft = input.Text;
                if (!Session.Busy) SetRewriteStatus("");
            }
            RefreshCustomEditor();
            if (!composing) UpdateCommandQuery(reveal: !syncing && input.IsKeyboardFocusWithin);
        };
        input.PreviewMouseLeftButtonDown += (_, _) => ShowSuggestions();
        category.SelectionChanged += (_, _) => { if (!syncing) RenderCommands(); };
        TextCompositionManager.AddPreviewTextInputStartHandler(input, (_, _) => composing = true);
        TextCompositionManager.AddPreviewTextInputUpdateHandler(input, (_, _) => composing = true);
        input.PreviewTextInput += (_, _) => composing = false;
        input.PreviewKeyUp += (_, e) =>
        {
            var key = e.Key == Key.ImeProcessed ? e.ImeProcessedKey : e.Key;
            if (!composing || key != Key.Escape) return;
            composing = false;
            UpdateCommandQuery(reveal: false);
        };
        input.LostKeyboardFocus += (_, _) =>
        {
            if (!composing) return;
            composing = false;
            UpdateCommandQuery(reveal: false);
        };
        input.PreviewKeyDown += InputKey;
        PreviewKeyDown += WindowKey;
        PreviewMouseDown += (_, _) => interactionRevision++;
        GotKeyboardFocus += (_, _) => interactionRevision++;
        SourceInitialized += (_, _) => PlaceNearSelection();
        Loaded += (_, _) =>
        {
            input.Focus();
            if (showInitialCommands && Session.Current == null) ShowSuggestions();
        };
        Activated += (_, _) => Topmost = true;
        Closed += (_, _) => { closed = true; copyOriginalFeedback.Stop(); Stop(); preferences.Changed -= OnPreferencesChanged; preferences.UndoChanged -= RenderCommands; if (ownsClient && client is IDisposable disposable) disposable.Dispose(); };
        RefreshCategories(); Refresh();
        if (preferences.Warning != null) hint.Text = language.Get("AiPanelWindow_030");
    }

    private void HideCommands()
    {
        more.Focus();
        commandArea.Visibility = Visibility.Collapsed;
        SetSidebarWidth(false);
        RenderSuggestions();
    }

    private void ShowCommands()
    {
        SetSidebarWidth(true);
        commandArea.Visibility = Visibility.Visible;
        RenderCommands();
        input.Focus();
        RenderSuggestions();
    }

    private void SetSidebarWidth(bool open)
    {
        main.ColumnDefinitions[0].Width = new(open ? 264 : 0);
        main.ColumnDefinitions[1].Width = new(open ? 18 : 0);
    }

    private static Button ToolbarButton(Action action, string? icon = null, string label = "")
    {
        var button = ActionUi.Button(label, action, icon);
        button.MinHeight = 40;
        button.Cursor = Cursors.Arrow;
        return button;
    }

    private MenuItem MenuCommand(string textKey, string id, Action action)
    {
        var item = new MenuItem { Header = language.Get(textKey) };
        AutomationProperties.SetAutomationId(item, id);
        item.Click += (_, _) =>
        {
            if (ItemsControl.ItemsControlFromItemContainer(item) is ContextMenu menu)
                menu.IsOpen = false;
            action();
        };
        return item;
    }

    private void AttachMenu(Button button, string nameKey, params MenuItem[] items)
    {
        var name = language.Get(nameKey);
        button.ToolTip = name;
        AutomationProperties.SetName(button, name);
        var menu = new ContextMenu { PlacementTarget = button, Placement = PlacementMode.Bottom };
        menu.Style = (Style)FindResource("SettingsMenu");
        foreach (var item in items) menu.Items.Add(item);
        panelMenus.Add(menu);
        button.ContextMenu = menu;
        button.Click += (_, _) => { menu.IsOpen = true; };
    }

    private string QuickCommandName(AiPrompt prompt) =>
        prompt.Id == AiPromptCatalog.ImproveWriting.Id && prompt.Name == AiPromptCatalog.ImproveWriting.Name
            ? language.Get("AiPanel_PolishText") : UiNames.Prompt(prompt, language);

    private void RefreshCustomEditor()
    {
        direct.IsEnabled = !Session.Busy && !string.IsNullOrWhiteSpace(input.Text);
        direct.Visibility = Session.Busy ? Visibility.Hidden : Visibility.Visible;
        rewriteReadOnlyLabel.Visibility = Session.Busy ? Visibility.Visible : Visibility.Collapsed;
        rewritePlaceholder.Visibility = !Session.Busy && input.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LayoutComparison()
    {
        var sideBySide = comparison.ActualWidth >= 620;
        var hasResult = Session.Current != null;
        if (readerSideBySide == sideBySide && readerHasResult == hasResult) return;
        readerSideBySide = sideBySide; readerHasResult = hasResult;
        comparison.ColumnDefinitions.Clear(); comparison.RowDefinitions.Clear();
        resultCard.Visibility = readerSplitter.Visibility = hasResult ? Visibility.Visible : Visibility.Collapsed;
        if (!hasResult) return;
        var ratio = sideBySide ? preferences.Settings.ReaderHorizontalRatio : preferences.Settings.ReaderVerticalRatio;
        if (sideBySide)
        {
            comparison.ColumnDefinitions.Add(new() { Width = new(ratio, GridUnitType.Star), MinWidth = 180 });
            comparison.ColumnDefinitions.Add(new() { Width = new(12) });
            comparison.ColumnDefinitions.Add(new() { Width = new(1 - ratio, GridUnitType.Star), MinWidth = 180 });
        }
        else
        {
            comparison.RowDefinitions.Add(new() { Height = new(ratio, GridUnitType.Star), MinHeight = 100 });
            comparison.RowDefinitions.Add(new() { Height = new(12) });
            comparison.RowDefinitions.Add(new() { Height = new(1 - ratio, GridUnitType.Star), MinHeight = 100 + 2 * ReaderHeaderHeight });
        }
        Grid.SetRow(resultCard, sideBySide ? 0 : 2); Grid.SetColumn(resultCard, sideBySide ? 2 : 0);
        Grid.SetRow(readerSplitter, sideBySide ? 0 : 1); Grid.SetColumn(readerSplitter, sideBySide ? 1 : 0);
        readerSplitter.ResizeDirection = sideBySide ? GridResizeDirection.Columns : GridResizeDirection.Rows;
        readerSplitter.HorizontalAlignment = sideBySide ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        readerSplitter.VerticalAlignment = sideBySide ? VerticalAlignment.Stretch : VerticalAlignment.Center;
        readerSplitter.Width = sideBySide ? 12 : double.NaN; readerSplitter.Height = sideBySide ? double.NaN : 12;
        readerSplitter.Cursor = sideBySide ? Cursors.SizeWE : Cursors.SizeNS;
        var line = new FrameworkElementFactory(typeof(Border)); line.SetValue(Border.BackgroundProperty, ActionUi.Line);
        line.SetValue(FrameworkElement.WidthProperty, sideBySide ? 1d : double.NaN);
        line.SetValue(FrameworkElement.HeightProperty, sideBySide ? double.NaN : 1d);
        line.SetValue(FrameworkElement.HorizontalAlignmentProperty, sideBySide ? HorizontalAlignment.Center : HorizontalAlignment.Stretch);
        line.SetValue(FrameworkElement.VerticalAlignmentProperty, sideBySide ? VerticalAlignment.Stretch : VerticalAlignment.Center);
        readerSplitter.Template = new ControlTemplate(typeof(GridSplitter)) { VisualTree = line };
    }

    private void SaveReaderRatio()
    {
        if (Session.Current == null) return;
        var horizontal = readerSideBySide == true;
        var first = horizontal ? comparison.ColumnDefinitions[0].ActualWidth : comparison.RowDefinitions[0].ActualHeight;
        var last = horizontal ? comparison.ColumnDefinitions[2].ActualWidth : comparison.RowDefinitions[2].ActualHeight;
        if (first + last <= 0) return;
        var ratio = Math.Clamp(first / (first + last), 0.2, 0.8);
        var settings = preferences.Settings;
        if (!preferences.TrySave(horizontal ? settings with { ReaderHorizontalRatio = ratio } : settings with { ReaderVerticalRatio = ratio }, out var error))
            hint.Text = error == null ? "" : UiText.Current(error, language.Culture);
    }

    private static Button QuietButton(string text, Action click, string? icon = null)
    {
        var button = ActionUi.Button(text, click, icon); button.Background = Brushes.Transparent;
        button.BorderBrush = Brushes.Transparent; button.Padding = new(6, 4, 6, 4); button.MinHeight = 28; button.Margin = new(0); return button;
    }

    private static Button ReaderIconButton(string icon, string label, Action click)
    {
        var button = ActionUi.Button("", click, icon);
        button.Margin = new(0);
        button.MinWidth = button.MinHeight = ReaderHeaderHeight;
        button.Padding = new(0);
        button.BorderBrush = ActionUi.Line;
        button.ToolTip = label;
        AutomationProperties.SetName(button, label);
        return button;
    }
    internal bool HasForeground => IsOwnedForeground(this);
    // Settings are a trusted capture-monitoring surface, never an Apply authorization surface.
    internal bool HasCaptureForeground => HasForeground || managementWindow != null && IsOwnedForeground(managementWindow);
    internal bool ContainsCaptureSurface(int x, int y) => Contains(x, y)
        || managementWindow != null && ContainsWindow(managementWindow, x, y)
        || panelMenus.Any(menu => menu.IsOpen && PresentationSource.FromVisual(menu) is HwndSource popup
            && Native.GetWindowRect(popup.Handle, out var bounds)
            && x >= bounds.Left && x < bounds.Right && y >= bounds.Top && y < bounds.Bottom);
    internal bool RequestManagement(SettingsCategory category)
    {
        if (preferences.SettingsHost == null) return false;
        managementWindow = preferences.SettingsHost; Topmost = false;
        if (preferences.RequestSettings(category)) return true;
        managementWindow = null; Topmost = true; return false;
    }
    private static bool IsOwnedForeground(Window window) => window.IsVisible && Native.GetForegroundWindow() == new WindowInteropHelper(window).Handle
        || window.OwnedWindows.Cast<Window>().Any(IsOwnedForeground);
    internal bool Contains(int x, int y) => ContainsWindow(this, x, y);
    private static bool ContainsWindow(Window window, int x, int y)
    {
        var handle = new WindowInteropHelper(window).Handle;
        return window.IsVisible && handle != 0 && Native.GetWindowRect(handle, out var r) && x >= r.Left && x < r.Right && y >= r.Top && y < r.Bottom
            || window.OwnedWindows.Cast<Window>().Any(w => ContainsWindow(w, x, y));
    }
    private void PlaceNearSelection()
    {
        var handle = new WindowInteropHelper(this).Handle; var anchor = selection?.Bounds;
        Native.GetCursorPos(out var cursor); var x = (int)(anchor?.X ?? cursor.X); var y = (int)(anchor?.Bottom ?? cursor.Y);
        var work = Native.WorkArea(x, y); var dpi = Math.Max(96, Native.GetDpiForWindow(handle)) / 96d;
        var width = Math.Min(800 * dpi, work.Width); var height = Math.Min(650 * dpi, work.Height);
        MinWidth = Math.Min(MinWidth, work.Width / dpi); MinHeight = Math.Min(MinHeight, work.Height / dpi);
        Native.SetWindowPos(handle, 0, (int)Math.Clamp(x, work.X, Math.Max(work.X, work.Right - width)),
            (int)Math.Clamp(y + 8, work.Y, Math.Max(work.Y, work.Bottom - height)), (int)width, (int)height, 0x0014);
    }
    private void ShowSettings()
    {
        if (RequestManagement(SettingsCategory.AiServices)) return;
        var window = new AiSettingsWindow(preferences) { Owner = this }; window.ShowDialog(); Refresh();
    }
    private void ShowInstruction()
    {
        if (Session.Current is not { } current) return;
        var detailLanguage = UiText.Capture();
        var window = new Window { Owner = this };
        ActionUi.Setup(window, detailLanguage.Get("AiPanelWindow_031", current.Id), 570, 420);
        var body = new DockPanel { Margin = new(16) };
        var close = ActionUi.Button(detailLanguage.Get("AiPanelWindow_032"), window.Close); close.HorizontalAlignment = HorizontalAlignment.Right;
        close.Margin = new(0, 10, 0, 0); DockPanel.SetDock(close, Dock.Bottom); body.Children.Add(close);
        var basisLabel = ActionUi.Text(UiText.Join(detailLanguage.Get("AiPanelWindow_033"), current.BasisId == null ? detailLanguage.Get("Ai_Original") : detailLanguage.Get("Ai_Version", current.BasisId)), 12, ActionUi.Muted); basisLabel.Margin = new(0, 0, 0, 10);
        DockPanel.SetDock(basisLabel, Dock.Top); body.Children.Add(basisLabel);
        var text = AiMarkdownView.Plain(current.Instruction); AutomationProperties.SetAutomationId(text, "AiFullInstruction"); body.Children.Add(text);
        window.Content = body; window.PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) { e.Handled = true; window.Close(); } };
        window.Show(); window.Activate();
    }
    private void OnPreferencesChanged()
    {
        pinFeedback.Text = "";
        if (lastProfile != preferences.SelectedProfile) { Stop(); lastProfile = preferences.SelectedProfile; }
        RefreshCategories(); Refresh();
        RenderSuggestions();
    }
    private void RefreshCategories()
    {
        var chosen = categoryValues.ElementAtOrDefault(category.SelectedIndex) ?? ""; syncing = true;
        var categories = preferences.Settings.Prompts.Where(p => p.Category.Length > 0).DistinctBy(p => p.Category).ToArray();
        categoryValues = new[] { "" }.Concat(categories.Select(p => p.Category)).ToArray();
        category.ItemsSource = new[] { language.Get("AiPanelWindow_035") }.Concat(categories.Select(p => UiNames.Category(p, language))).ToArray();
        category.SelectedIndex = Math.Max(0, Array.IndexOf(categoryValues, chosen)); syncing = false;
    }
    private void DifferenceChanged(object sender, RoutedEventArgs e)
    {
        if (!difference.IsEnabled || renderedText == null) return;
        renderedText = null;
        Refresh();
    }

    private void Refresh()
    {
        if (closed) return;
        syncing = true; if (input.Text != Session.Draft) { input.Text = Session.Draft; input.CaretIndex = input.Text.Length; } syncing = false;
        RefreshCustomEditor();
        RefreshRewriteStatus();
        var hasResult = Session.Current != null;
        RefreshRewriteSource();
        var profile = preferences.SelectedProfile;
        var serviceLabel = language.Get("AiPanel_ServiceSettingsFor", UiNames.ProviderAndModel(profile, language));
        serviceSettings.ToolTip = serviceLabel;
        AutomationProperties.SetHelpText(serviceSettings, serviceLabel);
        resultHeading.Text = language.Get("AiPanel_CurrentResult");
        resultMetadata.Visibility = hasResult ? Visibility.Visible : Visibility.Collapsed;
        difference.Visibility = hasResult ? Visibility.Visible : Visibility.Collapsed;
        difference.IsEnabled = Session.Current != null && Session.Original.Length <= 12000 && Session.Current.Text.Length <= 12000;
        if (!difference.IsEnabled && difference.IsChecked == true)
        {
            difference.IsChecked = false;
            renderedText = null;
        }
        var showingDifferences = difference.IsChecked == true;
        difference.ToolTip = language.Get(difference.IsEnabled ? "AiPanel_DifferenceHelp" : "AiPanel_DifferenceLimit");
        originalMetadata.Text = language.Get(showingDifferences ? "AiPanel_RemovedLegend" : "AiPanel_OriginalMetadata");
        originalMetadataRow.Visibility = hasResult ? Visibility.Visible : Visibility.Collapsed;
        previous.IsEnabled = !Session.Busy && Session.Index > 0; next.IsEnabled = !Session.Busy && Session.Index + 1 < Session.Versions.Count;
        previous.Visibility = next.Visibility = Session.Versions.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        if (Session.Current is { } current)
        {
            version.Text = language.Get("AiPanelWindow_045",(current.Id)); execution.Text = UiText.Join("· ", instructionNames.GetValueOrDefault(current.Id, language.Get("AiPanelWindow_046")));
            if (renderedText != current.Text)
            {
                renderedText = current.Text;
                if (showingDifferences)
                {
                    var comparisonText = TextComparison.Create(Session.Original, current.Text);
                    originalContent.Content = AiMarkdownView.Comparison(comparisonText.Original, true);
                    resultContent.Content = AiMarkdownView.Comparison(comparisonText.Result, false);
                    execution.Text = language.Get("AiPanel_AddedLegend");
                    execution.ToolTip = language.Get("AiPanel_AddedLegend");
                }
                else { originalContent.Content = original; resultContent.Content = language.Run(() => AiMarkdownView.Create(current.Text)); execution.ToolTip = execution.Text; }
            }
            if (showingDifferences) execution.Text = language.Get("AiPanel_AddedLegend");
        }
        outputActions.Visibility = hasResult ? Visibility.Visible : Visibility.Collapsed;
        copy.IsEnabled = hasResult;
        var writable = targetValid && CanApplyTarget() && apply != null;
        replace.Visibility = hasResult && writable ? Visibility.Visible : Visibility.Collapsed; replace.IsEnabled = !Session.Busy && !applying;
        var primaryCopy = hasResult && !writable;
        copy.Background = copy.BorderBrush = primaryCopy ? ActionUi.Accent : Brushes.White;
        if (!primaryCopy) copy.BorderBrush = ActionUi.Line;
        ActionUi.TintButton(copy, primaryCopy);
        copy.Resources["ControlHover"] = primaryCopy ? ActionUi.Brush("#2E58BE") : ActionUi.Brush("#EEF1F6");
        copy.Resources["ControlPressed"] = primaryCopy ? ActionUi.Brush("#24489F") : ActionUi.Brush("#E2E7F0");
        status.Text = language.Get(!targetValid ? "AiPanelWindow_050" : writable ? "AiPanelWindow_054" : "AiPanelWindow_052");
        RenderCommands();
        LayoutComparison();
    }

    private sealed record RewriteSourceChoice(long? VersionId, string Label);

    private void RefreshRewriteSource()
    {
        var choices = new List<RewriteSourceChoice> { new(null, BasisName(null)) };
        if (Session.Current is { } current)
            choices.Add(DescribeRewriteSource(current.Id));
        if (Session.BasisId is { } basisId && basisId != Session.Current?.Id)
            choices.Add(DescribeRewriteSource(basisId));

        syncingRewriteSource = true;
        if (rewriteSource.ItemsSource is not IEnumerable<RewriteSourceChoice> previousChoices || !choices.SequenceEqual(previousChoices))
            rewriteSource.ItemsSource = choices;
        rewriteSource.SelectedItem = rewriteSource.Items.Cast<RewriteSourceChoice>().Single(choice => choice.VersionId == Session.BasisId);
        rewriteSource.ToolTip = ((RewriteSourceChoice)rewriteSource.SelectedItem).Label;
        rewriteSource.IsEnabled = !Session.Busy;
        syncingRewriteSource = false;
    }

    private RewriteSourceChoice DescribeRewriteSource(long id) =>
        new(id, instructionNames.TryGetValue(id, out var instruction)
            ? UiText.Join(BasisName(id), " · ", instruction) : BasisName(id));

    private void ChangeRewriteSource()
    {
        if (syncingRewriteSource || Session.Busy || rewriteSource.SelectedItem is not RewriteSourceChoice choice
            || choice.VersionId == Session.BasisId) return;
        if (choice.VersionId == null) Session.FromOriginal();
        else if (choice.VersionId == Session.Current?.Id) Session.ContinueCurrent();
        SetRewriteStatus("");
        Refresh();
    }

    private void MoveRewriteHistory(int delta)
    {
        Session.MoveHistory(delta);
        SetRewriteStatus("");
        Refresh();
    }

    internal async Task SubmitAsync(string instruction, string? promptId = null)
    {
        if (closed || Session.Busy || string.IsNullOrWhiteSpace(instruction)) return;
        ResetSuggestionMatches();
        var savedPrompt = preferences.Settings.Prompts.FirstOrDefault(p => p.Id == promptId);
        var instructionName = savedPrompt == null ? language.Get("AiPanelWindow_055") : QuickCommandName(savedPrompt);
        var profile = preferences.SelectedProfile;
        if (AiPolicy.ValidateProfile(profile) != null) { SetRewriteStatus(language.Get("AiPanelWindow_056")); return; }
        var key = profile.Protocol == AiProtocol.CodexCli ? "" : preferences.Secrets.Get(profile) ?? "";
        if (profile.Protocol == AiProtocol.Responses && key.Length == 0) { SetRewriteStatus(language.Get("AiPanelWindow_057")); return; }
        AiRequestTicket ticket;
        try { ticket = Session.Begin(instruction); } catch (ArgumentException) { SetRewriteStatus(language.Get("AiPanelWindow_058")); return; }
        using var cancellation = new CancellationTokenSource(); request = cancellation; var interaction = interactionRevision;
        runningPromptId = promptId;
        hint.Text = "";
        SetRewriteStatus(savedPrompt == null ? language.Get("AiPanel_Rewriting")
            : language.Get("AiPanel_RunningCommand", UiNames.Prompt(savedPrompt, language)));
        Refresh();
        void ReportFailure(string message) =>
            SetRewriteStatus(message, () => _ = SubmitAsync(instruction, promptId));
        try
        {
            var result = await client.ExecuteAsync(profile, key, ticket.SourceText, ticket.Instruction, cancellation.Token);
            if (closed || cancellation.IsCancellationRequested) return;
            if (!result.Success) { ReportFailure(WithPreservedVersion(language.Run(() => AiErrorMessages.Describe(result.Status)))); return; }
            if (!Session.Complete(ticket, result.Text, consumeDraft: promptId == null))
            { ReportFailure(WithPreservedVersion(language.Get("AiPanel_NoRewriteResult"))); return; }
            instructionNames[Session.Current!.Id] = instructionName;
            versionPromptIds[Session.Current.Id] = promptId;
            foreach (var id in versionPromptIds.Keys.Where(id => !Session.Versions.Any(v => v.Id == id)).ToArray()) versionPromptIds.Remove(id);
            renderedText = null;
            difference.IsChecked = false;
            foreach (var id in instructionNames.Keys.Where(id => !Session.Versions.Any(v => v.Id == id)).ToArray()) instructionNames.Remove(id);
            SetRewriteStatus("");
            if (promptId != null)
            {
                var settings = preferences.Settings;
                if (!preferences.TrySave(settings with { RecentIds = new[] { promptId }.Concat(settings.RecentIds).Distinct().Take(10).ToArray() }, out _))
                    hint.Text = language.Get("AiPanelWindow_061");
            }
            Refresh();
            if (promptId == null && interaction == interactionRevision && Session.Draft.Length == 0 && HasForeground) input.Focus();
        }
        catch (OperationCanceledException)
        { if (!closed && ReferenceEquals(request, cancellation)) ReportFailure(WithPreservedVersion(language.Get("AiPanel_RewriteFailed"))); }
        catch (Exception e) when (e is InvalidOperationException or System.IO.IOException or HttpRequestException or ObjectDisposedException)
        { if (!closed && ReferenceEquals(request, cancellation)) ReportFailure(WithPreservedVersion(language.Get("AiPanel_RewriteFailed"))); }
        finally { if (ReferenceEquals(request, cancellation)) { request = null; runningPromptId = null; Session.Cancel(); if (!closed) Refresh(); } }
    }
    private string BasisName(long? id) => id == null ? language.Get("Ai_Original") : language.Get("Ai_Version", id);
    private string WithPreservedVersion(string message) =>
        Session.Current == null ? message : language.Get("AiPanel_RewriteFailureWithPrevious", message);
    private void Stop(bool showFeedback = false)
    {
        var cancellation = request;
        if (cancellation == null) return;
        var restoreFocus = showFeedback && stopRewrite.IsKeyboardFocused;
        request = null;
        runningPromptId = null;
        Session.Cancel();
        cancellation.Cancel();
        if (closed)
        {
            spinnerRotation.BeginAnimation(RotateTransform.AngleProperty, null);
            return;
        }
        SetRewriteStatus(showFeedback
            ? language.Get(Session.Current == null ? "AiPanel_RewriteStopped" : "AiPanelWindow_062") : "");
        Refresh();
        if (restoreFocus && HasForeground) input.Focus();
    }
    internal void InvalidateTarget()
    {
        targetValid = false;
        Stop();
        if (closed) return;
        hint.Text = "";
        SetRewriteStatus("");
        Refresh();
    }
    internal async Task ApplyAsync()
    {
        if (closed || applying || Session.Busy || !targetValid || apply == null || Session.Current == null
            || !CanApplyTarget()) return;
        applying = true; Refresh();
        try { if (await apply(Session.Current.Text)) Close(); else { targetValid = false; hint.Text = ""; } }
        finally { applying = false; Refresh(); }
    }
    private bool CanApplyTarget() => selection != null
        ? SessionPolicy.CanWrite(selection, selection.Target)
        : localCanApply?.Invoke() == true;
    private void Copy() => Copy(originalText: false);
    private void Copy(bool originalText)
    {
        var text = originalText ? Session.Original : Session.Current?.Text;
        if (text == null) return;
        try
        {
            Clipboard.SetText(text);
            hint.Text = language.Get("AiPanelWindow_067");
            if (originalText)
            {
                copyOriginal.Content = ActionUi.Icon("check", ActionUi.Accent, 16);
                copyOriginalFeedback.Stop();
                copyOriginalFeedback.Start();
            }
        }
        catch (ExternalException)
        {
            if (originalText) ResetOriginalCopyFeedback();
            hint.Text = language.Get("AiPanelWindow_068");
        }
    }

    private void ResetOriginalCopyFeedback()
    {
        copyOriginalFeedback.Stop();
        copyOriginal.Content = ActionUi.Icon("copy", size: 16);
    }
    private void TogglePin(AiPrompt prompt, ToggleButton pin)
    {
        if (!preferences.TogglePin(prompt.Id, out var error))
        {
            pin.IsChecked = preferences.Settings.PinnedIds.Contains(prompt.Id);
            pinFeedback.Text = error == null ? "" : UiText.Current(error, language.Culture);
            return;
        }
        var pinned = preferences.Settings.PinnedIds.Contains(prompt.Id);
        pinFeedback.Text = language.Get(pinned ? "SettingsFeedback_Pinned" : "SettingsFeedback_Unpinned", UiNames.Prompt(prompt, language));
    }
    private void EditPrompt(AiPrompt? prompt)
    {
        preferences.OpenEditor(this, prompt);
    }
    private void DeletePrompt(AiPrompt prompt)
    { if (!preferences.DeletePrompt(prompt.Id, out var error)) hint!.Text = error == null ? "" : UiText.Current(error, language.Culture); }
    private void InputKey(object sender, KeyEventArgs e)
    {
        if (composing || e.Key == Key.ImeProcessed || Keyboard.Modifiers != ModifierKeys.None) return;
        if (e.Key == Key.Enter) { e.Handled = true; if (!e.IsRepeat) _ = SubmitAsync(input.Text); }
        if (e.Key == Key.Down && !Session.Busy && input.CaretIndex == input.Text.Length && input.SelectionLength == 0)
        {
            if (!commandArea.IsVisible) ShowSuggestions();
            var candidates = commandArea.IsVisible ? commandButtons : suggestionButtons;
            if (candidates.Count > 0) { candidates[0].Focus(); e.Handled = true; }
        }
    }
    private void WindowKey(object sender, KeyEventArgs e)
    {
        if (composing || e.Key == Key.ImeProcessed) return;
        if (e.Key == Key.Escape && Session.Busy)
        {
            e.Handled = true;
            Stop(showFeedback: true);
            return;
        }
        if (e.Key == Key.Escape && suggestions.IsVisible && !commandArea.IsVisible
            && (showingSuggestionMatches || suggestions.IsKeyboardFocusWithin))
        {
            e.Handled = true;
            if (suggestions.IsKeyboardFocusWithin) input.Focus();
            ResetSuggestionMatches();
            return;
        }
        if (e.Key == Key.Escape && commandRows.IsKeyboardFocusWithin)
        { e.Handled = true; input.Focus(); return; }
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            if (commandArea.IsVisible) HideCommands();
            else Close();
        }
        else if ((e.Key == Key.R || e.Key == Key.System && e.SystemKey == Key.R)
            && Keyboard.Modifiers == ModifierKeys.Alt && copy.IsVisible)
        { e.Handled = true; Copy(); }
        else if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.Control) { e.Handled = true; _ = ApplyAsync(); }
        else if (e.Key == Key.C && Keyboard.Modifiers == ModifierKeys.Control && !input.IsKeyboardFocusWithin)
        {
            var selected = Keyboard.FocusedElement is TextBox box && box.SelectionLength > 0
                || originalContent.Content is FlowDocumentScrollViewer originalViewer && originalViewer.IsKeyboardFocusWithin && !originalViewer.Selection.IsEmpty
                || resultContent.Content is FlowDocumentScrollViewer viewer && viewer.IsKeyboardFocusWithin && !viewer.Selection.IsEmpty;
            if (!selected) { e.Handled = true; Copy(originalContent.IsKeyboardFocusWithin); }
        }
    }
}
