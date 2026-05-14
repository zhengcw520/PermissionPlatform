using System.Collections.ObjectModel;
using Prism.Commands;
using Prism.Mvvm;

namespace PermissionPlatform.Desktop.Models;

public sealed class NavItemModel : BindableBase
{
    private string _displayText = string.Empty;
    private bool _isExpanded;
    private bool _isSelected;

    public string DisplayKey { get; init; } = string.Empty;

    public string Route { get; init; } = string.Empty;

    public string PermissionCode { get; init; } = string.Empty;

    public string IconGlyph { get; init; } = string.Empty;

    public bool IsDirectory { get; init; }

    public ObservableCollection<NavItemModel> Children { get; init; } = [];

    public string DisplayText
    {
        get => _displayText;
        set => SetProperty(ref _displayText, value);
    }

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}
