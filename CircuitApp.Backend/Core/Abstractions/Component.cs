namespace CircuitApp.Backend.Core.Abstractions;

public abstract class Component(string? name)
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string? Name { get; set; } = name;
}