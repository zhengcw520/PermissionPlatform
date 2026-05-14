using System;
using System.Globalization;
using System.Windows.Data;
using PermissionPlatform.Core.Models;
using PermissionPlatform.Infrastructure.Services;

namespace PermissionPlatform.Desktop.Converters;

public sealed class PermissionNodeTypeToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            PermissionNodeType.Directory => LocalizationService.Instance["Directory"],
            PermissionNodeType.Action => LocalizationService.Instance["Action"],
            _ => LocalizationService.Instance["Menu"]
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
