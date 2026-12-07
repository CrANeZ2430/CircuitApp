using System.Text.Json.Serialization;
using CircuitApp.CLI.Models.Abstract;
using CircuitApp.CLI.Models.Core;

namespace CircuitApp.CLI.Models.IO;

public class InputObject(
    string name,
    Pin input)
    : Component(name)
{
    public InputObject() : this(string.Empty, new())
    {
    }

    [JsonInclude]
    public Pin Input { get; private set; } = input;
}