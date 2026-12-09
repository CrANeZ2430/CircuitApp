using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Gates;

public class AndGate(string name, Pin[] inputs) : Gate(name ?? "And", inputs)
{
    public AndGate() : this(string.Empty, [])
    {
    }

    public override void Evaluate()
    {
        base.Evaluate();
        if (Output.SignalState == SignalState.None)
            return;

        List<SignalState> inputStates = [.. Inputs.Select(i => i.SignalState)];
        
        if (inputStates.Contains(SignalState.Low))
            Output.SignalState = SignalState.Low;
        else if (inputStates.Contains(SignalState.Unknown))
            Output.SignalState = SignalState.Unknown;
        else
            Output.SignalState = SignalState.High;
    }
}