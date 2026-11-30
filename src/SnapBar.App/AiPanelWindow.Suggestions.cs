using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using SnapBar.Core;

namespace SnapBar.App;

internal sealed partial class AiPanelWindow
{
    private readonly Border suggestions;
    private readonly Grid suggestionItems = new();
    private readonly Button suggestionLibrary;
    private readonly List<Button> suggestionButtons = [];
    private string commandQuery = "";
    private bool showingSuggestionMatches;

    private void UpdateCommandQuery(bool reveal)
    {
        if (commandQuery == input.Text) return;
        commandQuery = input.Text;
        RenderCommands();
        if (reveal) ShowSuggestions();
    }

    private void ShowSuggestions()
    {
        if (closed || composing || Session.Busy || commandArea.IsVisible) return;
        suggestions.Visibility = Visibility.Visible;
        showingSuggestionMatches = !string.IsNullOrWhiteSpace(commandQuery);
        RenderSuggestions();
    }

    private void RenderSuggestions()
    {
        if (suggestions.Visibility != Visibility.Visible) return;
        var libraryOpen = commandArea.Visibility == Visibility.Visible;
        var libraryLabel = language.Get(libraryOpen ? "AiPanel_CloseLibrary" : "AiPanel_AllCommands");
        ((TextBlock)((StackPanel)suggestionLibrary.Content).Children[0]).Text = libraryLabel;
        AutomationProperties.SetName(suggestionLibrary, libraryLabel);
        suggestionItems.Children.Clear();
        suggestionButtons.Clear();
        if (libraryOpen) return;

        var query = showingSuggestionMatches ? commandQuery.Trim() : "";
        var settings = preferences.Settings;
        IEnumerable<AiPrompt> candidates = query.Length == 0
            ? settings.PinnedIds
                .Select(id => settings.Prompts.FirstOrDefault(prompt => prompt.Id == id)).OfType<AiPrompt>()
            : UiNames.SearchPrompts(settings, query, null, recentFirst: true, language: language)
                .OrderByDescending(prompt => string.Equals(UiNames.Prompt(prompt, language), query, StringComparison.CurrentCultureIgnoreCase));
        var prompts = candidates.Take(3).ToArray();
        for (var index = 0; index < prompts.Length; index++)
        {
            var prompt = prompts[index];
            var name = UiNames.Prompt(prompt, language);
            var button = ActionUi.Button(name, () => RunSavedPrompt(prompt.Id));
            button.ToolTip = name;
            button.Margin = new(0, 0, 6, 0);
            button.Padding = new(8, 0, 8, 0);
            button.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            AutomationProperties.SetAutomationId(button, "AiSuggested_" + prompt.Id);
            button.PreviewKeyDown += CommandKey;
            var text = ActionUi.Text(name, 13);
            text.TextTrimming = TextTrimming.CharacterEllipsis;
            text.TextWrapping = TextWrapping.NoWrap;
            var content = new DockPanel { VerticalAlignment = VerticalAlignment.Center };
            content.Children.Add(new AiIconPresenter
            {
                IconId = AiIconCatalog.ForPrompt(prompt), Width = 16, Height = 16, Margin = new(0, 0, 6, 0)
            });
            content.Children.Add(text);
            button.Content = content;
            Grid.SetColumn(button, index);
            suggestionItems.Children.Add(button);
            suggestionButtons.Add(button);
        }
        if (prompts.Length == 0 && query.Length > 0)
        {
            var empty = ActionUi.Text(language.Get("AiPanel_NoMatchingCommands"), 12, ActionUi.Muted);
            empty.VerticalAlignment = VerticalAlignment.Center;
            AutomationProperties.SetAutomationId(empty, "AiSuggestionsNoMatch");
            Grid.SetColumnSpan(empty, suggestionItems.ColumnDefinitions.Count);
            suggestionItems.Children.Add(empty);
        }
        suggestionButtons.Add(suggestionLibrary);
    }

    private void ResetSuggestionMatches()
    {
        if (!showingSuggestionMatches) return;
        showingSuggestionMatches = false;
        RenderSuggestions();
    }

    private void ToggleSuggestedLibrary()
    {
        if (commandArea.Visibility == Visibility.Visible)
        {
            HideCommands();
            suggestionLibrary.Focus();
        }
        else ShowCommands();
    }

    private void RunSavedPrompt(string id)
    {
        var prompt = preferences.Settings.Prompts.FirstOrDefault(item => item.Id == id);
        if (prompt == null || Session.Busy || composing) return;
        input.Focus();
        _ = SubmitAsync(prompt.Instruction, prompt.Id);
    }
}
