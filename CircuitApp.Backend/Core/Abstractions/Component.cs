using System.Text.Json.Serialization;

namespace CircuitApp.Backend.Core.Abstractions;

public abstract class Component(string? name)
{
    protected Component() : this(string.Empty)
    {
    }

    [JsonInclude]
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string? Name { get; set; } = name;
}