using System.Text.Json;
using System.Text.Json.Serialization;
using CircuitApp.CLI.Models;

namespace CircuitApp.CLI.Services;

public static class JsonParserService
{
    private const string ProjectsRootDir = @"C:\temp";
    private const string GraphFileName = "graph.json";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        ReferenceHandler = ReferenceHandler.Preserve,
        WriteIndented = true
    };

    public static void SerializeGraph(CircuitGraph circuitGraph, string projName)
    {
        ArgumentNullException.ThrowIfNull(circuitGraph);
        ArgumentException.ThrowIfNullOrWhiteSpace(projName);

        var projFilePath = Path.Combine(ProjectsRootDir, projName);
        Directory.CreateDirectory(projFilePath);
        var filePath = Path.Combine(projFilePath, GraphFileName);
        var contents = JsonSerializer.Serialize(circuitGraph, SerializerOptions);
        File.WriteAllText(filePath, contents);
    }

    public static CircuitGraph? DeserializeGraph(string projName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projName);
        
        var projFilePath = Path.Combine(ProjectsRootDir, projName);
        var filePath = Path.Combine(projFilePath, GraphFileName);
        var contents = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<CircuitGraph>(contents, SerializerOptions);
    }
}