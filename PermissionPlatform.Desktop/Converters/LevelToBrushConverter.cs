using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PermissionPlatform.Desktop.Converters;

public sealed class LevelToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() switch
        {
            "Success" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#12867A")),
            "Warning" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D08700")),
            "Error" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D14343")),
            _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#5E6B82"))
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
