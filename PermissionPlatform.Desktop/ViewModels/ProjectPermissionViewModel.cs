using System.Collections.ObjectModel;
using HandyControl.Controls;
using Prism.Commands;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class ProjectPermissionViewModel : PageViewModelBase
{
    private readonly IReadOnlyList<ProjectPermissionRecord> _source;

    public ProjectPermissionViewModel(
        ILocalizationService localizationService,
        IPermissionService permissionService,
        ILogService logService,
        IDemoDataService demoDataService)
        : base(localizationService, permissionService, logService)
    {
        _source = demoDataService.GetProjectPermissions();
        Records = new ObservableCollection<ProjectPermissionRecord>(_source);
        GrantAccessCommand = new DelegateCommand(() => Notify("Permission", "GrantAccess", "Opened grant access flow."));
        ExportCommand = new DelegateCommand(() => Notify("Permission", "ExportMatrix", "Exported project permission matrix."));
    }

    public ObservableCollection<ProjectPermissionRecord> Records { get; }

    public DelegateCommand GrantAccessCommand { get; }

    public DelegateCommand ExportCommand { get; }

    public bool CanCreateProject => HasPermission(PermissionCodes.ProjectCreate);

    public bool CanReleaseProject => HasPermission(PermissionCodes.ProjectRelease);

    protected override void ApplyFilter()
    {
        ReplaceItems(Records, _source.Where(x =>
            string.IsNullOrWhiteSpace(SearchText) ||
            x.ProjectName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.Owner.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
    }

    private void Notify(string module, string action, string message)
    {
        LogService.Add(new AuditLogEntry
        {
            Timestamp = DateTime.Now,
            Level = "Success",
            Module = module,
            Action = action,
            OperatorName = PermissionService.CurrentUser.DisplayName,
            Message = message,
            TraceId = $"TRC-{Guid.NewGuid():N}"[..12].ToUpperInvariant()
        });

        Growl.SuccessGlobal(message);
    }

    private static void ReplaceItems<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (var item in items)
        {
            target.Add(item);
        }
    }
}
