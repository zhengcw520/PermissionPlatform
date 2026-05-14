using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Infrastructure.Services;

public sealed class PermissionService : IPermissionService
{
    private readonly IReadOnlyList<PermissionNode> _permissionTree;

    public PermissionService(IDemoDataService demoDataService)
    {
        _permissionTree = demoDataService.GetPermissionNodes();
        CurrentUser = new UserProfile
        {
            DisplayName = "Luna Chen",
            Email = "luna.chen@example.com",
            RoleName = "Super Admin",
            TeamName = "Platform",
            Initials = "L",
            Permissions =
            [
                PermissionCodes.DashboardView,
                PermissionCodes.ProjectView,
                PermissionCodes.ProjectCreate,
                PermissionCodes.ProjectUpdate,
                PermissionCodes.ProjectDelete,
                PermissionCodes.ProjectRelease,
                PermissionCodes.UserView,
                PermissionCodes.UserCreate,
                PermissionCodes.UserUpdate,
                PermissionCodes.UserDelete,
                PermissionCodes.UserAssign,
                PermissionCodes.RoleView,
                PermissionCodes.RoleCreate,
                PermissionCodes.RoleUpdate,
                PermissionCodes.RoleDelete,
                PermissionCodes.MenuView,
                PermissionCodes.MenuCreate,
                PermissionCodes.MenuUpdate,
                PermissionCodes.MenuDelete,
                PermissionCodes.DepartmentView,
                PermissionCodes.DepartmentCreate,
                PermissionCodes.DepartmentUpdate,
                PermissionCodes.LogView,
                PermissionCodes.LogExport
            ]
        };
    }

    public UserProfile CurrentUser { get; }

    public IReadOnlyList<PermissionNode> GetPermissionTree() => _permissionTree;

    public bool HasPermission(string permissionCode)
    {
        return string.IsNullOrWhiteSpace(permissionCode) || CurrentUser.Permissions.Contains(permissionCode);
    }
}
