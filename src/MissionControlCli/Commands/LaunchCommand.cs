using System.CommandLine;

namespace MissionControlCli.Commands;

public class LaunchCommand : ICommand
{
    public Command CreateCommand()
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

        var command = new Command("launch", "Launch a spacecraft");
        command.Arguments.Add(destinationArg);
        command.Options.Add(nameOption);
        command.Options.Add(crewOption);

        command.SetAction(async parseResult =>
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

        return command;
    }
}