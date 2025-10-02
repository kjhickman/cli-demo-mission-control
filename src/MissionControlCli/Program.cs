using Microsoft.Extensions.DependencyInjection;
using MissionControlCli.Commands;
using MissionControlCli.Services;

// Set up dependency injection
var services = new ServiceCollection();
services.AddSingleton<ITelemetryService, TelemetryService>();
var serviceProvider = services.BuildServiceProvider();

// Create root command with all subcommands
var rootCommandBuilder = new RootCommandBuilder(serviceProvider);
var rootCommand = rootCommandBuilder.CreateRootCommand();

// Parse and invoke
var parseResult = rootCommand.Parse(args);
return parseResult.Invoke();
