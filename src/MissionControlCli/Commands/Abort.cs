using DotMake.CommandLine;

namespace MissionControlCli.Commands;

/// <summary>
/// Abort current mission
/// </summary>
[CliCommand(Name = "abort", Description = "Abort current mission", Parent = typeof(RootCommand))]
public class Abort
{
    /// <summary>
    /// Skip confirmation
    /// </summary>
    [CliOption(Name = "--force", Alias = "-f", Description = "Skip confirmation")]
    public bool Force { get; set; } = false;

    public async Task RunAsync()
    {
        if (!Force)
        {
            Console.Write("Are you sure you want to abort the mission? (y/N): ");
            var response = Console.ReadLine()?.ToLower();
            if (response != "y")
            {
                Console.WriteLine("Abort cancelled");
                return;
            }
        }
        Console.WriteLine("Mission abort sequence initiated");
        await Task.Delay(1000);
        Console.WriteLine("All systems shutting down");
        await Task.Delay(1000);
        Console.WriteLine("Mission aborted");
    }
}