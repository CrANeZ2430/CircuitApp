using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using CircuitApp.Backend.Gates;

namespace CircuitApp.CLI.Examples;

public static class FullAdderRenderExample
{
    static readonly string RENDER_PATH = ".\\full_adder.svg";

    public static void Run()
    {
        InputComponent inputA = new("A", new("Input", PinType.Input, SignalState.Low));
        InputComponent inputB = new("B", new("Input", PinType.Input, SignalState.High));
        InputComponent inputCIn = new("C In", new("Input", PinType.Input, SignalState.Low));

        XorGate xorGate1 = new("Xor", [inputA.Input, inputB.Input]);
        AndGate andGate1 = new("And", [inputA.Input, inputB.Input]);

        XorGate xorGate2 = new("Xor", [xorGate1.Output, inputCIn.Input]);
        AndGate andGate2 = new("And", [xorGate1.Output, inputCIn.Input]);

        OrGate orGate = new("Or", [andGate1.Output, andGate2.Output]);

        OutputComponent outputS = new("S", xorGate2.Output);
        OutputComponent outputCOut = new("C Out", orGate.Output);

        Gate?[,] gates =
        {
            { xorGate1, andGate1 },
            { xorGate2, andGate2 },
            { null, orGate }
        };
        Circuit circuit = new(gates, [inputA, inputB, inputCIn], [outputS, outputCOut]);
        circuit.Evaluate();
        File.WriteAllText(RENDER_PATH, CircuitRenderer.Render(circuit));
    }
}
