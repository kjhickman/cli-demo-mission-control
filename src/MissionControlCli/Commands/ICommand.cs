using System.CommandLine;

namespace MissionControlCli.Commands;

public interface ICommand
{
    Command CreateCommand();
}