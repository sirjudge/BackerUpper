using System.ComponentModel.DataAnnotations;

namespace Features.Files;

public enum Action
{
    Backup = 1,
    Restore = 2,
}

public class CopyOptions
{
    public CopyOptions(){
        CopyOptionsId = Guid.NewGuid();
    }

    [Key]
    public required Guid CopyOptionsId { get; init; }
    public bool Overwrite { get; init; } = true;
    public bool Recursive { get; init; } = true;
    public bool CreateParentDirectory { get; init; } = true;
    public string OutputPath { get; set; }
    public required Action Action { get; init; }
}
