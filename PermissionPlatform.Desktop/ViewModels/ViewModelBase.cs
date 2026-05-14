using Prism.Mvvm;
using PermissionPlatform.Core.Contracts;

namespace PermissionPlatform.Desktop.ViewModels;

public abstract class ViewModelBase : BindableBase
{
    protected ViewModelBase(ILocalizationService localizationService)
    {
        LocalizationService = localizationService;
    }

    protected ILocalizationService LocalizationService { get; }
}
