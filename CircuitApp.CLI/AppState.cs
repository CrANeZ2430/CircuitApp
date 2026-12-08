using CircuitApp.CLI.Services;

namespace CircuitApp.CLI;

public static class AppState
{
    public const string DefaultTarget = "default";

    public static CircuitGraph Graph { get; set; } = new();

    public static string ActiveFilePath => JsonParserService.ResolveFilePath(DefaultTarget);

    public static bool Initialize()
    {
        var path = ActiveFilePath;
        if (!File.Exists(path))
        {
            Graph = new CircuitGraph();
            return false;
        }

        Graph = JsonParserService.DeserializeGraph(DefaultTarget) ?? new CircuitGraph();
        return Graph.Inputs.Count > 0 || Graph.AllGates.Any() || Graph.Outputs.Count > 0;
    }

    public static void Save()
    {
        JsonParserService.SerializeGraph(Graph, DefaultTarget);
    }
}
