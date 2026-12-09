using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using CircuitApp.Backend.Gates;

namespace CircuitApp.CLI.Examples;

public static class AllGatesRenderExample
{
    static readonly string RENDER_PATH = ".\\all_gates.svg";

    public static void Run()
    {
        InputComponent inputA = new("A", new("Input", PinType.Input, SignalState.High));
        InputComponent inputB = new("B", new("Input", PinType.Input, SignalState.Low));

        AndGate andGate = new("And", [inputA.Input, inputB.Input]);
        OrGate orGate = new("Or", [inputA.Input, inputB.Input]);
        XorGate xorGate = new("Xor", [inputA.Input, inputB.Input]);
        NandGate nandGate = new("Nand", [inputA.Input, inputB.Input]);
        NorGate norGate = new("Nor", [inputA.Input, inputB.Input]);
        XnorGate xnorGate = new("Xnor", [inputA.Input, inputB.Input]);
        NotGate notGate = new("Not", inputA.Input);
        BufferGate bufferGate = new("Buffer", inputA.Input);

        Gate?[,] gates =
        {
            { andGate, orGate, xorGate, nandGate, norGate, xnorGate, notGate, bufferGate }
        };
        OutputComponent[] outputs = [.. gates.Cast<Gate>().Select((g, i) => new OutputComponent($"Y{i + 1}", g.Output))];

        Circuit circuit = new(gates, [inputA, inputB], outputs);
        circuit.Evaluate();
        File.WriteAllText(RENDER_PATH, CircuitRenderer.Render(circuit));
    }
}