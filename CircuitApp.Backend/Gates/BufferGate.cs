using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Gates;

public class BufferGate(string name, Pin input) : Gate(name ?? "Buffer", [input])
{
    public BufferGate() : this(string.Empty, new())
    {
    }

    public override void Evaluate()
    {
        base.Evaluate();
        if (Output.SignalState != SignalState.None)
            Output.SignalState = Inputs[0].SignalState;
    }
}