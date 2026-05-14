namespace PermissionPlatform.Core.Models;

public sealed class PermissionNode
{
    public string Id { get; init; } = string.Empty;

    public string? ParentId { get; init; }

    public string DisplayKey { get; init; } = string.Empty;

    public string Route { get; init; } = string.Empty;

    public string PermissionCode { get; init; } = string.Empty;

    public string IconGlyph { get; init; } = string.Empty;

    public PermissionNodeType NodeType { get; init; }

    public int SortOrder { get; init; }

    public bool IsVisible { get; set; }

    public List<PermissionNode> Children { get; init; } = [];
}
