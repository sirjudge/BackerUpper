using System.CommandLine;
using Microsoft.Extensions.Configuration;
using Terminal.Gui.Configuration;

namespace Cli;

internal static class Program
{
    private static void Main(string[] args)
    {
        //TODO: need to come back and figure this out it changed between versions
        // Terminal.Gui.Configuration.ApplicationSettings.b
        // configurationManager.RuntimeConfig = """{ "Theme": "Amber Phosphor" }""";
        // //TODO: Should re-evaluate this because we probably don't actually
        // //need all of them but since this is an offline TUI app it's probably fine?
        // configurationManager.Enable(ConfigLocations.All);

        var rootCommand = BuildRootCommand();
        var parseResult = rootCommand.Parse(args);
        foreach (var error in parseResult.Errors)
        {
            Console.Error.WriteLine($"Error during parsing:{error.Message}");
        }

        parseResult.Invoke();
    }

    private static RootCommand BuildRootCommand()
    {
        RootCommand rootCommand = new("CLI and TUI file and directory back up tool");
        rootCommand.Subcommands.Add(CommandFlags.BackupActionCommand);
        rootCommand.Subcommands.Add(CommandFlags.TuiCommand);
        rootCommand.Subcommands.Add(CommandFlags.BackupPathCommand);
        return rootCommand;
    }
}
