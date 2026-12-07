using System.Text.Json.Serialization;

namespace CircuitApp.CLI.Models.Core;

public class Pin(string name, PinType pinType, SignalState signalState)
{
    public Pin() : this(string.Empty, default, default)
    {
    }

    [JsonInclude]
    public Guid PinId { get; private set; } = Guid.NewGuid();

    [JsonInclude]
    public string Name { get; private set; } = name;

    [JsonInclude]
    public PinType PinType { get; private set; } = pinType;

    public SignalState SignalState { get; set; } = signalState;
}