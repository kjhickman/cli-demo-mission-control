using System.CommandLine;

namespace MissionControlCli.Commands;

public class AbortCommand : ICommand
{
    public Command CreateCommand()
    {
        var forceOption = new Option<bool>("--force")
        {
            Description = "Skip confirmation",
            DefaultValueFactory = _ => false
        };
        forceOption.Aliases.Add("-f");

        var command = new Command("abort", "Abort current mission");
        command.Options.Add(forceOption);

        command.SetAction(async parseResult =>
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

        return command;
    }
}