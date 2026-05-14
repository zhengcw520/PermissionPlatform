namespace PermissionPlatform.Desktop.Models;

public sealed class MenuPermissionRow
{
    public string Name { get; init; } = string.Empty;

    public string ParentName { get; init; } = string.Empty;

    public string Route { get; init; } = string.Empty;

    public string TypeText { get; init; } = string.Empty;

    public string PermissionCode { get; init; } = string.Empty;

    public string IconGlyph { get; init; } = string.Empty;

    public int SortOrder { get; init; }

    public bool IsVisible { get; init; }
}
