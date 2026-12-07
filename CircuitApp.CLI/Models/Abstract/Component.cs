using System.Text.Json.Serialization;

namespace CircuitApp.CLI.Models.Abstract;

public abstract class Component(
    string name)
{
    protected Component() : this(string.Empty)
    {
    }

    [JsonInclude]
    public Guid CircuitObjectId { get; private set; } = Guid.NewGuid();

    public string Name { get; set; } = name;
}