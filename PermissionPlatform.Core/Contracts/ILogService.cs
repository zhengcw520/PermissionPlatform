using PermissionPlatform.Core.Models;

namespace PermissionPlatform.Core.Contracts;

public interface ILogService
{
    event EventHandler<AuditLogEntry>? EntryAdded;

    IReadOnlyList<AuditLogEntry> GetEntries();

    void Add(AuditLogEntry entry);
}
