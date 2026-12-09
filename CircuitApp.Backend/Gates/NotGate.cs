using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Gates;

public class NotGate(string name, Pin input) : Gate(name ?? "Not", [input])
{
    public NotGate() : this(string.Empty, new())
    {
    }

    public override void Evaluate()
    {
        base.Evaluate();
        if (Output.SignalState == SignalState.None)
            return;

        SignalState inputState = Inputs[0].SignalState;

        Output.SignalState = inputState switch
        {
            SignalState.High => SignalState.Low,
            SignalState.Low => SignalState.High,
            _ => SignalState.Unknown
        };
    }
}