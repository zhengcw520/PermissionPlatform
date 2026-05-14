using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Core.Contracts;

public interface IDemoDataService
{
    IReadOnlyList<PermissionNode> GetPermissionNodes();

    IReadOnlyList<ProjectPermissionRecord> GetProjectPermissions();

    IReadOnlyList<UserRecord> GetUsers();

    IReadOnlyList<RoleRecord> GetRoles();

    IReadOnlyList<DepartmentRecord> GetDepartments();
}
