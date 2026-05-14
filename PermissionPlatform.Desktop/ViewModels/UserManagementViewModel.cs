using System.Collections.ObjectModel;
using HandyControl.Controls;
using Prism.Commands;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class UserManagementViewModel : PageViewModelBase
{
    private readonly IReadOnlyList<UserRecord> _source;

    public UserManagementViewModel(
        ILocalizationService localizationService,
        IPermissionService permissionService,
        ILogService logService,
        IDemoDataService demoDataService)
        : base(localizationService, permissionService, logService)
    {
        _source = demoDataService.GetUsers();
        Records = new ObservableCollection<UserRecord>(_source);
        CreateCommand = new DelegateCommand(() => Execute("CreateUser", "Opened create user drawer."));
    }

    public ObservableCollection<UserRecord> Records { get; }

    public DelegateCommand CreateCommand { get; }

    public bool CanCreate => HasPermission(PermissionCodes.UserCreate);

    public bool CanAssign => HasPermission(PermissionCodes.UserAssign);

    protected override void ApplyFilter()
    {
        ReplaceItems(Records, _source.Where(x =>
            string.IsNullOrWhiteSpace(SearchText) ||
            x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.Department.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
    }

    public void Execute(string action, string message)
    {
        LogService.Add(new AuditLogEntry
        {
            Timestamp = DateTime.Now,
            Level = "Info",
            Module = "User",
            Action = action,
            OperatorName = PermissionService.CurrentUser.DisplayName,
            Message = message,
            TraceId = $"TRC-{Guid.NewGuid():N}"[..12].ToUpperInvariant()
        });

        Growl.InfoGlobal(message);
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
