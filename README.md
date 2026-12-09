# CircuitApp

CircuitApp is a .NET 10 command-line application for building, connecting, evaluating, saving, loading, and visually rendering digital logic circuits.

The solution has two projects:

- `CircuitApp.Backend` contains the circuit model, pins, signal states, inputs, outputs, and logic gates.
- `CircuitApp.CLI` provides the interactive command-line interface, JSON persistence, SVG rendering, and built-in examples.

## Features

- Build circuits with `AND`, `OR`, `NOT`, `XOR`, `NAND`, `NOR`, `XNOR`, and `BUFFER` gates
- Add named inputs and outputs
- Connect inputs and gate outputs to gate inputs or circuit outputs
- Evaluate circuits using `Low`, `High`, `Unknown`, and `None` signal states
- Inspect the circuit and signal values in formatted CLI tables
- Save and load circuits as JSON
- Render fully connected circuits as SVG diagrams
- Run built-in examples for gates, signal states, adders, multiplexers, and decoders

## Requirements

- .NET SDK 10.0 or newer
- Windows, Linux, or macOS

## Build

From the repository root:

```sh
dotnet restore
dotnet build
```

## Run

Start the interactive CLI:

```sh
dotnet run --project CircuitApp.CLI
```

You can also run one command directly:

```sh
dotnet run --project CircuitApp.CLI -- --help
```

## CLI example

```text
add-input A
add-input B
add-gate AND --name And1
connect A And1 --pin 0
connect B And1 --pin 1
add-output Y
connect And1 Y
set-input A High
set-input B High
eval
show
render
```

The default render output is `circuit.svg`. You can choose another path:

```text
render full-adder.svg
```

All circuit input pins must be connected and all outputs must be connected before SVG rendering.

## Commands

| Command | Description |
| --- | --- |
| `add-input <name>` | Add a circuit input |
| `set-input <name> Low/High`| Set input low or high|Unknown|None>` | Set an input signal state |
| `delete-input <name>` | Remove an input |
| `add-gate <type> --name <name>` | Add a gate; `--inputs` sets the pin count |
| `delete-gate <name>` | Remove a gate |
| `add-output <name>` | Add a circuit output |
| `delete-output <name>` | Remove an output |
| `connect <source> <target>` | Connect a source to a gate input or output |
| `show` | Display circuit components and states as tables |
| `eval` | Evaluate all gates and outputs |
| `save <target>` | Save to a project name or JSON file path |
| `load <target>` | Load from a project name or JSON file path |
| `render [path]` | Render the circuit to SVG |
| `examples [name]` | Run a built-in example |
| `clear` | Clear the current circuit |

Use `dotnet run --project CircuitApp.CLI -- <command> --help` for command-specific options.

## Persistence

The CLI restores the default circuit when it starts.

- Projects saved by name are stored under `%USERPROFILE%/.circuitapp/projects/<name>/graph.json` on Windows.
- Saving or loading an explicit path stores or reads that JSON file directly.
- The default project is named `default`.

## Examples

Run all built-in examples:

```text
examples
```

Or run one example:

```text
examples all-gates
examples signal-states
examples half-adder
examples full-adder
examples multiplexer
examples decoder
```

The rendering examples write SVG files in the current working directory.

## UML

See the the [SVG UML diagram](docs/uml/circuit-class-diagram.svg).

## Project structure

```text
CircuitApp/
├── CircuitApp.Backend/
│   └── Core/
│       ├── Abstractions/
│       ├── IO/
│       ├── Enums/
│       └── Circuit.cs
└── CircuitApp.CLI/
    ├── Commands/
    ├── Examples/
    ├── Services/
    ├── CircuitGraph.cs
    └── CircuitRenderer.cs
```

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE).
