using CircuitApp.Backend.Core.Abstractions;

namespace CircuitApp.Backend.Core.IO;

public class InputComponent(string? name, Pin input) : Component(name ?? "In")
{
    public Pin Input { get; private set; } = input;
}