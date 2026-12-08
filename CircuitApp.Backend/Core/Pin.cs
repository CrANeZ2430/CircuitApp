using System.Text.Json.Serialization;
using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Core;

public class Pin(string? name, PinType pinType, SignalState signalState)
{
    public Pin() : this(string.Empty, default, default)
    {
    }

    [JsonInclude]
    public Guid Id { get; private set; } = Guid.NewGuid();

    [JsonInclude]
    public string? Name { get; set; } = name;
    
    [JsonInclude]
    public PinType PinType { get; private set; } = pinType;
    
    public SignalState SignalState { get; set; } = signalState;
}