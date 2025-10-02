using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using MissionControlCli.Services;

// Set up dependency injection
var services = new ServiceCollection();
services.AddSingleton<ITelemetryService, TelemetryService>();
var serviceProvider = services.BuildServiceProvider();

var rootCommand = new RootCommand("Mission Control CLI - Manage spacecraft missions");

// Create launch command
var launchCommand = CreateLaunchCommand();
rootCommand.Add(launchCommand);

// Create status command with subcommands
var statusCommand = CreateStatusCommand(serviceProvider);
rootCommand.Add(statusCommand);

// Create abort command
var abortCommand = CreateAbortCommand();
rootCommand.Add(abortCommand);

var parseResult = rootCommand.Parse(args);
return parseResult.Invoke();

static Command CreateLaunchCommand()
{
    var destinationArg = new Argument<string>("destination")
    {
        Description = "Destination (moon/mars/orbit)"
    };

    var nameOption = new Option<string>("--name")
    {
        Description = "Name of the mission",
        DefaultValueFactory = _ => "Voyager 1"
    };
    nameOption.Aliases.Add("-n");

    var crewOption = new Option<int>("--crew")
    {
        Description = "Number of crew members",
        DefaultValueFactory = _ => 0
    };
    crewOption.Aliases.Add("-c");

    var launchCommand = new Command("launch", "Launch a spacecraft");
    launchCommand.Arguments.Add(destinationArg);
    launchCommand.Options.Add(nameOption);
    launchCommand.Options.Add(crewOption);

    launchCommand.SetAction(async parseResult =>
    {
        var destination = parseResult.GetValue(destinationArg);
        var name = parseResult.GetValue(nameOption);
        var crew = parseResult.GetValue(crewOption);

        Console.WriteLine($"Launching mission {name} to {destination} with {crew} crew members");
        // Simulate launch sequence
        await Task.Delay(1000);
        Console.WriteLine("3...");
        await Task.Delay(1000);
        Console.WriteLine("2...");
        await Task.Delay(1000);
        Console.WriteLine("1...");
        await Task.Delay(1000);
        Console.WriteLine("Liftoff!");
        return 0;
    });

    return launchCommand;
}

static Command CreateStatusCommand(ServiceProvider serviceProvider)
{
    var statusCommand = new Command("status", "Check status of various systems");

    // Status command without subcommand should show help
    statusCommand.SetAction(parseResult =>
    {
        Console.WriteLine("Please specify a subcommand: systems or crew");
        Console.WriteLine("Use --help to see available options");
        return 0;
    });

    // Systems subcommand
    var systemsCommand = CreateSystemsCommand(serviceProvider);
    statusCommand.Subcommands.Add(systemsCommand);

    // Crew subcommand
    var crewCommand = CreateCrewCommand(serviceProvider);
    statusCommand.Subcommands.Add(crewCommand);

    return statusCommand;
}

static Command CreateSystemsCommand(ServiceProvider serviceProvider)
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

    var systemsCommand = new Command("systems", "Check spacecraft systems");
    systemsCommand.Arguments.Add(systemArg);
    systemsCommand.Options.Add(verboseOption);

    systemsCommand.SetAction(async parseResult =>
    {
        var system = parseResult.GetValue(systemArg);
        var verbose = parseResult.GetValue(verboseOption);

        var telemetry = serviceProvider.GetRequiredService<ITelemetryService>();
        Console.WriteLine($"Fetching telemetry for {system} systems...");
        var status = await telemetry.GetSystemStatus(system!, verbose);
        Console.WriteLine(status);
        return 0;
    });

    return systemsCommand;
}

static Command CreateCrewCommand(ServiceProvider serviceProvider)
{
    var crewCommand = new Command("crew", "Check crew status");

    crewCommand.SetAction(async parseResult =>
    {
        var telemetry = serviceProvider.GetRequiredService<ITelemetryService>();
        var status = await telemetry.GetCrewStatus();
        Console.WriteLine(status);
        return 0;
    });

    return crewCommand;
}

static Command CreateAbortCommand()
{
    var forceOption = new Option<bool>("--force")
    {
        Description = "Skip confirmation",
        DefaultValueFactory = _ => false
    };
    forceOption.Aliases.Add("-f");

    var abortCommand = new Command("abort", "Abort current mission");
    abortCommand.Options.Add(forceOption);

    abortCommand.SetAction(async parseResult =>
    {
        var force = parseResult.GetValue(forceOption);

        if (!force)
        {
            Console.Write("Are you sure you want to abort the mission? (y/N): ");
            var response = Console.ReadLine()?.ToLower();
            if (response != "y")
            {
                Console.WriteLine("Abort cancelled");
                return 0;
            }
        }
        Console.WriteLine("Mission abort sequence initiated");
        await Task.Delay(1000);
        Console.WriteLine("All systems shutting down");
        await Task.Delay(1000);
        Console.WriteLine("Mission aborted");
        return 0;
    });

    return abortCommand;
}
