using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using DotMake.CommandLine;

namespace CircuitApp.CLI.Commands.IO;

[CliCommand(Name = "add-input", Description = "Add a circuit input component")]
public class AddInputCommand
{
    [CliArgument(Description = "Unique name for the input")]
    public string Name { get; set; } = string.Empty;

    [CliOption(Description = "Initial signal state: Low, High, Unknown, None", Aliases = new[] { "-s" })]
    public SignalState State { get; set; } = SignalState.Low;

    public void Run()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Input name cannot be empty.");

        if (AppState.Graph.ComponentExists(Name))
            throw new InvalidOperationException($"A component named '{Name}' already exists.");

        var input = new InputComponent(Name, new Pin("Input", PinType.Input, State));
        AppState.Graph.AddInput(input);
        AppState.Save();
        Console.WriteLine($"Added input '{Name}' with state {State}.");
    }
}

[CliCommand(Name = "set-input", Description = "Set the signal state of an existing input")]
public class SetInputCommand
{
    [CliArgument(Description = "Name of the input")]
    public string Name { get; set; } = string.Empty;

    [CliArgument(Description = "New signal state: Low, High, Unknown, None")]
    public SignalState State { get; set; }

    public void Run()
    {
        var input = AppState.Graph.FindInput(Name)
            ?? throw new KeyNotFoundException($"Input '{Name}' was not found.");

        input.Input.SignalState = State;
        AppState.Save();
        Console.WriteLine($"Set input '{input.Name}' to {State}.");
    }
}

[CliCommand(Name = "delete-input", Description = "Delete a circuit input component")]
public class DeleteInputCommand
{
    [CliArgument(Description = "Name of the input to delete")]
    public string Name { get; set; } = string.Empty;

    public void Run()
    {
        if (!AppState.Graph.RemoveInput(Name))
            throw new KeyNotFoundException($"Input '{Name}' was not found.");

        AppState.Save();
        Console.WriteLine($"Deleted input '{Name}' and disconnected its downstream pins.");
    }
}

[CliCommand(Name = "add-output", Description = "Add a circuit output component")]
public class AddOutputCommand
{
    [CliArgument(Description = "Unique name for the output")]
    public string Name { get; set; } = string.Empty;

    public void Run()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Output name cannot be empty.");

        if (AppState.Graph.ComponentExists(Name))
            throw new InvalidOperationException($"A component named '{Name}' already exists.");

        var output = new OutputComponent(Name, new Pin("Output", PinType.Output, SignalState.None));
        AppState.Graph.AddOutput(output);
        AppState.Save();
        Console.WriteLine($"Added output '{Name}'.");
    }
}

[CliCommand(Name = "delete-output", Description = "Delete a circuit output component")]
public class DeleteOutputCommand
{
    [CliArgument(Description = "Name of the output to delete")]
    public string Name { get; set; } = string.Empty;

    public void Run()
    {
        if (!AppState.Graph.RemoveOutput(Name))
            throw new KeyNotFoundException($"Output '{Name}' was not found.");

        AppState.Save();
        Console.WriteLine($"Deleted output '{Name}'.");
    }
}
