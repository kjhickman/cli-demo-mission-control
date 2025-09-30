# Mission Control CLI Demo

This app doesn't actually do anything. It's meant as a sample/reference for [DotMake.CommandLine](https://github.com/dotmake-build/command-line), showcasing commands, arguments, options, subcommands etc. Check out the DotMake.CommandLine repo for more info, but some of the key reasons I prefer it for CLI apps:
- It's fast
- It supports idiomatic dependency injection
- It's NativeAOT-compatible  
- POSIX-style conventions

Check out the other branches to see implementations for ConsoleAppFramework, DotMake.CommandLine and more as I find ones I want to try.

## Key Framework Features Demonstrated

- **Command-based structure**: Each operation (`launch`, `status`, `abort`) is a separate class decorated with `[CliCommand]` attributes
- **Automatic command-line parsing**: Parameters are automatically mapped to properties with support for:
  - Required arguments: `Destination` in Launch command
  - Optional options with defaults: `MissionName = "Voyager 1"` in Launch command
  - Boolean flags: `Verbose` in Status command, `Force` in Abort command
- **Built-in help text**: XML documentation comments are automatically converted to help messages and option descriptions
- **Dependency injection**: See `ITelemetryService` injection in Status command via constructor
- **Hierarchical commands**: Status command has subcommands (systems, crew) that are only shown when you drill down

## Quick Start

```bash
# See default help screen
dotnet run

# Launch to Mars with 3 crew members  
dotnet run -- launch mars --name "Mars Explorer" --crew 3

# Check engine status (verbose)
dotnet run -- status systems engines --verbose

# Force abort without confirmation
dotnet run -- abort --force
```