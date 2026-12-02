using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace QwenCodeManager.App.Services;

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is true ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        value is Visibility.Visible;
}

public sealed class NullToFalseConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is string s ? !string.IsNullOrEmpty(s) : value is not null;

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotSupportedException();
}

/// <summary>Returns selected highlight brush when true, default card brush when false.</summary>
public sealed class SelectedBrushConverter : IValueConverter
{
    private static Brush? _selected;
    private static Brush? _default;

    private static Brush Selected => _selected ??= (Brush)Microsoft.UI.Xaml.Application.Current.Resources["SelectedBorderBrush"];
    private static Brush Default => _default ??= (Brush)Microsoft.UI.Xaml.Application.Current.Resources["BgCardBrush"];

    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is true ? Selected : Default;

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotSupportedException();
}
