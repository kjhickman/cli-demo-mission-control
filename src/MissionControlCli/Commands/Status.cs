using DotMake.CommandLine;
using MissionControlCli.Services;

namespace MissionControlCli.Commands;

/// <summary>
/// Check status of various systems
/// </summary>
[CliCommand(Name = "status", Description = "Check status of various systems", Parent = typeof(RootCommand))]
public class Status
{
    public void Run()
    {
        Console.WriteLine("Please specify a subcommand: systems or crew");
        Console.WriteLine("Use --help to see available options");
    }
    
    /// <summary>
    /// Check spacecraft systems
    /// </summary>
    [CliCommand(Name = "systems", Description = "Check spacecraft systems", Parent = typeof(Status))]
    public class Systems
    {
        private readonly ITelemetryService _telemetry;

        public Systems(ITelemetryService telemetry)
        {
            _telemetry = telemetry;
        }

        /// <summary>
        /// System to check (engines/life-support/comms)
        /// </summary>
        [CliArgument(Description = "System to check (engines/life-support/comms)")]
        public string System { get; set; } = string.Empty;

        /// <summary>
        /// Show detailed information
        /// </summary>
        [CliOption(Name = "--verbose", Alias = "-v", Description = "Show detailed information")]
        public bool Verbose { get; set; } = false;

        public async Task RunAsync()
        {
            var target = string.IsNullOrWhiteSpace(System) ? "systems" : System;
            Console.WriteLine($"Fetching telemetry for {target}...");
            var status = await _telemetry.GetSystemStatus(System, Verbose);
            Console.WriteLine(status);
        }
    }
    
    /// <summary>
    /// Check crew status
    /// </summary>
    [CliCommand(Name = "crew", Description = "Check crew status", Parent = typeof(Status))]
    public class Crew
    {
        private readonly ITelemetryService _telemetry;

        public Crew(ITelemetryService telemetry)
        {
            _telemetry = telemetry;
        }

        public async Task RunAsync()
        {
            var status = await _telemetry.GetCrewStatus();
            Console.WriteLine(status);
        }
    }
}
