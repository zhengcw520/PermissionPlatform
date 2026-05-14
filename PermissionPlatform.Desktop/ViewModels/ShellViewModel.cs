using System.Collections.ObjectModel;
using System.Linq;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation.Regions;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;
using PermissionPlatform.Desktop.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class ShellWindowViewModel : BindableBase
{
    private readonly IRegionManager _regionManager;
    private readonly IPermissionService _permissionService;
    private readonly ILocalizationService _localizationService;
    private bool _isSidebarCollapsed;
    private string _selectedLanguage = "zh-CN";
    private string _currentPageKey = "NavDashboard";
    private string _currentPageTitle = string.Empty;
    private string _currentPageSubtitle = string.Empty;

    public ShellWindowViewModel(
        IRegionManager regionManager,
        IPermissionService permissionService,
        ILocalizationService localizationService,
        ILogService logService)
    {
        _regionManager = regionManager;
        _permissionService = permissionService;
        _localizationService = localizationService;
        SelectedLanguage = localizationService.CurrentCulture;

        LanguageOptions = new ObservableCollection<LanguageOption>(localizationService.AvailableLanguages);
        NavigationItems = new ObservableCollection<NavItemModel>(BuildNavItems(permissionService.GetPermissionTree()));
        NavigateCommand = new DelegateCommand<NavItemModel?>(Navigate);

        ToggleSidebarCommand = new DelegateCommand(() => IsSidebarCollapsed = !IsSidebarCollapsed);
        LogoutCommand = new DelegateCommand(() => Growl.InfoGlobal(localizationService["Logout"]));

        localizationService.LanguageChanged += (_, _) =>
        {
            RefreshNavigationTexts(NavigationItems);
            CurrentPageTitle = _localizationService[_currentPageKey];
            CurrentPageSubtitle = $"{CurrentUser.DisplayName} / {CurrentUser.RoleName}";
        };

        logService.Add(new AuditLogEntry
        {
            Timestamp = DateTime.Now,
            Level = "Info",
            Module = "Shell",
            Action = "Initialize",
            OperatorName = permissionService.CurrentUser.DisplayName,
            Message = "Permission platform shell initialized.",
            TraceId = $"TRC-{Guid.NewGuid():N}"[..12].ToUpperInvariant()
        });

        var firstLeaf = NavigationItems
            .SelectMany(Flatten)
            .FirstOrDefault(item => !item.IsDirectory && !string.IsNullOrWhiteSpace(item.Route));

        if (firstLeaf is not null)
        {
            Navigate(firstLeaf);
        }
    }

    public ObservableCollection<NavItemModel> NavigationItems { get; }

    public ObservableCollection<LanguageOption> LanguageOptions { get; }

    public UserProfile CurrentUser => _permissionService.CurrentUser;

    public DelegateCommand ToggleSidebarCommand { get; }

    public DelegateCommand LogoutCommand { get; }

    public DelegateCommand<NavItemModel?> NavigateCommand { get; }

    public bool IsSidebarCollapsed
    {
        get => _isSidebarCollapsed;
        set => SetProperty(ref _isSidebarCollapsed, value);
    }

    public string SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (SetProperty(ref _selectedLanguage, value))
            {
                _localizationService.SetLanguage(value);
            }
        }
    }

    public string CurrentPageTitle
    {
        get => _currentPageTitle;
        private set => SetProperty(ref _currentPageTitle, value);
    }

    public string CurrentPageSubtitle
    {
        get => _currentPageSubtitle;
        private set => SetProperty(ref _currentPageSubtitle, value);
    }

    private IReadOnlyList<NavItemModel> BuildNavItems(IReadOnlyList<PermissionNode> nodes)
    {
        return nodes
            .Where(CanDisplay)
            .OrderBy(x => x.SortOrder)
            .Select(node => new NavItemModel
            {
                DisplayKey = node.DisplayKey,
                Route = node.Route,
                PermissionCode = node.PermissionCode,
                IconGlyph = node.IconGlyph,
                IsDirectory = node.NodeType == PermissionNodeType.Directory,
                DisplayText = _localizationService[node.DisplayKey],
                Children = new ObservableCollection<NavItemModel>(
                    node.Children
                        .Where(CanDisplay)
                        .OrderBy(x => x.SortOrder)
                        .Select(child => new NavItemModel
                        {
                            DisplayKey = child.DisplayKey,
                            Route = child.Route,
                            PermissionCode = child.PermissionCode,
                            IconGlyph = child.IconGlyph,
                            IsDirectory = child.NodeType == PermissionNodeType.Directory,
                            DisplayText = _localizationService[child.DisplayKey]
                        }))
            })
            .ToList();
    }

    private bool CanDisplay(PermissionNode node)
    {
        if (!node.IsVisible)
        {
            return false;
        }

        if (node.NodeType == PermissionNodeType.Directory)
        {
            return node.Children.Any(CanDisplay);
        }

        return _permissionService.HasPermission(node.PermissionCode);
    }

    private IEnumerable<NavItemModel> Flatten(NavItemModel root)
    {
        yield return root;

        foreach (var child in root.Children.SelectMany(Flatten))
        {
            yield return child;
        }
    }

    private void Navigate(NavItemModel? item)
    {
        if (item is null)
        {
            return;
        }

        if (item.IsDirectory)
        {
            item.IsExpanded = !item.IsExpanded;
            return;
        }

        foreach (var entry in NavigationItems.SelectMany(Flatten))
        {
            entry.IsSelected = false;
        }

        item.IsSelected = true;

        var parent = NavigationItems.FirstOrDefault(x => x.Children.Contains(item));
        if (parent is not null)
        {
            parent.IsExpanded = true;
        }

        _currentPageKey = item.DisplayKey;
        CurrentPageTitle = _localizationService[item.DisplayKey];
        CurrentPageSubtitle = $"{CurrentUser.DisplayName} / {CurrentUser.RoleName}";
        _regionManager.RequestNavigate(RegionNames.MainContentRegion, item.Route);
    }

    private void RefreshNavigationTexts(IEnumerable<NavItemModel> items)
    {
        foreach (var item in items)
        {
            item.DisplayText = _localizationService[item.DisplayKey];
            RefreshNavigationTexts(item.Children);
        }
    }
}
