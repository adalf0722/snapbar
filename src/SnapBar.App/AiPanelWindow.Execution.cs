using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace SnapBar.App;

internal sealed partial class AiPanelWindow
{
    private static readonly Brush ReadOnlyInputFocus = ActionUi.Brush("#78869A");
    private readonly Border rewriteStatus = new();
    private readonly TextBlock rewriteStatusText = ActionUi.Text("", 13);
    private readonly RotateTransform spinnerRotation = new();
    private readonly Path rewriteSpinner = new();
    private readonly Grid suggestionSlot = new();
    private readonly Button stopRewrite, retryRewrite;
    private Action? retryRequest;

    private (StackPanel Host, Button Stop, Button Retry) BuildRewriteStatus()
    {
        Button CreateStatusButton(string label, string id, Action click)
        {
            var button = ActionUi.Button(label, click);
            button.MinHeight = 28;
            button.Padding = new(10, 0, 10, 0);
            button.Margin = new(8, 0, 0, 0);
            button.BorderBrush = ActionUi.Line;
            button.VerticalAlignment = VerticalAlignment.Center;
            DockPanel.SetDock(button, Dock.Right);
            AutomationProperties.SetAutomationId(button, id);
            return button;
        }

        var stop = CreateStatusButton(language.Get("AiPanelWindow_004"), "AiStopRewrite", () => Stop(showFeedback: true));
        var retry = CreateStatusButton(language.Get("AiPanel_RetryRewrite"), "AiRetryRewrite", () =>
        {
            input.Focus();
            retryRequest?.Invoke();
        });
        var row = new DockPanel();
        row.Children.Add(stop);
        row.Children.Add(retry);

        rewriteSpinner.Data = Geometry.Parse("M8,2 A6,6 0 1 1 2,8");
        rewriteSpinner.Width = rewriteSpinner.Height = 16;
        rewriteSpinner.Stroke = ActionUi.Accent;
        rewriteSpinner.StrokeThickness = 2;
        rewriteSpinner.StrokeStartLineCap = rewriteSpinner.StrokeEndLineCap = PenLineCap.Round;
        rewriteSpinner.VerticalAlignment = VerticalAlignment.Center;
        rewriteSpinner.Margin = new(0, 0, 8, 0);
        rewriteSpinner.RenderTransformOrigin = new(0.5, 0.5);
        rewriteSpinner.RenderTransform = spinnerRotation;
        rewriteSpinner.Visibility = Visibility.Collapsed;
        row.Children.Add(rewriteSpinner);

        rewriteStatusText.TextWrapping = TextWrapping.NoWrap;
        rewriteStatusText.TextTrimming = TextTrimming.CharacterEllipsis;
        rewriteStatusText.FontWeight = FontWeights.SemiBold;
        AutomationProperties.SetAutomationId(rewriteStatusText, "AiRewriteStatusText");
        AutomationProperties.SetLiveSetting(rewriteStatusText, AutomationLiveSetting.Polite);
        row.Children.Add(rewriteStatusText);

        rewriteStatus.Height = 36;
        rewriteStatus.Padding = new(10, 0, 4, 0);
        rewriteStatus.BorderBrush = ActionUi.Line;
        rewriteStatus.BorderThickness = new(1);
        rewriteStatus.CornerRadius = new(8);
        rewriteStatus.Margin = new(0, 0, 0, 8);
        rewriteStatus.Child = row;
        rewriteStatus.Visibility = Visibility.Collapsed;
        AutomationProperties.SetAutomationId(rewriteStatus, "AiRewriteStatus");

        suggestionSlot.Children.Add(suggestions);
        var host = new StackPanel();
        host.Children.Add(rewriteStatus);
        host.Children.Add(suggestionSlot);
        DockPanel.SetDock(host, Dock.Top);
        return (host, stop, retry);
    }

    private void SetRewriteStatus(string message, Action? retry = null)
    {
        retryRequest = retry;
        var changed = rewriteStatusText.Text != message;
        rewriteStatusText.Text = message;
        rewriteStatusText.ToolTip = message.Length == 0 ? null : message;
        RefreshRewriteStatus();
        if (changed && message.Length > 0 && AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
            UIElementAutomationPeer.CreatePeerForElement(rewriteStatusText)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
    }

    private void RefreshRewriteStatus()
    {
        var busy = Session.Busy;
        if (input.IsReadOnly != busy)
        {
            input.IsReadOnly = busy;
            input.Background = busy ? ActionUi.Canvas : Brushes.White;
            input.ToolTip = language.Get(busy ? "AiPanel_RewriteReadOnlyHelp" : "AiPanel_CustomRewriteKeys");
            if (busy)
            {
                input.CaretBrush = Brushes.Transparent;
                input.Resources["ControlInputFocus"] = ReadOnlyInputFocus;
            }
            else
            {
                input.ClearValue(TextBox.CaretBrushProperty);
                input.Resources.Remove("ControlInputFocus");
            }
        }

        suggestionSlot.Visibility = busy ? Visibility.Collapsed : Visibility.Visible;
        rewriteStatus.Visibility = rewriteStatusText.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        rewriteStatus.Background = busy ? ActionUi.Pale : Brushes.White;
        stopRewrite.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        retryRewrite.Visibility = !busy && retryRequest != null ? Visibility.Visible : Visibility.Collapsed;
        var spinnerVisibility = busy ? Visibility.Visible : Visibility.Collapsed;
        if (rewriteSpinner.Visibility != spinnerVisibility)
        {
            rewriteSpinner.Visibility = spinnerVisibility;
            spinnerRotation.BeginAnimation(RotateTransform.AngleProperty, busy && SystemParameters.ClientAreaAnimation
                ? new DoubleAnimation(0, 360, TimeSpan.FromMilliseconds(950)) { RepeatBehavior = RepeatBehavior.Forever }
                : null);
        }
    }
}
