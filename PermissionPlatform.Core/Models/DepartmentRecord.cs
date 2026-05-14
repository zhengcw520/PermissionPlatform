namespace PermissionPlatform.Core.Models;

public sealed class DepartmentRecord
{
    public string Name { get; init; } = string.Empty;

    public string ParentName { get; init; } = string.Empty;

    public string Leader { get; init; } = string.Empty;

    public int Members { get; init; }

    public string Status { get; init; } = string.Empty;
}
