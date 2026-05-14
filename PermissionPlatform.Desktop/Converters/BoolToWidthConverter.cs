using System;
using System.Globalization;
using System.Windows.Data;

namespace PermissionPlatform.Desktop.Converters;

public sealed class BoolToWidthConverter : IValueConverter
{
    public double ExpandedWidth { get; set; } = 180;

    public double CollapsedWidth { get; set; } = 122;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is true ? CollapsedWidth : ExpandedWidth;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
