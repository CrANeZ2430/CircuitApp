using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Gates;

public class NandGate(string name, Pin[] inputs) : Gate(name ?? "Nand", inputs)
{
    public NandGate() : this(string.Empty, [])
    {
    }

    public override void Evaluate()
    {
        base.Evaluate();
        if (Output.SignalState == SignalState.None)
            return;

        List<SignalState> inputStates = [.. Inputs.Select(i => i.SignalState)];

        if (inputStates.All(s => s == SignalState.High))
            Output.SignalState = SignalState.Low;
        else if (inputStates.Contains(SignalState.Low))
            Output.SignalState = SignalState.High;
        else
            Output.SignalState = SignalState.Unknown;
    }
}