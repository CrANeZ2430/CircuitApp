using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.IO;

namespace CircuitApp.CLI;

public class CircuitGraph(Dictionary<int, Gate[]> components, OutputComponent output)
{
    private Dictionary<int, Gate[]> Components { get; set; } = components;
    public OutputComponent Output { get; private set; } = output;

    public void Evaluate()
    {
        for (var i = 0; i < Components.Keys.Count; i++)
        {
            foreach (var component in Components[i])
            {
                component.Evaluate();
            }
        }
    }
}