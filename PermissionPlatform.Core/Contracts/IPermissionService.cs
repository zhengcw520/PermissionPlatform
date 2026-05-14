using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Core.Contracts;

public interface IPermissionService
{
    UserProfile CurrentUser { get; }

    IReadOnlyList<PermissionNode> GetPermissionTree();

    bool HasPermission(string permissionCode);
}
