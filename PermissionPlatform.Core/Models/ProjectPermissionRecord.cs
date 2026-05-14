namespace PermissionPlatform.Core.Models;

public sealed class ProjectPermissionRecord
{
    public string ProjectName { get; init; } = string.Empty;

    public string Owner { get; init; } = string.Empty;

    public string Environment { get; init; } = string.Empty;

    public string Scope { get; init; } = string.Empty;

    public int MemberCount { get; init; }

    public string Status { get; init; } = string.Empty;

    public string PermissionCode { get; init; } = string.Empty;
}
