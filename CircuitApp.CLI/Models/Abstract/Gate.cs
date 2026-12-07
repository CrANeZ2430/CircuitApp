using System.Text.Json.Serialization;
using CircuitApp.CLI.Models.Core;
using CircuitApp.CLI.Models.Gates;

namespace CircuitApp.CLI.Models.Abstract;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(AndGate), "And")]
[JsonDerivedType(typeof(OrGate), "Or")]
[JsonDerivedType(typeof(NotGate), "Not")]
[JsonDerivedType(typeof(XorGate), "Xor")]
[JsonDerivedType(typeof(NandGate), "Nand")]
[JsonDerivedType(typeof(NorGate), "Nor")]
[JsonDerivedType(typeof(XnorGate), "Xnor")]
[JsonDerivedType(typeof(BufferGate), "Buffer")]
public abstract class Gate(
    string name,
    Pin[] inputs) 
    : Component(name)
{
    protected Gate() : this(string.Empty, [])
    {
    }

    [JsonInclude]
    protected Pin[] Inputs { get; private set; } = inputs;

    [JsonInclude]
    public Pin Output { get; private set; } = new("O", PinType.Output, SignalState.Undefined);

    public abstract void Evaluate();
}