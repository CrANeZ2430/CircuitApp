using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Gates;

public class XnorGate(string name, Pin[] inputs) : Gate(name ?? "Xnor", inputs)
{
    public XnorGate() : this(string.Empty, [])
    {
    }

    public override void Evaluate()
    {
        base.Evaluate();
        if (Output.SignalState == SignalState.None)
            return;

        List<SignalState> inputStates = [.. Inputs.Select(i => i.SignalState)];

        if (inputStates.Contains(SignalState.Unknown))
            Output.SignalState = SignalState.Unknown;
        else if (inputStates.Count(s => s == SignalState.High) % 2 == 0)
            Output.SignalState = SignalState.High;
        else
            Output.SignalState = SignalState.Low;
    }
}