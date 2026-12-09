using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Gates;

public class NorGate(string name, Pin[] inputs) : Gate(name ?? "Nor", inputs)
{
    public NorGate() : this(string.Empty, [])
    {
    }

    public override void Evaluate()
    {
        base.Evaluate();
        if (Output.SignalState == SignalState.None)
            return;

        List<SignalState> inputStates = [.. Inputs.Select(i => i.SignalState)];

        if (inputStates.Contains(SignalState.High))
            Output.SignalState = SignalState.Low;
        else if (inputStates.Contains(SignalState.Unknown))
            Output.SignalState = SignalState.Unknown;
        else
            Output.SignalState = SignalState.High;
    }
}