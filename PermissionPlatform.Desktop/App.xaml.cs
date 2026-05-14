using System.Windows;
using Prism.DryIoc;
using Prism.Ioc;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Desktop.Views;
using PermissionPlatform.Infrastructure.Services;

namespace PermissionPlatform.Desktop;

public partial class App : PrismApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<ShellWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<ILocalizationService>(() => LocalizationService.Instance);
        containerRegistry.RegisterSingleton<IDemoDataService, DemoDataService>();
        containerRegistry.RegisterSingleton<IPermissionService, PermissionService>();
        containerRegistry.RegisterSingleton<ILogService, LogService>();

        containerRegistry.RegisterForNavigation<DashboardView>(PageRoutes.Dashboard);
        containerRegistry.RegisterForNavigation<ProjectPermissionView>(PageRoutes.ProjectPermission);
        containerRegistry.RegisterForNavigation<UserManagementView>(PageRoutes.UserManagement);
        containerRegistry.RegisterForNavigation<RoleManagementView>(PageRoutes.RoleManagement);
        containerRegistry.RegisterForNavigation<MenuPermissionView>(PageRoutes.MenuPermission);
        containerRegistry.RegisterForNavigation<DepartmentManagementView>(PageRoutes.DepartmentManagement);
        containerRegistry.RegisterForNavigation<LogCenterView>(PageRoutes.LogCenter);
    }
}
