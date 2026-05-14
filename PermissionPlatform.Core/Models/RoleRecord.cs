namespace PermissionPlatform.Core.Models;

public sealed class RoleRecord
{
    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public int UserCount { get; init; }

    public int PermissionCount { get; init; }

    public string Scope { get; init; } = string.Empty;

    public string ColorHex { get; init; } = string.Empty;
}
