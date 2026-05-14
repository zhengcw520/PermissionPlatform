using PermissionPlatform.Core.Contracts;
using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Infrastructure.Services;

public sealed class LogService : ILogService
{
    private readonly List<AuditLogEntry> _entries;

    public LogService()
    {
        _entries =
        [
            Create("Info", "Authentication", "Login", "Luna Chen", "User signed in with tenant-level scope.", -5),
            Create("Success", "Permission", "GrantAccess", "Mason Yu", "Updated release rights for Alpha Fabric.", -23),
            Create("Warning", "Department", "Sync", "System", "Department mapping has 2 pending owners.", -41),
            Create("Info", "Navigation", "OpenPage", "Luna Chen", "Opened menu permission governance page.", -60),
            Create("Error", "Audit", "Export", "Chloe Xu", "Log export retry required because of stale filter.", -95)
        ];
    }

    public event EventHandler<AuditLogEntry>? EntryAdded;

    public IReadOnlyList<AuditLogEntry> GetEntries() => _entries;

    public void Add(AuditLogEntry entry)
    {
        _entries.Insert(0, entry);
        EntryAdded?.Invoke(this, entry);
    }

    private static AuditLogEntry Create(string level, string module, string action, string operatorName, string message, int minutesOffset)
    {
        return new AuditLogEntry
        {
            Timestamp = DateTime.Now.AddMinutes(minutesOffset),
            Level = level,
            Module = module,
            Action = action,
            OperatorName = operatorName,
            Message = message,
            TraceId = $"TRC-{Guid.NewGuid():N}"[..12].ToUpperInvariant()
        };
    }
}
