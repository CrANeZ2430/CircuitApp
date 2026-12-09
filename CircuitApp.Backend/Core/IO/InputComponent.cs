using System.Text.Json.Serialization;
using CircuitApp.Backend.Core.Abstractions;

namespace CircuitApp.Backend.Core.IO;

public class InputComponent(string? name, Pin input) : Component(name ?? "In")
{
    public InputComponent() : this(string.Empty, new())
    {
    }

    [JsonInclude]
    public Pin Input { get; private set; } = input;
}