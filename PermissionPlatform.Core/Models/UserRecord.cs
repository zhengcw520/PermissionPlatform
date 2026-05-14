namespace PermissionPlatform.Core.Models;

public sealed class UserRecord
{
    public string Name { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public string Department { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public DateTime LastLogin { get; init; }

    public int ProjectCount { get; init; }
}
