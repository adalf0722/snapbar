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

public sealed partial class PopupWindow
{
    private readonly Popup aiCommands = new() { Placement = PlacementMode.Bottom, StaysOpen = true, AllowsTransparency = true };
    private readonly StackPanel aiCommandRows = new();
    private readonly ScrollViewer aiCommandScroll = new()
    {
        Focusable = false,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
    };
    private readonly DispatcherTimer aiOpenTimer = new() { Interval = TimeSpan.FromMilliseconds(180) };
    private readonly DispatcherTimer aiCloseTimer = new() { Interval = TimeSpan.FromMilliseconds(260) };
    private Button? aiAnchor;
    private int aiCommandIndex;
    private double aiWheelMovement;
    private DispatcherOperation? aiWheelOperation;
    private bool aiCommandsDark;
    private HwndSource? aiPopupSource;
    internal Func<IReadOnlyList<AiPrompt>>? AiCommands { get; set; }
    internal event Action<string>? AiCommandRequested;

    private void InitializeAiCommands()
    {
        ActionUi.LoadStyles(aiCommandRows);
        aiCommands.PopupAnimation = SystemParameters.MenuAnimation ? PopupAnimation.Slide : PopupAnimation.None;
        aiCommandScroll.Content = aiCommandRows;
        AutomationProperties.SetAutomationId(aiCommandScroll, "AiPinnedCommandsScroll");
        aiCommands.Child = ActionUi.Card(aiCommandScroll, new(4));
        aiCommands.Opened += (_, _) =>
        {
            if (PresentationSource.FromVisual(aiCommandRows) is not HwndSource source || source == aiPopupSource) return;
            aiPopupSource = source;
            source.AddHook((nint hwnd, int message, nint w, nint l, ref bool handled) =>
            {
                if (message != Native.WM_MOUSEACTIVATE) return 0;
                handled = true;
                return 3;
            });
        };
        ((FrameworkElement)aiCommands.Child).MouseEnter += (_, _) => aiCloseTimer.Stop();
        ((FrameworkElement)aiCommands.Child).MouseLeave += (_, _) => ScheduleAiClose();
        aiOpenTimer.Tick += (_, _) => { aiOpenTimer.Stop(); OpenAiCommands(); };
        aiCloseTimer.Tick += (_, _) =>
        {
            aiCloseTimer.Stop();
            if (aiAnchor?.IsMouseOver != true && !aiCommands.Child.IsMouseOver
                && (!Native.GetCursorPos(out var pointer) || !ContainsAiCommands(pointer.X, pointer.Y)))
                CloseAiCommands();
        };
        Closed += (_, _) => CloseAiCommands();
    }

    private void AttachAiCommands(Button anchor, bool dark)
    {
        aiAnchor = anchor;
        aiCommandsDark = dark;
        if (AiCommands?.Invoke().Count is not > 0 || !anchor.IsEnabled) return;
        anchor.MouseEnter += (_, _) =>
        {
            aiCloseTimer.Stop();
            if (!aiCommands.IsOpen && !MenuOpen) aiOpenTimer.Start();
        };
        anchor.MouseLeave += (_, _) => { aiOpenTimer.Stop(); ScheduleAiClose(); };
    }

    private void OpenAiCommands()
    {
        if (!IsVisible || MenuOpen || aiAnchor is not { IsVisible: true, IsEnabled: true }
            || snapshot == null || Native.GetIdentity(Native.GetForegroundWindow()) != snapshot.Target) return;
        if (aiCommands.IsOpen) return;
        var prompts = AiCommands?.Invoke();
        if (prompts == null || prompts.Count == 0) return;
        aiCommandIndex = -1;
        aiCommandRows.Children.Clear();
        var border = (Border)aiCommands.Child;
        border.Background = aiCommandsDark ? ActionUi.DarkSurface : Brushes.White;
        border.BorderBrush = aiCommandsDark ? ActionUi.DarkLine : ActionUi.Line;
        aiCommandRows.Resources["ControlHover"] = aiCommandsDark ? ActionUi.DarkHover : ActionUi.Pale;
        foreach (var prompt in prompts)
        {
            var name = UiNames.Prompt(prompt);
            var button = ActionUi.Button(name, () =>
            {
                if (!aiCommands.IsOpen) return;
                CloseAiCommands();
                AiCommandRequested?.Invoke(prompt.Id);
            });
            var content = (StackPanel)button.Content;
            content.Children.Insert(0, new AiIconPresenter
            {
                IconId = AiIconCatalog.ForPrompt(prompt), Width = 16, Height = 16, Margin = new(0, 0, 7, 0)
            });
            ((TextBlock)content.Children[1]).MaxWidth = 200;
            button.HorizontalContentAlignment = HorizontalAlignment.Left;
            button.Focusable = false;
            button.Background = Brushes.Transparent; button.BorderThickness = new(0); button.Margin = new(0);
            AutomationProperties.SetAutomationId(button, "AiPinned_" + prompt.Id);
            ActionUi.TintButton(button, aiCommandsDark);
            aiCommandRows.Children.Add(button);
        }
        var top = aiAnchor.PointToScreen(new Point(0, 0));
        var bottom = aiAnchor.PointToScreen(new Point(0, aiAnchor.ActualHeight));
        var area = Native.WorkArea((int)top.X, (int)top.Y);
        var scale = VisualTreeHelper.GetDpi(aiAnchor).DpiScaleY;
        var above = (top.Y - area.Y) / scale;
        var below = (area.Bottom - bottom.Y) / scale;
        const double frameHeight = 10;
        aiCommandRows.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        aiCommandScroll.MaxHeight = Math.Max(1, Math.Min(240, Math.Max(above, below) - frameHeight));
        var popupHeight = Math.Min(aiCommandRows.DesiredSize.Height, aiCommandScroll.MaxHeight) + frameHeight;
        aiCommands.Placement = popupHeight > below && above > below ? PlacementMode.Top : PlacementMode.Bottom;
        aiCommands.PlacementTarget = aiAnchor;
        aiCommandScroll.ScrollToTop();
        aiCommands.IsOpen = true;
    }

    internal bool TryScrollAiCommands(int x, int y, int delta)
    {
        if (!IsVisible || !ContainsAiCommands(x, y)) return false;

        // The flyout does not activate, so wheel input must not depend on Windows' inactive-window setting.
        aiCloseTimer.Stop();
        aiWheelMovement -= delta * (48d / 120);
        aiWheelOperation ??= Dispatcher.InvokeAsync(() =>
        {
            aiWheelOperation = null;
            var offset = aiCommandScroll.VerticalOffset + aiWheelMovement;
            aiWheelMovement = 0;
            aiCommandScroll.ScrollToVerticalOffset(Math.Clamp(offset, 0, aiCommandScroll.ScrollableHeight));
        }, DispatcherPriority.Input);
        return true;
    }

    private bool ContainsAiCommands(int x, int y) => aiCommands.IsOpen
        && PresentationSource.FromVisual(aiCommandRows) is HwndSource source && ContainsWindow(source.Handle, x, y);

    private void ScheduleAiClose()
    {
        if (!aiCommands.IsOpen) return;
        aiCloseTimer.Stop();
        aiCloseTimer.Start();
    }

    private void CloseAiCommands()
    {
        aiOpenTimer.Stop();
        aiCloseTimer.Stop();
        aiWheelOperation?.Abort();
        aiWheelOperation = null;
        aiWheelMovement = 0;
        aiCommands.IsOpen = false;
        aiCommandIndex = -1;
    }

    private bool HandleAiCommandKey(uint key)
    {
        if (!aiCommands.IsOpen && key == 0x28 && aiAnchor?.IsMouseOver == true)
            OpenAiCommands();
        if (!aiCommands.IsOpen) return false;
        if (key == 0x1B) { CloseAiCommands(); return true; }
        var count = aiCommandRows.Children.Count;
        if (key == 0x0D && count > 0)
        {
            ((Button)aiCommandRows.Children[Math.Max(0, aiCommandIndex)]).RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            return true;
        }
        if (key is not (0x26 or 0x28) || count == 0) return false;
        aiCloseTimer.Stop();
        aiCommandIndex = aiCommandIndex < 0 ? key == 0x28 ? 0 : count - 1 : (aiCommandIndex + (key == 0x28 ? 1 : -1) + count) % count;
        for (var i = 0; i < count; i++)
            ((Button)aiCommandRows.Children[i]).Background = i == aiCommandIndex
                ? aiCommandsDark ? ActionUi.DarkHover : ActionUi.Pale : Brushes.Transparent;
        ((Button)aiCommandRows.Children[aiCommandIndex]).BringIntoView();
        return true;
    }
}
