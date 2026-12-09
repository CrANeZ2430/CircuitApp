using System.Text.Json.Serialization;
using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;

namespace CircuitApp.CLI;

public class CircuitGraph(
    Dictionary<int, List<Gate>> gates,
    List<OutputComponent> outputs,
    List<InputComponent> inputs)
{
    public CircuitGraph() : this([], [], [])
    {
    }

    [JsonInclude]
    public List<InputComponent> Inputs { get; private set; } = inputs;

    [JsonInclude]
    public List<OutputComponent> Outputs { get; private set; } = outputs;

    [JsonInclude]
    public Dictionary<int, List<Gate>> Gates { get; private set; } = gates;

    [JsonIgnore]
    public IEnumerable<Gate> AllGates => Gates
        .OrderBy(kvp => kvp.Key)
        .SelectMany(kvp => kvp.Value);

    public Gate? FindGate(string name) =>
        AllGates.FirstOrDefault(g => string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase));

    public InputComponent? FindInput(string name) =>
        Inputs.FirstOrDefault(i => string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase));

    public OutputComponent? FindOutput(string name) =>
        Outputs.FirstOrDefault(o => string.Equals(o.Name, name, StringComparison.OrdinalIgnoreCase));

    public bool ComponentExists(string name) =>
        FindGate(name) is not null || FindInput(name) is not null || FindOutput(name) is not null;

    public void AddGate(Gate gate, int layer = 0)
    {
        if (!Gates.TryGetValue(layer, out var layerGates))
        {
            layerGates = [];
            Gates[layer] = layerGates;
        }
        layerGates.Add(gate);
    }

    public bool RemoveGate(string name)
    {
        Gate? target = FindGate(name);
        if (target is null)
            return false;

        foreach (var layer in Gates.Values)
            layer.Remove(target);

        DisconnectPin(target.Output);
        return true;
    }

    public void AddInput(InputComponent input) => Inputs.Add(input);

    public bool RemoveInput(string name)
    {
        InputComponent? target = FindInput(name);
        if (target is null)
            return false;

        Inputs.Remove(target);
        DisconnectPin(target.Input);
        return true;
    }

    public void AddOutput(OutputComponent output) => Outputs.Add(output);

    public bool RemoveOutput(string name)
    {
        OutputComponent? target = FindOutput(name);
        if (target is null)
            return false;

        Outputs.Remove(target);
        return true;
    }

    public string? DescribePinSource(Pin pin)
    {
        foreach (var input in Inputs)
        {
            if (ReferenceEquals(input.Input, pin))
                return $"Input:{input.Name}";
        }

        foreach (var gate in AllGates)
        {
            if (ReferenceEquals(gate.Output, pin))
                return $"Gate:{gate.Name}.Out";
        }

        return null;
    }

    public void Evaluate()
    {
        var allGates = AllGates.ToList();
        if (allGates.Count == 0)
            return;

        var outputOwner = new Dictionary<Pin, Gate>(ReferenceEqualityComparer.Instance);
        foreach (var gate in allGates)
            outputOwner[gate.Output] = gate;

        var inDegree = new Dictionary<Gate, int>(ReferenceEqualityComparer.Instance);
        var dependents = new Dictionary<Gate, List<Gate>>(ReferenceEqualityComparer.Instance);
        foreach (var gate in allGates)
        {
            inDegree[gate] = 0;
            dependents[gate] = [];
        }

        foreach (var gate in allGates)
        {
            foreach (var inputPin in gate.Inputs)
            {
                if (outputOwner.TryGetValue(inputPin, out var upstream) && !ReferenceEquals(upstream, gate))
                {
                    dependents[upstream].Add(gate);
                    inDegree[gate]++;
                }
            }
        }

        var queue = new Queue<Gate>(allGates.Where(g => inDegree[g] == 0));
        var evaluated = new HashSet<Gate>(ReferenceEqualityComparer.Instance);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            current.Evaluate();
            evaluated.Add(current);

            foreach (var next in dependents[current])
            {
                inDegree[next]--;
                if (inDegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        foreach (var gate in allGates)
        {
            if (!evaluated.Contains(gate))
                gate.Evaluate();
        }
    }

    private void DisconnectPin(Pin removedPin)
    {
        foreach (var gate in AllGates)
        {
            for (int i = 0; i < gate.Inputs.Length; i++)
            {
                if (ReferenceEquals(gate.Inputs[i], removedPin))
                    gate.Inputs[i] = new Pin($"In{i}", PinType.Input, SignalState.None);
            }
        }

        foreach (var output in Outputs)
        {
            if (ReferenceEquals(output.Output, removedPin))
                output.Connect(new Pin("Output", PinType.Output, SignalState.None));
        }
    }
}
