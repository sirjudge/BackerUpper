using System.CommandLine;
using System.CommandLine.Invocation;
using Features.Files;

namespace Cli.CommandActions;

public class BackupCommand : AsynchronousCommandLineAction
{
    public override Task<int> InvokeAsync(ParseResult parseResult, CancellationToken cancellationToken = new CancellationToken())
    {

        var copyOptions = new CopyOptions(){
            CopyOptionsId  = Guid.NewGuid(),
            Overwrite  = true,
            Recursive  = true,
            CreateParentDirectory  = true,
            Action  = Features.Files.Action.Backup,
            OutputPath = "/home/nico/solutions/dotfiles/testFolder"
        };
        var fileDb = new BackupFileDbHandler();
        var fileAgent = new FileAgent();
        var result = fileAgent.Run(copyOptions, fileDb.GetBackupFiles());
        return Task.FromResult(result);
    }
}
