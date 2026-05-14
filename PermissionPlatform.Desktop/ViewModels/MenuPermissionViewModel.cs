using System.Collections.ObjectModel;
using HandyControl.Controls;
using Prism.Commands;
using PermissionPlatform.Core.Constants;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;
using PermissionPlatform.Desktop.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class MenuPermissionViewModel : PageViewModelBase
{
    private readonly IReadOnlyList<MenuPermissionRow> _source;

    public MenuPermissionViewModel(
        ILocalizationService localizationService,
        IPermissionService permissionService,
        ILogService logService,
        IDemoDataService demoDataService)
        : base(localizationService, permissionService, logService)
    {
        _source = Flatten(demoDataService.GetPermissionNodes(), null, localizationService).ToList();
        Records = new ObservableCollection<MenuPermissionRow>(_source);
        CreateCommand = new DelegateCommand(() => Growl.SuccessGlobal("Menu creation dialog opened."));
    }

    public ObservableCollection<MenuPermissionRow> Records { get; }

    public DelegateCommand CreateCommand { get; }

    public bool CanCreate => HasPermission(PermissionCodes.MenuCreate);

    protected override void ApplyFilter()
    {
        ReplaceItems(Records, _source.Where(x =>
            string.IsNullOrWhiteSpace(SearchText) ||
            x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.PermissionCode.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
            x.Route.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
    }

    private static IEnumerable<MenuPermissionRow> Flatten(IEnumerable<PermissionNode> nodes, string? parentName, ILocalizationService localizationService)
    {
        foreach (var node in nodes.OrderBy(x => x.SortOrder))
        {
            var currentName = localizationService[node.DisplayKey];
            yield return new MenuPermissionRow
            {
                Name = currentName,
                ParentName = parentName ?? "Top",
                Route = node.Route,
                TypeText = node.NodeType switch
                {
                    PermissionNodeType.Directory => localizationService["Directory"],
                    PermissionNodeType.Action => localizationService["Action"],
                    _ => localizationService["Menu"]
                },
                PermissionCode = node.PermissionCode,
                IconGlyph = node.IconGlyph,
                SortOrder = node.SortOrder,
                IsVisible = node.IsVisible
            };

            foreach (var child in Flatten(node.Children, currentName, localizationService))
            {
                yield return child;
            }
        }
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
