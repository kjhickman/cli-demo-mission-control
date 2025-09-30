using DotMake.CommandLine;

namespace MissionControlCli.Commands;

/// <summary>
/// Mission Control CLI - Manage spacecraft missions
/// </summary>
[CliCommand(Description = "Mission Control CLI - Manage spacecraft missions", ShortFormAutoGenerate = CliNameAutoGenerate.Options)]
public class RootCommand
{
    public void Run(CliContext context)
    {
        context.ShowHelp();
    }
}