using System.Text.Json.Serialization;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Gates;

namespace CircuitApp.Backend.Core.Abstractions;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(AndGate), "And")]
[JsonDerivedType(typeof(OrGate), "Or")]
[JsonDerivedType(typeof(NotGate), "Not")]
[JsonDerivedType(typeof(XorGate), "Xor")]
[JsonDerivedType(typeof(NandGate), "Nand")]
[JsonDerivedType(typeof(NorGate), "Nor")]
[JsonDerivedType(typeof(XnorGate), "Xnor")]
[JsonDerivedType(typeof(BufferGate), "Buffer")]
public abstract class Gate(string? name, Pin[] inputs) : Component(name)
{
    protected Gate() : this(string.Empty, [])
    {
    }

    [JsonInclude]
    public Pin[] Inputs { get; private set; } = inputs;

    [JsonInclude]
    public Pin Output { get; private set; } = new("Output", PinType.Output, SignalState.None);
    
    public virtual void Evaluate()
    {
        bool isBroken = Inputs.Length == 0 || Inputs.Any(i => i.SignalState == SignalState.None);
        
        Output.SignalState = isBroken ? SignalState.None : SignalState.Unknown;
    }
}