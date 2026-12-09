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
