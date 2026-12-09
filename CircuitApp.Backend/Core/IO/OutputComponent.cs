using System.Text.Json.Serialization;
using CircuitApp.Backend.Core.Abstractions;

namespace CircuitApp.Backend.Core.IO;

public class OutputComponent(string? name, Pin output) : Component(name ?? "Out")
{
    public OutputComponent() : this(string.Empty, new())
    {
    }

    [JsonInclude]
    public Pin Output { get; private set; } = output;

    public void Connect(Pin sourcePin) => Output = sourcePin;
}