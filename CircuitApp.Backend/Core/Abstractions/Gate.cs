using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Core.Abstractions;

public abstract class Gate(string? name, Pin[] inputs) : Component(name)
{
    protected Pin[] Inputs { get; init; } = inputs;
    public Pin Output { get; init; } = new("Output", PinType.Output, SignalState.None);
    
    public virtual void Evaluate()
    {
        bool isBroken = Inputs.Length == 0 || Inputs.Any(i => i.SignalState == SignalState.None);
        
        Output.SignalState = isBroken ? SignalState.None : SignalState.Unknown;
    }
}