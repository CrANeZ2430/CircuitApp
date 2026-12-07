using System.Text.Json.Serialization;
using CircuitApp.CLI.Models.Abstract;
using CircuitApp.CLI.Models.Core;
using CircuitApp.CLI.Models.Gates;
using CircuitApp.CLI.Models.IO;

namespace CircuitApp.CLI.Models;

public class CircuitGraph(Dictionary<int, Gate[]> gates, OutputObject output, InputObject[] inputs)
{
    public CircuitGraph() : this(
        [], 
        new(string.Empty, new Pin("O", PinType.Output, SignalState.Undefined)),
        [])
    {
        
    }

    [JsonInclude] public InputObject[] Inputs { get; private set; } = inputs;

    [JsonInclude]
    public OutputObject Output { get; private set; } = output;

    [JsonInclude] private Dictionary<int, Gate[]> Gates { get; set; } = gates;

    public void Evaluate()
    {
        foreach (var layer in Gates.OrderBy(kvp => kvp.Key))
        {
            foreach (var component in layer.Value)
            {
                component.Evaluate();
            }
        }
    }
}