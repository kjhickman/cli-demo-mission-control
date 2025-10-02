using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;

namespace MissionControlCli.Commands;

public class RootCommandBuilder
{
    private readonly ServiceProvider _serviceProvider;

    public RootCommandBuilder(ServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public RootCommand CreateRootCommand()
    {
        var rootCommand = new RootCommand("Mission Control CLI - Manage spacecraft missions");

        // Add all commands
        var launchCommand = new LaunchCommand();
        rootCommand.Add(launchCommand.CreateCommand());

        var statusCommand = new StatusCommand(_serviceProvider);
        rootCommand.Add(statusCommand.CreateCommand());

        var abortCommand = new AbortCommand();
        rootCommand.Add(abortCommand.CreateCommand());

        return rootCommand;
    }
}