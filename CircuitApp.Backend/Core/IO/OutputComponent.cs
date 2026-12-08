using CircuitApp.Backend.Core.Abstractions;

namespace CircuitApp.Backend.Core.IO;

public class OutputComponent(string? name, Pin output) : Component(name ?? "Out")
{
    public Pin Output { get; private set; } = output;
}