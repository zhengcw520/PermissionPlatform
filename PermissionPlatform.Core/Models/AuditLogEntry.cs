namespace PermissionPlatform.Core.Models;

public sealed class AuditLogEntry
{
    public DateTime Timestamp { get; init; }

    public string Level { get; init; } = string.Empty;

    public string Module { get; init; } = string.Empty;

    public string Action { get; init; } = string.Empty;

    public string OperatorName { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public string TraceId { get; init; } = string.Empty;
}
