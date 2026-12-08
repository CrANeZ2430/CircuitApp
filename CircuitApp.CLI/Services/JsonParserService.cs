using System.Text.Json;
using System.Text.Json.Serialization;

namespace CircuitApp.CLI.Services;

public static class JsonParserService
{
    private const string GraphFileName = "graph.json";

    private static string ProjectsRootDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".circuitapp",
        "projects");

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        ReferenceHandler = ReferenceHandler.Preserve,
        WriteIndented = true
    };

    public static string ResolveFilePath(string projectOrPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectOrPath);

        if (projectOrPath.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ||
            projectOrPath.Contains(Path.DirectorySeparatorChar) ||
            projectOrPath.Contains(Path.AltDirectorySeparatorChar))
        {
            return Path.GetFullPath(projectOrPath);
        }

        return Path.Combine(ProjectsRootDir, projectOrPath, GraphFileName);
    }

    public static string SerializeGraph(CircuitGraph circuitGraph, string projectOrPath)
    {
        ArgumentNullException.ThrowIfNull(circuitGraph);

        var filePath = ResolveFilePath(projectOrPath);
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var contents = JsonSerializer.Serialize(circuitGraph, SerializerOptions);
        File.WriteAllText(filePath, contents);
        return filePath;
    }

    public static CircuitGraph? DeserializeGraph(string projectOrPath)
    {
        var filePath = ResolveFilePath(projectOrPath);
        var contents = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<CircuitGraph>(contents, SerializerOptions);
    }
}
