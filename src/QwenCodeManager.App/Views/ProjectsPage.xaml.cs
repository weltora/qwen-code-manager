using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using QwenCodeManager.App.Services;
using QwenCodeManager.App.ViewModels;

namespace QwenCodeManager.App.Views;

public sealed partial class ProjectsPage : Page
{
    public MainViewModel ViewModel { get; }

    private ProjectViewModel? Selected => ViewModel.SelectedProject;
    private ListViewItem? _selectedContainer;

    public ProjectsPage()
    {
        InitializeComponent();
        ViewModel = new MainViewModel(App.Services);
        DataContext = ViewModel;
        Loaded += async (_, _) => await ViewModel.ReloadAsync();
    }

    private void ProjectList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        try
        {
            // Reset previously selected card border
            if (_selectedContainer is not null)
            {
                var oldCard = FindCardBorder(_selectedContainer);
                if (oldCard is not null)
                {
                    oldCard.BorderBrush = (Brush)Application.Current.Resources["StrokeSoftBrush"];
                    oldCard.BorderThickness = new Thickness(1);
                }
                _selectedContainer = null;
            }

            // Apply amber outline to newly selected card
            if (ProjectList.SelectedItem is not null)
            {
                _selectedContainer = ProjectList.ItemContainerGenerator
                    .ContainerFromItem(ProjectList.SelectedItem) as ListViewItem;
                if (_selectedContainer is not null)
                {
                    var card = FindCardBorder(_selectedContainer);
                    if (card is not null)
                    {
                        card.BorderBrush = (Brush)Application.Current.Resources["AmberAccentBrush"];
                        card.BorderThickness = new Thickness(2);
                    }
                }
            }
        }
        catch
        {
            // Never let selection visual crash the app
        }
    }

    private static Border? FindCardBorder(DependencyObject parent)
    {
        try
        {
            int children = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < children; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is Border border && border.CornerRadius.TopLeft > 0)
                {
                    return border;
                }
                var result = FindCardBorder(child);
                if (result is not null) return result;
            }
        }
        catch
        {
            // Visual tree not ready or broken — return null
        }
        return null;
    }

    private void ContinueSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.ContinueCommand.Execute(null);

    private void NewSessionSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.NewSessionCommand.Execute(null);

    private void OpenFolderSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.OpenFolderCommand.Execute(null);

    private void OpenTerminalSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.OpenTerminalCommand.Execute(null);

    private void OpenGitHubSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.OpenGitHubCommand.Execute(null);

    private void CheckpointSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.OpenCheckpointCommand.Execute(null);

    private void QwenMdSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.OpenQwenMdCommand.Execute(null);

    private void SkillsSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.OpenSkillsCommand.Execute(null);

    private void RefreshSelected_Click(object sender, RoutedEventArgs e) =>
        Selected?.RefreshCardCommand.Execute(null);

    private void ShowAllSessions_Click(object sender, RoutedEventArgs e) =>
        NavigationService.Navigate("Sessions");

    private async void EditSelected_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is { } vm)
        {
            await ProjectEditDialog.ShowAsync(vm);
        }
    }

    private async void RemoveSelected_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { } vm)
        {
            return;
        }

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = "Убрать из менеджера",
            Content = $"Убрать «{vm.Name}» из Qwen Code Manager?\nФайлы проекта на диске НЕ удаляются.",
            PrimaryButtonText = "Убрать",
            CloseButtonText = "Отмена",
            DefaultButton = ContentDialogButton.Close,
            RequestedTheme = ElementTheme.Dark,
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            await vm.RemoveCommand.ExecuteAsync(null);
        }
    }
}
