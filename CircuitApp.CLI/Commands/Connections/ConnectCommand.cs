using CircuitApp.Backend.Core;
using DotMake.CommandLine;

namespace CircuitApp.CLI.Commands.Connections;

[CliCommand(Name = "connect", Description = "Connect a source pin (input or gate output) to a target pin (gate input or output)")]
public class ConnectCommand
{
    [CliArgument(Description = "Source component name (an InputComponent or Gate)")]
    public string Source { get; set; } = string.Empty;

    [CliArgument(Description = "Target component name (a Gate or OutputComponent)")]
    public string Target { get; set; } = string.Empty;

    [CliOption(Description = "0-based input pin index on the target gate", Aliases = new[] { "-p", "--pin" })]
    public int PinIndex { get; set; } = 0;

    public void Run()
    {
        var sourceInput = AppState.Graph.FindInput(Source);
        var sourceGate = AppState.Graph.FindGate(Source);

        Pin sourcePin;
        if (sourceInput is not null)
        {
            sourcePin = sourceInput.Input;
        }
        else if (sourceGate is not null)
        {
            sourcePin = sourceGate.Output;
        }
        else
        {
            throw new KeyNotFoundException($"Source component '{Source}' was not found among inputs or gates.");
        }

        var targetGate = AppState.Graph.FindGate(Target);
        if (targetGate is not null)
        {
            if (sourceGate is not null && ReferenceEquals(sourceGate, targetGate))
                throw new InvalidOperationException("Cannot connect a gate's output directly to its own input.");

            if (PinIndex < 0 || PinIndex >= targetGate.Inputs.Length)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(PinIndex),
                    $"Pin index {PinIndex} is out of range for gate '{targetGate.Name}' (has {targetGate.Inputs.Length} input(s), valid indices: 0..{targetGate.Inputs.Length - 1}).");
            }

            targetGate.Inputs[PinIndex] = sourcePin;
            AppState.Save();
            Console.WriteLine($"Connected '{Source}' -> '{targetGate.Name}' (pin {PinIndex}).");
            return;
        }

        var targetOutput = AppState.Graph.FindOutput(Target);
        if (targetOutput is not null)
        {
            targetOutput.Connect(sourcePin);
            AppState.Save();
            Console.WriteLine($"Connected '{Source}' -> Output '{targetOutput.Name}'.");
            return;
        }

        throw new KeyNotFoundException($"Target component '{Target}' was not found among gates or outputs.");
    }
}
