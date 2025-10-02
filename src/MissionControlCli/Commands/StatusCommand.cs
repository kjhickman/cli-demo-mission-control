using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using MissionControlCli.Services;

namespace MissionControlCli.Commands;

public class StatusCommand : ICommand
{
    private readonly ServiceProvider _serviceProvider;

    public StatusCommand(ServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Command CreateCommand()
    {
        var command = new Command("status", "Check status of various systems");

        // Status command without subcommand should show help
        command.SetAction(parseResult =>
        {
            Console.WriteLine("Please specify a subcommand: systems or crew");
            Console.WriteLine("Use --help to see available options");
            return 0;
        });

        // Add subcommands
        var systemsCommand = CreateSystemsCommand();
        command.Subcommands.Add(systemsCommand);

        var crewCommand = CreateCrewCommand();
        command.Subcommands.Add(crewCommand);

        return command;
    }

    private Command CreateSystemsCommand()
    {
        var systemArg = new Argument<string>("system")
        {
            Description = "System to check (engines/life-support/comms)"
        };

        var verboseOption = new Option<bool>("--verbose")
        {
            Description = "Show detailed information",
            DefaultValueFactory = _ => false
        };
        verboseOption.Aliases.Add("-v");

        var command = new Command("systems", "Check spacecraft systems");
        command.Arguments.Add(systemArg);
        command.Options.Add(verboseOption);

        command.SetAction(async parseResult =>
        {
            var system = parseResult.GetValue(systemArg);
            var verbose = parseResult.GetValue(verboseOption);

            var telemetry = _serviceProvider.GetRequiredService<ITelemetryService>();
            Console.WriteLine($"Fetching telemetry for {system} systems...");
            var status = await telemetry.GetSystemStatus(system!, verbose);
            Console.WriteLine(status);
            return 0;
        });

        return command;
    }

    private Command CreateCrewCommand()
    {
        var command = new Command("crew", "Check crew status");

        command.SetAction(async parseResult =>
        {
            var telemetry = _serviceProvider.GetRequiredService<ITelemetryService>();
            var status = await telemetry.GetCrewStatus();
            Console.WriteLine(status);
            return 0;
        });

        return command;
    }
}