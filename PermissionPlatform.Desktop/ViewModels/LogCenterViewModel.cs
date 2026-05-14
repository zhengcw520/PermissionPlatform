using System.Collections.ObjectModel;
using HandyControl.Controls;
using Prism.Commands;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class LogCenterViewModel : PageViewModelBase
{
    private readonly IReadOnlyList<AuditLogEntry> _source;

    public LogCenterViewModel(
        ILocalizationService localizationService,
        IPermissionService permissionService,
        ILogService logService)
        : base(localizationService, permissionService, logService)
    {
        _source = logService.GetEntries();
        Records = new ObservableCollection<AuditLogEntry>(_source.OrderByDescending(x => x.Timestamp));
        ExportCommand = new DelegateCommand(() => Growl.SuccessGlobal("Audit logs exported to local package."));

        logService.EntryAdded += (_, _) => ApplyFilter();
    }

    public ObservableCollection<AuditLogEntry> Records { get; }

    public DelegateCommand ExportCommand { get; }

    public bool CanExport => HasPermission(PermissionCodes.LogExport);

    protected override void ApplyFilter()
    {
        ReplaceItems(Records, _source
            .OrderByDescending(x => x.Timestamp)
            .Where(x =>
                string.IsNullOrWhiteSpace(SearchText) ||
                x.Module.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                x.Action.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                x.TraceId.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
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
