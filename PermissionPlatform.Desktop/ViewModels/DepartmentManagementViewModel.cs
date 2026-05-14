using System.Collections.ObjectModel;
using HandyControl.Controls;
using Prism.Commands;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class DepartmentManagementViewModel : PageViewModelBase
{
    private readonly IReadOnlyList<DepartmentRecord> _source;

    public DepartmentManagementViewModel(
        ILocalizationService localizationService,
        IPermissionService permissionService,
        ILogService logService,
        IDemoDataService demoDataService)
        : base(localizationService, permissionService, logService)
    {
        _source = demoDataService.GetDepartments();
        Records = new ObservableCollection<DepartmentRecord>(_source);
        CreateCommand = new DelegateCommand(() => Growl.SuccessGlobal("Department creation form opened."));
    }

    public ObservableCollection<DepartmentRecord> Records { get; }

    public DelegateCommand CreateCommand { get; }

    public bool CanCreate => HasPermission(PermissionCodes.DepartmentCreate);

    protected override void ApplyFilter()
    {
        ReplaceItems(Records, _source.Where(x =>
            string.IsNullOrWhiteSpace(SearchText) ||
            x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.ParentName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.Leader.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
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
