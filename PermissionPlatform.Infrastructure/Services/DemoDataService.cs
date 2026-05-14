using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Infrastructure.Services;

public sealed class DemoDataService : IDemoDataService
{
    private readonly IReadOnlyList<PermissionNode> _permissionNodes;
    private readonly IReadOnlyList<ProjectPermissionRecord> _projectPermissions;
    private readonly IReadOnlyList<UserRecord> _users;
    private readonly IReadOnlyList<RoleRecord> _roles;
    private readonly IReadOnlyList<DepartmentRecord> _departments;

    public DemoDataService()
    {
        _permissionNodes = BuildPermissionTree();
        _projectPermissions = BuildProjectPermissions();
        _users = BuildUsers();
        _roles = BuildRoles();
        _departments = BuildDepartments();
    }

    public IReadOnlyList<PermissionNode> GetPermissionNodes() => _permissionNodes;

    public IReadOnlyList<ProjectPermissionRecord> GetProjectPermissions() => _projectPermissions;

    public IReadOnlyList<UserRecord> GetUsers() => _users;

    public IReadOnlyList<RoleRecord> GetRoles() => _roles;

    public IReadOnlyList<DepartmentRecord> GetDepartments() => _departments;

    private static IReadOnlyList<PermissionNode> BuildPermissionTree()
    {
        var dashboard = new PermissionNode
        {
            Id = "dashboard",
            DisplayKey = "NavDashboard",
            Route = PageRoutes.Dashboard,
            PermissionCode = PermissionCodes.DashboardView,
            IconGlyph = "\uE9D2",
            NodeType = PermissionNodeType.Menu,
            SortOrder = 1,
            IsVisible = true
        };

        var projectPermissions = new PermissionNode
        {
            Id = "project",
            ParentId = "system",
            DisplayKey = "NavProjectPermission",
            Route = PageRoutes.ProjectPermission,
            PermissionCode = PermissionCodes.ProjectView,
            IconGlyph = "\uE8EF",
            NodeType = PermissionNodeType.Menu,
            SortOrder = 1,
            IsVisible = true,
            Children =
            [
                CreateAction("project-create", "ActionCreateProject", PermissionCodes.ProjectCreate, 1),
                CreateAction("project-update", "ActionEditProject", PermissionCodes.ProjectUpdate, 2),
                CreateAction("project-delete", "ActionDeleteProject", PermissionCodes.ProjectDelete, 3),
                CreateAction("project-release", "ActionReleaseProject", PermissionCodes.ProjectRelease, 4)
            ]
        };

        var userManagement = new PermissionNode
        {
            Id = "user",
            ParentId = "system",
            DisplayKey = "NavUserManagement",
            Route = PageRoutes.UserManagement,
            PermissionCode = PermissionCodes.UserView,
            IconGlyph = "\uE77B",
            NodeType = PermissionNodeType.Menu,
            SortOrder = 2,
            IsVisible = true,
            Children =
            [
                CreateAction("user-create", "ActionCreateUser", PermissionCodes.UserCreate, 1),
                CreateAction("user-update", "ActionEditUser", PermissionCodes.UserUpdate, 2),
                CreateAction("user-delete", "ActionDeleteUser", PermissionCodes.UserDelete, 3),
                CreateAction("user-assign", "ActionAssignRole", PermissionCodes.UserAssign, 4)
            ]
        };

        var roleManagement = new PermissionNode
        {
            Id = "role",
            ParentId = "system",
            DisplayKey = "NavRoleManagement",
            Route = PageRoutes.RoleManagement,
            PermissionCode = PermissionCodes.RoleView,
            IconGlyph = "\uE902",
            NodeType = PermissionNodeType.Menu,
            SortOrder = 3,
            IsVisible = true,
            Children =
            [
                CreateAction("role-create", "ActionCreateRole", PermissionCodes.RoleCreate, 1),
                CreateAction("role-update", "ActionEditRole", PermissionCodes.RoleUpdate, 2),
                CreateAction("role-delete", "ActionDeleteRole", PermissionCodes.RoleDelete, 3)
            ]
        };

        var menuPermission = new PermissionNode
        {
            Id = "menu",
            ParentId = "system",
            DisplayKey = "NavMenuPermission",
            Route = PageRoutes.MenuPermission,
            PermissionCode = PermissionCodes.MenuView,
            IconGlyph = "\uE8FD",
            NodeType = PermissionNodeType.Menu,
            SortOrder = 4,
            IsVisible = true,
            Children =
            [
                CreateAction("menu-create", "ActionCreateMenu", PermissionCodes.MenuCreate, 1),
                CreateAction("menu-update", "ActionEditMenu", PermissionCodes.MenuUpdate, 2),
                CreateAction("menu-delete", "ActionDeleteMenu", PermissionCodes.MenuDelete, 3)
            ]
        };

        var departmentManagement = new PermissionNode
        {
            Id = "department",
            ParentId = "system",
            DisplayKey = "NavDepartmentManagement",
            Route = PageRoutes.DepartmentManagement,
            PermissionCode = PermissionCodes.DepartmentView,
            IconGlyph = "\uE821",
            NodeType = PermissionNodeType.Menu,
            SortOrder = 5,
            IsVisible = true,
            Children =
            [
                CreateAction("department-create", "ActionCreateDepartment", PermissionCodes.DepartmentCreate, 1),
                CreateAction("department-update", "ActionEditDepartment", PermissionCodes.DepartmentUpdate, 2)
            ]
        };

        var system = new PermissionNode
        {
            Id = "system",
            DisplayKey = "NavSystemManagement",
            Route = string.Empty,
            PermissionCode = string.Empty,
            IconGlyph = "\uE713",
            NodeType = PermissionNodeType.Directory,
            SortOrder = 2,
            IsVisible = true,
            Children =
            [
                projectPermissions,
                userManagement,
                roleManagement,
                menuPermission,
                departmentManagement
            ]
        };

        var logCenter = new PermissionNode
        {
            Id = "log",
            DisplayKey = "NavLogCenter",
            Route = PageRoutes.LogCenter,
            PermissionCode = PermissionCodes.LogView,
            IconGlyph = "\uE9D9",
            NodeType = PermissionNodeType.Menu,
            SortOrder = 3,
            IsVisible = true
        };

        return [dashboard, system, logCenter];
    }

    private static PermissionNode CreateAction(string id, string displayKey, string permissionCode, int sortOrder)
    {
        return new PermissionNode
        {
            Id = id,
            DisplayKey = displayKey,
            PermissionCode = permissionCode,
            IconGlyph = "\uF16C",
            NodeType = PermissionNodeType.Action,
            SortOrder = sortOrder,
            IsVisible = true
        };
    }

    private static IReadOnlyList<ProjectPermissionRecord> BuildProjectPermissions()
    {
        return
        [
            new ProjectPermissionRecord
            {
                ProjectName = "Alpha Fabric",
                Owner = "Luna Chen",
                Environment = "Production",
                Scope = "Read / Release",
                MemberCount = 12,
                Status = "Active",
                PermissionCode = PermissionCodes.ProjectRelease
            },
            new ProjectPermissionRecord
            {
                ProjectName = "Nebula CRM",
                Owner = "Mason Yu",
                Environment = "UAT",
                Scope = "Read / Write",
                MemberCount = 8,
                Status = "Review",
                PermissionCode = PermissionCodes.ProjectUpdate
            },
            new ProjectPermissionRecord
            {
                ProjectName = "Helix BI",
                Owner = "Chloe Xu",
                Environment = "Production",
                Scope = "Read Only",
                MemberCount = 16,
                Status = "Active",
                PermissionCode = PermissionCodes.ProjectView
            },
            new ProjectPermissionRecord
            {
                ProjectName = "Apollo MES",
                Owner = "Aria Sun",
                Environment = "Dev",
                Scope = "Full Access",
                MemberCount = 6,
                Status = "Draft",
                PermissionCode = PermissionCodes.ProjectCreate
            }
        ];
    }

    private static IReadOnlyList<UserRecord> BuildUsers()
    {
        return
        [
            new UserRecord
            {
                Name = "Luna Chen",
                Email = "luna.chen@example.com",
                Role = "Super Admin",
                Department = "Platform",
                Status = "Online",
                LastLogin = DateTime.Today.AddHours(-1),
                ProjectCount = 12
            },
            new UserRecord
            {
                Name = "Mason Yu",
                Email = "mason.yu@example.com",
                Role = "Project Admin",
                Department = "Delivery",
                Status = "Online",
                LastLogin = DateTime.Today.AddHours(-3),
                ProjectCount = 7
            },
            new UserRecord
            {
                Name = "Chloe Xu",
                Email = "chloe.xu@example.com",
                Role = "Auditor",
                Department = "Compliance",
                Status = "Offline",
                LastLogin = DateTime.Today.AddDays(-1),
                ProjectCount = 3
            },
            new UserRecord
            {
                Name = "Aria Sun",
                Email = "aria.sun@example.com",
                Role = "Developer",
                Department = "R&D",
                Status = "Busy",
                LastLogin = DateTime.Today.AddMinutes(-35),
                ProjectCount = 5
            }
        ];
    }

    private static IReadOnlyList<RoleRecord> BuildRoles()
    {
        return
        [
            new RoleRecord
            {
                Name = "Super Admin",
                Description = "Full tenant-level control across teams and projects.",
                UserCount = 2,
                PermissionCount = 22,
                Scope = "Tenant",
                ColorHex = "#12867A"
            },
            new RoleRecord
            {
                Name = "Project Admin",
                Description = "Manage project members, releases, and review gates.",
                UserCount = 8,
                PermissionCount = 14,
                Scope = "Project",
                ColorHex = "#2B7FFF"
            },
            new RoleRecord
            {
                Name = "Auditor",
                Description = "Read-only access for traceability and compliance review.",
                UserCount = 5,
                PermissionCount = 7,
                Scope = "Audit",
                ColorHex = "#F59E0B"
            }
        ];
    }

    private static IReadOnlyList<DepartmentRecord> BuildDepartments()
    {
        return
        [
            new DepartmentRecord
            {
                Name = "Platform",
                ParentName = "Headquarters",
                Leader = "Luna Chen",
                Members = 14,
                Status = "Healthy"
            },
            new DepartmentRecord
            {
                Name = "Delivery",
                ParentName = "Operations",
                Leader = "Mason Yu",
                Members = 22,
                Status = "Healthy"
            },
            new DepartmentRecord
            {
                Name = "Compliance",
                ParentName = "Risk",
                Leader = "Chloe Xu",
                Members = 6,
                Status = "Watch"
            },
            new DepartmentRecord
            {
                Name = "R&D",
                ParentName = "Engineering",
                Leader = "Aria Sun",
                Members = 31,
                Status = "Healthy"
            }
        ];
    }
}
