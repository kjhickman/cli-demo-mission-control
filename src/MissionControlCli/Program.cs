using DotMake.CommandLine;
using MissionControlCli.Commands;
using MissionControlCli;

var container = new Container();
Cli.Ext.SetServiceProvider(container);

Cli.Run<RootCommand>(args);
