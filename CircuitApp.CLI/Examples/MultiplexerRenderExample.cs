using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using CircuitApp.Backend.Gates;

namespace CircuitApp.CLI.Examples;

public static class MultiplexerRenderExample
{
    static readonly string RENDER_PATH = ".\\multiplexer.svg";

    public static void Run()
    {
        InputComponent inputA = new("A", new("Input", PinType.Input, SignalState.High));
        InputComponent inputB = new("B", new("Input", PinType.Input, SignalState.Low));
        InputComponent inputSelect = new("Sel", new("Input", PinType.Input, SignalState.Low));

        NotGate notGate = new("Not", inputSelect.Input);
        AndGate andGate1 = new("And", [inputA.Input, notGate.Output]);
        AndGate andGate2 = new("And", [inputB.Input, inputSelect.Input]);
        OrGate orGate = new("Or", [andGate1.Output, andGate2.Output]);

        OutputComponent outputY = new("Y", orGate.Output);

        Gate?[,] gates =
        {
            { null, null, notGate },
            { andGate1, andGate2, null },
            { orGate, null, null }
        };
        Circuit circuit = new(gates, [inputA, inputB, inputSelect], [outputY]);
        circuit.Evaluate();
        File.WriteAllText(RENDER_PATH, CircuitRenderer.Render(circuit));
    }
}