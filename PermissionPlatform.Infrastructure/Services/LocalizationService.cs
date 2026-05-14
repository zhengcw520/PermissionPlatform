using Prism.Mvvm;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Infrastructure.Services;

public sealed class LocalizationService : BindableBase, ILocalizationService
{
    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> _resources;
    private string _currentCulture = "zh-CN";

    public static LocalizationService Instance { get; } = new();

    private LocalizationService()
    {
        AvailableLanguages =
        [
            new LanguageOption { CultureName = "zh-CN", DisplayName = "中文" },
            new LanguageOption { CultureName = "en-US", DisplayName = "English" }
        ];

        _resources = new Dictionary<string, IReadOnlyDictionary<string, string>>
        {
            ["zh-CN"] = BuildChinese(),
            ["en-US"] = BuildEnglish()
        };
    }

    public event EventHandler? LanguageChanged;

    public IReadOnlyList<LanguageOption> AvailableLanguages { get; }

    public string CurrentCulture
    {
        get => _currentCulture;
        private set => SetProperty(ref _currentCulture, value);
    }

    public string this[string key]
    {
        get
        {
            if (_resources.TryGetValue(CurrentCulture, out var cultureSet) && cultureSet.TryGetValue(key, out var value))
            {
                return value;
            }

            if (_resources["en-US"].TryGetValue(key, out var fallback))
            {
                return fallback;
            }

            return key;
        }
    }

    public void SetLanguage(string cultureName)
    {
        if (string.Equals(CurrentCulture, cultureName, StringComparison.OrdinalIgnoreCase) || !_resources.ContainsKey(cultureName))
        {
            return;
        }

        CurrentCulture = cultureName;
        RaisePropertyChanged("Item[]");
        RaisePropertyChanged(nameof(CurrentCulture));
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    private static IReadOnlyDictionary<string, string> BuildChinese()
    {
        return new Dictionary<string, string>
        {
            ["AppTitle"] = "项目权限管理平台",
            ["AppSubtitle"] = "按角色、项目与团队统一管理访问权限",
            ["ShellTitle"] = "菜单权限",
            ["ShellSubtitle"] = "Luna Chen / 超级管理员",
            ["Logout"] = "退出登录",
            ["Collapse"] = "收缩",
            ["Expand"] = "展开",
            ["TodaySummary"] = "今日权限快照",
            ["Overview"] = "总览",
            ["DashboardTitle"] = "权限驾驶舱",
            ["DashboardSubtitle"] = "从账号、角色、项目到审计日志，统一查看权限运行状态。",
            ["DashboardKpiUsers"] = "受控用户",
            ["DashboardKpiRoles"] = "角色模板",
            ["DashboardKpiProjects"] = "项目空间",
            ["DashboardKpiLogs"] = "今日日志",
            ["RecentActivity"] = "最近活动",
            ["QuickTips"] = "治理建议",
            ["NavDashboard"] = "驾驶舱",
            ["NavSystemManagement"] = "系统管理",
            ["NavProjectPermission"] = "项目权限",
            ["NavUserManagement"] = "用户管理",
            ["NavRoleManagement"] = "角色管理",
            ["NavMenuPermission"] = "菜单权限",
            ["NavDepartmentManagement"] = "部门管理",
            ["NavLogCenter"] = "日志中心",
            ["MenuPolicies"] = "菜单策略",
            ["MenuPermissionTitle"] = "菜单权限",
            ["MenuPermissionSubtitle"] = "统一定义菜单、目录和按钮权限点，让路由显示与接口权限口径保持一致。",
            ["NewMenu"] = "新增菜单",
            ["SearchMenuPlaceholder"] = "搜索 菜单名称",
            ["ColumnName"] = "菜单名称",
            ["ColumnParent"] = "上级",
            ["ColumnRoute"] = "路由地址",
            ["ColumnType"] = "类型",
            ["ColumnPermission"] = "权限",
            ["ColumnIcon"] = "图标",
            ["ColumnSort"] = "排序",
            ["ColumnVisible"] = "可见",
            ["ColumnAction"] = "操作",
            ["Edit"] = "编辑",
            ["Delete"] = "删除",
            ["ProjectPermissionTitle"] = "项目权限",
            ["ProjectPermissionSubtitle"] = "查看项目成员范围、发布权限和环境边界。",
            ["GrantAccess"] = "授权成员",
            ["ExportMatrix"] = "导出矩阵",
            ["SearchProjectPlaceholder"] = "搜索 项目 / 负责人",
            ["ColumnProject"] = "项目",
            ["ColumnOwner"] = "负责人",
            ["ColumnEnvironment"] = "环境",
            ["ColumnScope"] = "权限范围",
            ["ColumnMembers"] = "成员数",
            ["ColumnStatus"] = "状态",
            ["UserManagementTitle"] = "用户管理",
            ["UserManagementSubtitle"] = "集中管理账号、角色映射与项目归属。",
            ["CreateUser"] = "新增用户",
            ["SearchUserPlaceholder"] = "搜索 用户 / 邮箱 / 部门",
            ["ColumnUser"] = "用户",
            ["ColumnEmail"] = "邮箱",
            ["ColumnRole"] = "角色",
            ["ColumnDepartment"] = "部门",
            ["ColumnLastLogin"] = "最近登录",
            ["ColumnProjects"] = "项目数",
            ["RoleManagementTitle"] = "角色管理",
            ["RoleManagementSubtitle"] = "维护角色模板和覆盖范围，确保权限最小化。",
            ["CreateRole"] = "新增角色",
            ["ColumnDescription"] = "描述",
            ["ColumnScopeLabel"] = "范围",
            ["ColumnPermissionCount"] = "权限点",
            ["DepartmentManagementTitle"] = "部门管理",
            ["DepartmentManagementSubtitle"] = "建立部门树与负责人映射，便于同步授权策略。",
            ["CreateDepartment"] = "新增部门",
            ["ColumnLeader"] = "负责人",
            ["ColumnMembersLabel"] = "成员数",
            ["LogCenterTitle"] = "日志中心",
            ["LogCenterSubtitle"] = "审计登录、授权和配置变更，支撑追踪与回溯。",
            ["ExportLog"] = "导出日志",
            ["SearchLogPlaceholder"] = "搜索 模块 / 操作 / TraceId",
            ["ColumnTime"] = "时间",
            ["ColumnLevel"] = "级别",
            ["ColumnModule"] = "模块",
            ["ColumnOperator"] = "操作人",
            ["ColumnMessage"] = "日志内容",
            ["ColumnTraceId"] = "追踪号",
            ["Healthy"] = "健康",
            ["Watch"] = "关注",
            ["Active"] = "启用",
            ["Review"] = "审核中",
            ["Draft"] = "草稿",
            ["Online"] = "在线",
            ["Offline"] = "离线",
            ["Busy"] = "忙碌",
            ["Directory"] = "目录",
            ["Menu"] = "菜单",
            ["Action"] = "按钮",
            ["ActionCreateProject"] = "Create Project",
            ["ActionEditProject"] = "Edit Project",
            ["ActionDeleteProject"] = "Delete Project",
            ["ActionReleaseProject"] = "Release Project",
            ["ActionCreateUser"] = "Create User",
            ["ActionEditUser"] = "Edit User",
            ["ActionDeleteUser"] = "Delete User",
            ["ActionAssignRole"] = "Assign Role",
            ["ActionCreateRole"] = "Create Role",
            ["ActionEditRole"] = "Edit Role",
            ["ActionDeleteRole"] = "Delete Role",
            ["ActionCreateMenu"] = "Create Menu",
            ["ActionEditMenu"] = "Edit Menu",
            ["ActionDeleteMenu"] = "Delete Menu",
            ["ActionCreateDepartment"] = "Create Department",
            ["ActionEditDepartment"] = "Edit Department"
        };
    }

    private static IReadOnlyDictionary<string, string> BuildEnglish()
    {
        return new Dictionary<string, string>
        {
            ["AppTitle"] = "Project Permission Platform",
            ["AppSubtitle"] = "Access by role, project, and team",
            ["ShellTitle"] = "Menu Policies",
            ["ShellSubtitle"] = "Luna Chen / Super Admin",
            ["Logout"] = "Sign out",
            ["Collapse"] = "Collapse",
            ["Expand"] = "Expand",
            ["TodaySummary"] = "Today's access snapshot",
            ["Overview"] = "Overview",
            ["DashboardTitle"] = "Access Cockpit",
            ["DashboardSubtitle"] = "See accounts, roles, projects, and audit signals in one place.",
            ["DashboardKpiUsers"] = "Controlled Users",
            ["DashboardKpiRoles"] = "Role Templates",
            ["DashboardKpiProjects"] = "Project Spaces",
            ["DashboardKpiLogs"] = "Today's Logs",
            ["RecentActivity"] = "Recent activity",
            ["QuickTips"] = "Governance tips",
            ["NavDashboard"] = "Dashboard",
            ["NavSystemManagement"] = "System Management",
            ["NavProjectPermission"] = "Project Permission",
            ["NavUserManagement"] = "User Management",
            ["NavRoleManagement"] = "Role Management",
            ["NavMenuPermission"] = "Menu Permission",
            ["NavDepartmentManagement"] = "Department Management",
            ["NavLogCenter"] = "Log Center",
            ["MenuPolicies"] = "Menu Policies",
            ["MenuPermissionTitle"] = "Menu Permission",
            ["MenuPermissionSubtitle"] = "Align menus, directories, and button rights with route visibility and API policy.",
            ["NewMenu"] = "New Menu",
            ["SearchMenuPlaceholder"] = "Search menu name",
            ["ColumnName"] = "Name",
            ["ColumnParent"] = "Parent",
            ["ColumnRoute"] = "Route",
            ["ColumnType"] = "Type",
            ["ColumnPermission"] = "Permission",
            ["ColumnIcon"] = "Icon",
            ["ColumnSort"] = "Sort",
            ["ColumnVisible"] = "Visible",
            ["ColumnAction"] = "Action",
            ["Edit"] = "Edit",
            ["Delete"] = "Delete",
            ["ProjectPermissionTitle"] = "Project Permission",
            ["ProjectPermissionSubtitle"] = "Track project membership scope, release rights, and environment boundaries.",
            ["GrantAccess"] = "Grant Access",
            ["ExportMatrix"] = "Export Matrix",
            ["SearchProjectPlaceholder"] = "Search project / owner",
            ["ColumnProject"] = "Project",
            ["ColumnOwner"] = "Owner",
            ["ColumnEnvironment"] = "Environment",
            ["ColumnScope"] = "Scope",
            ["ColumnMembers"] = "Members",
            ["ColumnStatus"] = "Status",
            ["UserManagementTitle"] = "User Management",
            ["UserManagementSubtitle"] = "Manage accounts, role mapping, and project ownership.",
            ["CreateUser"] = "Create User",
            ["SearchUserPlaceholder"] = "Search user / email / department",
            ["ColumnUser"] = "User",
            ["ColumnEmail"] = "Email",
            ["ColumnRole"] = "Role",
            ["ColumnDepartment"] = "Department",
            ["ColumnLastLogin"] = "Last Login",
            ["ColumnProjects"] = "Projects",
            ["RoleManagementTitle"] = "Role Management",
            ["RoleManagementSubtitle"] = "Maintain role templates and scope to keep least privilege intact.",
            ["CreateRole"] = "Create Role",
            ["ColumnDescription"] = "Description",
            ["ColumnScopeLabel"] = "Scope",
            ["ColumnPermissionCount"] = "Permissions",
            ["DepartmentManagementTitle"] = "Department Management",
            ["DepartmentManagementSubtitle"] = "Map the org tree and ownership to support delegated policies.",
            ["CreateDepartment"] = "Create Department",
            ["ColumnLeader"] = "Leader",
            ["ColumnMembersLabel"] = "Members",
            ["LogCenterTitle"] = "Log Center",
            ["LogCenterSubtitle"] = "Audit sign-in, grants, and configuration changes for traceability.",
            ["ExportLog"] = "Export Logs",
            ["SearchLogPlaceholder"] = "Search module / action / TraceId",
            ["ColumnTime"] = "Time",
            ["ColumnLevel"] = "Level",
            ["ColumnModule"] = "Module",
            ["ColumnOperator"] = "Operator",
            ["ColumnMessage"] = "Message",
            ["ColumnTraceId"] = "Trace ID",
            ["Healthy"] = "Healthy",
            ["Watch"] = "Watch",
            ["Active"] = "Active",
            ["Review"] = "Review",
            ["Draft"] = "Draft",
            ["Online"] = "Online",
            ["Offline"] = "Offline",
            ["Busy"] = "Busy",
            ["Directory"] = "Directory",
            ["Menu"] = "Menu",
            ["Action"] = "Action",
            ["ActionCreateProject"] = "Create Project",
            ["ActionEditProject"] = "Edit Project",
            ["ActionDeleteProject"] = "Delete Project",
            ["ActionReleaseProject"] = "Release Project",
            ["ActionCreateUser"] = "Create User",
            ["ActionEditUser"] = "Edit User",
            ["ActionDeleteUser"] = "Delete User",
            ["ActionAssignRole"] = "Assign Role",
            ["ActionCreateRole"] = "Create Role",
            ["ActionEditRole"] = "Edit Role",
            ["ActionDeleteRole"] = "Delete Role",
            ["ActionCreateMenu"] = "Create Menu",
            ["ActionEditMenu"] = "Edit Menu",
            ["ActionDeleteMenu"] = "Delete Menu",
            ["ActionCreateDepartment"] = "Create Department",
            ["ActionEditDepartment"] = "Edit Department"
        };
    }
}
