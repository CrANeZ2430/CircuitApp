using CircuitApp.Backend.Core.Enums;

namespace CircuitApp.Backend.Core;

public class Pin(string? name, PinType pinType, SignalState signalState)
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string? Name { get; set; } = name;
    
    public PinType PinType { get; init; } = pinType;
    
    public SignalState SignalState { get; set; } = signalState;
}