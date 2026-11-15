using System.CommandLine;
using System.CommandLine.Invocation;
using Cli.Windows;

using Terminal.Gui.App;
namespace Cli.CommandActions;

public class AddFileToBackupCommand : AsynchronousCommandLineAction
{
    public override Task<int> InvokeAsync(ParseResult parseResult, CancellationToken cancellationToken = new CancellationToken())
    {
        Console.WriteLine("Invoked Add file command");
        return Task.FromResult(1);
    }
}
