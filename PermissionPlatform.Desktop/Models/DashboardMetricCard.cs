namespace PermissionPlatform.Desktop.Models;

public sealed class DashboardMetricCard
{
    public string Label { get; init; } = string.Empty;

    public string Value { get; init; } = string.Empty;

    public string Delta { get; init; } = string.Empty;

    public string AccentHex { get; init; } = string.Empty;

    public string Caption { get; init; } = string.Empty;

    public string IconGlyph { get; init; } = string.Empty;
}
