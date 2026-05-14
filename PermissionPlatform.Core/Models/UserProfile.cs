namespace PermissionPlatform.Core.Models;

public sealed class UserProfile
{
    public string DisplayName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;

    public string TeamName { get; init; } = string.Empty;

    public string Initials { get; init; } = string.Empty;

    public HashSet<string> Permissions { get; init; } = [];
}
