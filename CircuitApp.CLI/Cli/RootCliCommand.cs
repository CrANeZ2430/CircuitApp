using CircuitApp.CLI.Commands.Circuit;
using CircuitApp.CLI.Commands.Connections;
using CircuitApp.CLI.Commands.Gates;
using CircuitApp.CLI.Commands.IO;
using DotMake.CommandLine;

namespace CircuitApp.CLI.Cli;

[CliCommand(
    Description = "CircuitApp CLI - Build, connect, evaluate, and serialize logic circuits",
    Children = new[]
    {
        typeof(AddGateCommand),
        typeof(DeleteGateCommand),
        typeof(AddInputCommand),
        typeof(SetInputCommand),
        typeof(DeleteInputCommand),
        typeof(AddOutputCommand),
        typeof(DeleteOutputCommand),
        typeof(ConnectCommand),
        typeof(ShowCommand),
        typeof(EvaluateCommand),
        typeof(SaveCommand),
        typeof(LoadCommand),
        typeof(ClearCommand),
        typeof(RenderCommand),
        typeof(ExamplesCommand)
    }
)]
public class RootCliCommand
{
    public void Run()
    {
        Console.WriteLine("Use --help to list available commands.");
    }
}
