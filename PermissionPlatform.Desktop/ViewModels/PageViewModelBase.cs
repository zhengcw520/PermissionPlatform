using PermissionPlatform.Core.Contracts;

namespace PermissionPlatform.Desktop.ViewModels;

public abstract class PageViewModelBase : ViewModelBase
{
    private string _searchText = string.Empty;

    protected PageViewModelBase(ILocalizationService localizationService, IPermissionService permissionService, ILogService logService)
        : base(localizationService)
    {
        PermissionService = permissionService;
        LogService = logService;
    }

    protected IPermissionService PermissionService { get; }

    protected ILogService LogService { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilter();
            }
        }
    }

    protected abstract void ApplyFilter();

    protected bool HasPermission(string permissionCode) => PermissionService.HasPermission(permissionCode);
}
