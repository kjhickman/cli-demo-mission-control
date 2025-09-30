using DotMake.CommandLine;

namespace MissionControlCli.Commands;

/// <summary>
/// Launch a spacecraft
/// </summary>
[CliCommand(Name = "launch", Description = "Launch a spacecraft", Parent = typeof(RootCommand))]
public class Launch
{
    /// <summary>
    /// Destination (moon/mars/orbit)
    /// </summary>
    [CliArgument(Description = "Destination (moon/mars/orbit)")]
    public string Destination { get; set; } = string.Empty;

    /// <summary>
    /// Name of the mission
    /// </summary>
    [CliOption(Name = "--name", Alias = "-n", Description = "Name of the mission")]
    public string MissionName { get; set; } = "Voyager 1";

    /// <summary>
    /// Number of crew members
    /// </summary>
    [CliOption(Name = "--crew", Alias = "-c", Description = "Number of crew members")]
    public int CrewSize { get; set; } = 0;

    public async Task RunAsync()
    {
        Console.WriteLine($"Launching mission {MissionName} to {Destination} with {CrewSize} crew members");
        // Simulate launch sequence
        await Task.Delay(1000);
        Console.WriteLine("3...");
        await Task.Delay(1000);
        Console.WriteLine("2...");
        await Task.Delay(1000);
        Console.WriteLine("1...");
        await Task.Delay(1000);
        Console.WriteLine("Liftoff!");
    }
}