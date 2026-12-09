using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.CLI.Examples;
using CircuitApp.CLI.Services;
using DotMake.CommandLine;
using Spectre.Console;

namespace CircuitApp.CLI.Commands.Circuit;

[CliCommand(Name = "show", Description = "Display the current circuit components, connections, and signal states")]
public class ShowCommand
{
    public void Run()
    {
        var graph = AppState.Graph;

        if (graph.Inputs.Count == 0 && !graph.AllGates.Any() && graph.Outputs.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Circuit is empty.[/]");
            return;
        }

        if (graph.Inputs.Count > 0)
        {
            var inputsTable = new Table().Title("[bold cyan]Inputs[/]");
            inputsTable.AddColumn("Name");
            inputsTable.AddColumn("State");

            foreach (var input in graph.Inputs)
                inputsTable.AddRow(input.Name ?? "-", input.Input.SignalState.ToString());

            AnsiConsole.Write(inputsTable);
        }

        var gates = graph.AllGates.ToList();
        if (gates.Count > 0)
        {
            var gatesTable = new Table().Title("[bold green]Gates[/]");
            gatesTable.AddColumn("Name");
            gatesTable.AddColumn("Type");
            gatesTable.AddColumn("Inputs");
            gatesTable.AddColumn("Output State");

            foreach (var gate in gates)
            {
                var inputDescriptions = gate.Inputs.Select((pin, idx) =>
                {
                    var src = graph.DescribePinSource(pin) ?? "Disconnected";
                    return Markup.Escape($"[{idx}] {src} ({pin.SignalState})");
                });
                gatesTable.AddRow(
                    Markup.Escape(gate.Name ?? "-"),
                    Markup.Escape(gate.GetType().Name),
                    string.Join("\n", inputDescriptions),
                    Markup.Escape(gate.Output.SignalState.ToString()));
            }

            AnsiConsole.Write(gatesTable);
        }

        if (graph.Outputs.Count > 0)
        {
            var outputsTable = new Table().Title("[bold yellow]Outputs[/]");
            outputsTable.AddColumn("Name");
            outputsTable.AddColumn("Source");
            outputsTable.AddColumn("State");

            foreach (var output in graph.Outputs)
            {
                var src = graph.DescribePinSource(output.Output) ?? "Disconnected";
                outputsTable.AddRow(output.Name ?? "-", src, output.Output.SignalState.ToString());
            }

            AnsiConsole.Write(outputsTable);
        }
    }
}

[CliCommand(Name = "eval", Description = "Evaluate the circuit and print gate and output states")]
public class EvaluateCommand
{
    public void Run()
    {
        AppState.Graph.Evaluate();
        AppState.Save();
        Console.WriteLine("Circuit evaluated.");

        foreach (var gate in AppState.Graph.AllGates)
            Console.WriteLine($"  Gate {gate.Name}: {gate.Output.SignalState}");

        foreach (var output in AppState.Graph.Outputs)
            Console.WriteLine($"  Output {output.Name}: {output.Output.SignalState}");
    }
}

[CliCommand(Name = "save", Description = "Save the current circuit to JSON")]
public class SaveCommand
{
    [CliArgument(Description = "Project name or .json file path")]
    public string Target { get; set; } = string.Empty;

    public void Run()
    {
        var savedPath = JsonParserService.SerializeGraph(AppState.Graph, Target);
        Console.WriteLine($"Saved circuit to '{savedPath}'.");
    }
}

[CliCommand(Name = "load", Description = "Load a circuit from JSON")]
public class LoadCommand
{
    [CliArgument(Description = "Project name or .json file path")]
    public string Target { get; set; } = string.Empty;

    public void Run()
    {
        var loaded = JsonParserService.DeserializeGraph(Target)
            ?? throw new InvalidDataException("Deserialized circuit was null.");

        AppState.Graph = loaded;
        AppState.Save();
        Console.WriteLine(
            $"Loaded circuit ({loaded.Inputs.Count} input(s), {loaded.AllGates.Count()} gate(s), {loaded.Outputs.Count} output(s)).");
    }
}

[CliCommand(Name = "clear", Description = "Clear the current circuit")]
public class ClearCommand
{
    public void Run()
    {
        AppState.Graph = new CircuitGraph();
        AppState.Save();
        Console.WriteLine("Cleared the circuit.");
    }
}

[CliCommand(Name = "render", Description = "Render the current circuit to an SVG file")]
public class RenderCommand
{
    [CliArgument(Description = "Output SVG file path", Required = false)]
    public string OutputPath { get; set; } = "circuit.svg";

    public void Run()
    {
        var graph = AppState.Graph;
        var allGates = graph.AllGates.ToList();

        if (graph.Inputs.Count == 0 && allGates.Count == 0 && graph.Outputs.Count == 0)
            throw new InvalidOperationException("Cannot render an empty circuit.");

        var knownPins = new HashSet<Pin>(ReferenceEqualityComparer.Instance);
        foreach (var input in graph.Inputs)
            knownPins.Add(input.Input);
        foreach (var gate in allGates)
            knownPins.Add(gate.Output);

        foreach (var gate in allGates)
        {
            for (int i = 0; i < gate.Inputs.Length; i++)
            {
                if (!knownPins.Contains(gate.Inputs[i]))
                    throw new InvalidOperationException(
                        $"Gate '{gate.Name}' input pin {i} is disconnected. Connect all pins before rendering.");
            }
        }

        foreach (var output in graph.Outputs)
        {
            if (!knownPins.Contains(output.Output))
                throw new InvalidOperationException(
                    $"Output '{output.Name}' is disconnected. Connect all outputs before rendering.");
        }

        var outputOwner = new Dictionary<Pin, Gate>(ReferenceEqualityComparer.Instance);
        foreach (var gate in allGates)
            outputOwner[gate.Output] = gate;

        var layerMap = new Dictionary<Gate, int>(ReferenceEqualityComparer.Instance);
        int GetLayer(Gate g)
        {
            if (layerMap.TryGetValue(g, out int cached))
                return cached;

            int layer = 0;
            foreach (var pin in g.Inputs)
            {
                if (outputOwner.TryGetValue(pin, out var upstream) && !ReferenceEquals(upstream, g))
                    layer = Math.Max(layer, GetLayer(upstream) + 1);
            }
            layerMap[g] = layer;
            return layer;
        }

        foreach (var gate in allGates)
            GetLayer(gate);

        int layerCount = allGates.Count == 0 ? 0 : layerMap.Values.Max() + 1;
        var layers = Enumerable.Range(0, layerCount)
            .Select(l => allGates.Where(g => layerMap[g] == l).ToList())
            .ToList();

        int maxRows = layers.Count == 0 ? 0 : layers.Max(l => l.Count);
        var grid = new Gate?[layerCount, maxRows];
        for (int l = 0; l < layerCount; l++)
        {
            for (int r = 0; r < layers[l].Count; r++)
                grid[l, r] = layers[l][r];
        }

        var circuit = new Backend.Core.Circuit(grid, graph.Inputs.ToArray(), graph.Outputs.ToArray());
        circuit.Evaluate();

        var fullPath = Path.IsPathRooted(OutputPath)
            ? OutputPath
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, OutputPath));
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        File.WriteAllText(fullPath, CircuitRenderer.Render(circuit));
        Console.WriteLine($"Rendered circuit SVG to '{fullPath}'.");
    }
}

[CliCommand(Name = "examples", Description = "Run built-in circuit rendering and evaluation examples")]
public class ExamplesCommand
{
    [CliArgument(Description = "Example name: all, all-gates, signal-states, half-adder, full-adder, multiplexer, decoder", Required = false)]
    public string Name { get; set; } = "all";

    public void Run()
    {
        var key = Name.Trim().ToLowerInvariant();
        switch (key)
        {
            case "all":
                AllGatesRenderExample.Run();
                SignalStatesRenderExample.Run();
                HalfAdderEvaluationExample.Run();
                FullAdderRenderExample.Run();
                MultiplexerRenderExample.Run();
                DecoderRenderExample.Run();
                Console.WriteLine("Ran all examples.");
                break;
            case "all-gates":
                AllGatesRenderExample.Run();
                Console.WriteLine("Ran AllGatesRenderExample.");
                break;
            case "signal-states":
                SignalStatesRenderExample.Run();
                Console.WriteLine("Ran SignalStatesRenderExample.");
                break;
            case "half-adder":
                HalfAdderEvaluationExample.Run();
                break;
            case "full-adder":
                FullAdderRenderExample.Run();
                Console.WriteLine("Ran FullAdderRenderExample.");
                break;
            case "multiplexer":
                MultiplexerRenderExample.Run();
                Console.WriteLine("Ran MultiplexerRenderExample.");
                break;
            case "decoder":
                DecoderRenderExample.Run();
                Console.WriteLine("Ran DecoderRenderExample.");
                break;
            default:
                throw new ArgumentException(
                    $"Unknown example '{Name}'. Available: all, all-gates, signal-states, half-adder, full-adder, multiplexer, decoder.");
        }
    }
}
