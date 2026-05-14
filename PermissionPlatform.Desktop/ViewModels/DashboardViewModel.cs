using System.Collections.ObjectModel;
using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Desktop.Models;

namespace PermissionPlatform.Desktop.ViewModels;

public sealed class DashboardViewModel : PageViewModelBase
{
    public DashboardViewModel(
        ILocalizationService localizationService,
        IPermissionService permissionService,
        ILogService logService,
        IDemoDataService demoDataService)
        : base(localizationService, permissionService, logService)
    {
        Metrics =
        [
            new DashboardMetricCard { Label = localizationService["DashboardKpiUsers"], Value = "248", Delta = "+12", Caption = "weekly growth", AccentHex = "#179687", IconGlyph = "\uE716" },
            new DashboardMetricCard { Label = localizationService["DashboardKpiRoles"], Value = "18", Delta = "3", Caption = "pending review", AccentHex = "#3478F6", IconGlyph = "\uE902" },
            new DashboardMetricCard { Label = localizationService["DashboardKpiProjects"], Value = demoDataService.GetProjectPermissions().Count.ToString(), Delta = "1", Caption = "high-risk release", AccentHex = "#D08700", IconGlyph = "\uE7C3" },
            new DashboardMetricCard { Label = localizationService["DashboardKpiLogs"], Value = logService.GetEntries().Count.ToString(), Delta = "2", Caption = "active alerts", AccentHex = "#D14343", IconGlyph = "\uE7BA" }
        ];

        RecentLogs = new ObservableCollection<string>(
            logService.GetEntries().Take(4).Select(x => $"{x.Timestamp:HH:mm}  {x.Module}  {x.Message}"));

        Tips =
        [
            "Review project release permissions before the next deployment window.",
            "Audit dormant accounts inactive for more than 30 days.",
            "Sync department ownership after the latest org change."
        ];

        HighlightItems =
        [
            "12 role changes completed today",
            "4 projects are currently under delegated control",
            "98.3% menu routes aligned with permission policy"
        ];
    }

    public IReadOnlyList<DashboardMetricCard> Metrics { get; }

    public ObservableCollection<string> RecentLogs { get; }

    public IReadOnlyList<string> Tips { get; }

    public IReadOnlyList<string> HighlightItems { get; }

    protected override void ApplyFilter()
    {
    }
}
