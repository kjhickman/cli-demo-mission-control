# Mission Control CLI Demo

This app doesn't actually do anything. It's meant as a sample/reference for [System.CommandLine](https://github.com/dotnet/command-line-api), showcasing commands, arguments, options, subcommands etc. This implementation has been converted from DotMake.CommandLine to use the base System.CommandLine library directly for better performance and lower-level control.

Key benefits of System.CommandLine:
- High performance and AOT-compatible
- POSIX-style conventions
- Rich built-in features (tab completion, help generation, etc.)
- Direct control over the command-line parsing pipeline
- Flexible dependency injection integration

Check out the other branches to see implementations for ConsoleAppFramework, DotMake.CommandLine and more as I find ones I want to try.

## Key Framework Features Demonstrated

- **Command-based structure**: Each operation (`launch`, `status`, `abort`) is implemented as a separate command class in the `/Commands` folder
- **Clean architecture**: Commands implement the `ICommand` interface and are organized in separate files
- **Automatic command-line parsing**: Parameters are automatically parsed with support for:
  - Required arguments: `destination` in Launch command
  - Optional options with defaults: `--name "Voyager 1"` in Launch command  
  - Boolean flags: `--verbose` in Status command, `--force` in Abort command
- **Built-in help text**: Descriptions are automatically converted to help messages and option descriptions
- **Dependency injection**: See `ITelemetryService` injection in Status command via service provider
- **Hierarchical commands**: Status command has subcommands (systems, crew) that are only shown when you drill down
- **Async support**: Commands can be async and return Task for long-running operations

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