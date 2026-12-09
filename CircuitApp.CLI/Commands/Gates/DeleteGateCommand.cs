using DotMake.CommandLine;

namespace CircuitApp.CLI.Commands.Gates;

[CliCommand(Name = "delete-gate", Description = "Delete a gate from the circuit")]
public class DeleteGateCommand
{
    [CliArgument(Description = "Name of the gate to delete")]
    public string Name { get; set; } = string.Empty;

    public void Run()
    {
        if (!AppState.Graph.RemoveGate(Name))
            throw new KeyNotFoundException($"Gate '{Name}' was not found.");

        AppState.Save();
        Console.WriteLine($"Deleted gate '{Name}' and disconnected its downstream pins.");
    }
}
