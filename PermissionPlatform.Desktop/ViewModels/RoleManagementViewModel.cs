using System.Collections.ObjectModel;
using HandyControl.Controls;
using Prism.Commands;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class RoleManagementViewModel : PageViewModelBase
{
    private readonly IReadOnlyList<RoleRecord> _source;

    public RoleManagementViewModel(
        ILocalizationService localizationService,
        IPermissionService permissionService,
        ILogService logService,
        IDemoDataService demoDataService)
        : base(localizationService, permissionService, logService)
    {
        _source = demoDataService.GetRoles();
        Records = new ObservableCollection<RoleRecord>(_source);
        CreateCommand = new DelegateCommand(() => ShowInfo("Role template wizard opened."));
    }

    public ObservableCollection<RoleRecord> Records { get; }

    public DelegateCommand CreateCommand { get; }

    public bool CanCreate => HasPermission(PermissionCodes.RoleCreate);

    protected override void ApplyFilter()
    {
        ReplaceItems(Records, _source.Where(x =>
            string.IsNullOrWhiteSpace(SearchText) ||
            x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
    }

    private void ShowInfo(string message)
    {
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
