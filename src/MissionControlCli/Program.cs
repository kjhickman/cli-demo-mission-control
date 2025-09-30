using DotMake.CommandLine;
using Microsoft.Extensions.DependencyInjection;
using MissionControlCli.Commands;
using MissionControlCli.Services;

Cli.Ext.ConfigureServices(services =>
{
    services.AddSingleton<ITelemetryService, TelemetryService>();
});

Cli.Run<RootCommand>(args);
