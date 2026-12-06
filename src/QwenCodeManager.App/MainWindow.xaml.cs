using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using QwenCodeManager.App.Services;
using QwenCodeManager.App.ViewModels;
using QwenCodeManager.App.Views;

namespace QwenCodeManager.App;

public sealed partial class MainWindow : Window
{
    public ShellViewModel Shell { get; }

    public MainWindow()
    {
        InitializeComponent();
        Shell = new ShellViewModel(App.Services);

        Title = "Qwen Code Manager";
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        WindowSize.SetMinSize(hwnd, 900, 560);
        WindowSize.Resize(hwnd, 1280, 800);

        ContentFrame.Navigate(typeof(ProjectsPage));
        NavProjects.IsChecked = true;
        RootGrid.Loaded += MainWindow_Loaded;
        NavigationService.NavigateRequested += NavigateTo;
        Closed += (_, _) => NavigationService.NavigateRequested -= NavigateTo;

        // Subscribe to Shell property changes
        Shell.PropertyChanged += Shell_PropertyChanged;
        UpdateQwenStatus();
        UpdateQwenVersion();
        UpdateSessionsCount();
        UpdateMemoryStatus();
    }

    private void NavigateTo(string tag)
    {
        var button = tag switch
        {
            "Sessions" => NavSessions,
            "Memory" => NavMemory,
            "Settings" => NavSettings,
            "About" => NavAbout,
            _ => NavProjects,
        };
        button.IsChecked = true;
    }

    private void Nav_Checked(object sender, RoutedEventArgs e)
    {
        if (ContentFrame is null || sender is not RadioButton button || button.IsChecked != true)
        {
            return;
        }

        var page = (button.Tag as string) switch
        {
            "Sessions" => typeof(SessionsPage),
            "Memory" => typeof(MemoryPage),
            "Settings" => typeof(SettingsPage),
            "About" => typeof(AboutPage),
            _ => typeof(ProjectsPage),
        };

        if (ContentFrame.CurrentSourcePageType != page)
        {
            ContentFrame.Navigate(page);
        }
    }

    private void Shell_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ShellViewModel.QwenFound):
                UpdateQwenStatus();
                break;
            case nameof(ShellViewModel.QwenVersionText):
                UpdateQwenVersion();
                break;
            case nameof(ShellViewModel.TotalSessions):
                UpdateSessionsCount();
                break;
            case nameof(ShellViewModel.MemoryAvailable):
            case nameof(ShellViewModel.MemoryStatusText):
                UpdateMemoryStatus();
                break;
        }
    }

    private void UpdateQwenStatus()
    {
        var found = Shell.QwenFound;
        var dotBrush = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources[found ? "OkGreenBrush" : "ErrRedBrush"];
        var text = found ? "Ready" : "Not found";

        QwenStatusDot.Fill = dotBrush;
        QwenStatusDot2.Fill = dotBrush;
        QwenReadyTextBlock.Text = text;
        QwenReadyTextBlock2.Text = text;
    }

    private void UpdateQwenVersion()
    {
        QwenVersionTextBlock.Text = Shell.QwenVersionText;
    }

    private void UpdateSessionsCount()
    {
        TotalSessionsTextBlock.Text = Shell.TotalSessions.ToString();
    }

    private void UpdateMemoryStatus()
    {
        var available = Shell.MemoryAvailable;
        var brush = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources[Shell.MemoryAvailable ? "OkGreenBrush" : "TextTertiaryBrush"];
        MemoryStatusTextBlock.Text = Shell.MemoryStatusText;
        MemoryStatusTextBlock.Foreground = brush;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RootGrid.Loaded -= MainWindow_Loaded;
        await App.Services.InitializeAsync();
        await Shell.RefreshAsync();

        if (!App.Services.Settings.Settings.OnboardingCompleted)
        {
            await ShowOnboardingAsync();
        }
    }

    private async Task ShowOnboardingAsync()
    {
        var qwenText = new TextBlock
        {
            Text = App.Services.QwenInfo.Found
                ? $"Qwen Code detected: {App.Services.QwenInfo.Version}\n{App.Services.QwenInfo.ExecutablePath}"
                : "Qwen Code not found. Path to qwen.cmd can be set later in Settings.",
            TextWrapping = TextWrapping.Wrap,
            FontSize = 13,
            FontFamily = (FontFamily)Application.Current.Resources["FontBody"],
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextSecondaryBrush"]
        };

        var panel = new StackPanel { Spacing = 14, MinWidth = 440 };
        panel.Children.Add(new TextBlock
        {
            Text = "Add a projects folder or skip — projects can be added later via the 'Add' button.",
            TextWrapping = TextWrapping.Wrap,
            FontSize = 13,
            FontFamily = (FontFamily)Application.Current.Resources["FontBody"],
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextSecondaryBrush"]
        });
        panel.Children.Add(qwenText);

        var pickButton = new Button
        {
            Content = "Choose projects folder…",
            Style = (Style)Application.Current.Resources["TealButtonStyle"]
        };
        pickButton.Click += async (_, _) =>
        {
            var folder = await FolderPicker.PickAsync();
            if (folder is not null)
            {
                await App.Services.Settings.UpdateAsync(s => s.DefaultProjectsDirectory = folder);
                qwenText.Text += $"\nProjects folder: {folder}";
            }
        };
        panel.Children.Add(pickButton);

        var dialog = new ContentDialog
        {
            XamlRoot = RootGrid.XamlRoot,
            Title = "Qwen Code Manager",
            Content = panel,
            PrimaryButtonText = "Continue",
            CloseButtonText = "Skip",
            DefaultButton = ContentDialogButton.Primary,
            RequestedTheme = ElementTheme.Dark,
        };

        await dialog.ShowAsync();
        await App.Services.Settings.UpdateAsync(s => s.OnboardingCompleted = true);
    }
}