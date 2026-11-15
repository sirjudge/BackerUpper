#nullable disable
using Microsoft.EntityFrameworkCore;

namespace Features.Files;

[PrimaryKey(nameof(BackUpId))]
public class BackupFile
{
    public required Guid BackUpId { get; init; }
    public required string FileName { get; set; }
    public required string FilePath { get; set; }
    public required DateTime LastModified { get; set; }
    public required DateTime DateAdded { get; init; }
    public required string FileHash {get; set; }
    public required bool IsDirectory {get; set; }
}

[PrimaryKey(nameof(BackUpAuditId))]
public class BackUpAudit(bool success)
{
    public required int BackUpAuditId { get; init; }
    public required DateTime BackUpTime { get; init; } = DateTime.Now;
    public required bool Success { get; set; } = success;
}
