using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Gates;
using DotMake.CommandLine;

namespace CircuitApp.CLI.Commands.Gates;

[CliCommand(Name = "add-gate", Description = "Add a new gate to the circuit")]
public class AddGateCommand
{
    [CliArgument(Description = "Type of gate: AND, OR, XOR, NOT, NAND, NOR, XNOR, BUFFER")]
    public string GateType { get; set; } = string.Empty;

    [CliOption(Description = "Unique identifier name for the gate", Required = true, Aliases = new[] { "-n" })]
    public string Name { get; set; } = string.Empty;

    [CliOption(Description = "Number of input pins (ignored for NOT and BUFFER)", Aliases = new[] { "-i", "--inputs" })]
    public int InputsCount { get; set; } = 2;

    public void Run()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Gate name cannot be empty.");

        if (AppState.Graph.ComponentExists(Name))
            throw new InvalidOperationException($"A component named '{Name}' already exists.");

        if (InputsCount < 1)
            throw new ArgumentException("Inputs count must be at least 1.");

        var normalizedType = GateType.Trim().ToUpperInvariant();
        Pin[] CreatePins(int count) => Enumerable.Range(0, count)
            .Select(i => new Pin($"In{i}", PinType.Input, SignalState.None))
            .ToArray();

        Gate gate = normalizedType switch
        {
            "AND" => new AndGate(Name, CreatePins(InputsCount)),
            "OR" => new OrGate(Name, CreatePins(InputsCount)),
            "XOR" => new XorGate(Name, CreatePins(InputsCount)),
            "NAND" => new NandGate(Name, CreatePins(InputsCount)),
            "NOR" => new NorGate(Name, CreatePins(InputsCount)),
            "XNOR" => new XnorGate(Name, CreatePins(InputsCount)),
            "NOT" => new NotGate(Name, new Pin("In0", PinType.Input, SignalState.None)),
            "BUFFER" => new BufferGate(Name, new Pin("In0", PinType.Input, SignalState.None)),
            _ => throw new ArgumentException(
                $"Unknown gate type '{GateType}'. Supported: AND, OR, XOR, NOT, NAND, NOR, XNOR, BUFFER.")
        };

        AppState.Graph.AddGate(gate);
        AppState.Save();
        Console.WriteLine($"Added {normalizedType} gate '{gate.Name}' with {gate.Inputs.Length} input pin(s).");
    }
}
