using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using CircuitApp.Backend.Gates;

namespace CircuitApp.CLI.Examples;

public static class DecoderRenderExample
{
    static readonly string RENDER_PATH = ".\\decoder.svg";

    public static void Run()
    {
        InputComponent inputA = new("A", new("Input", PinType.Input, SignalState.High));
        InputComponent inputB = new("B", new("Input", PinType.Input, SignalState.Low));

        NotGate notGate1 = new("Not", inputA.Input);
        NotGate notGate2 = new("Not", inputB.Input);

        AndGate andGate1 = new("And", [notGate1.Output, notGate2.Output]);
        AndGate andGate2 = new("And", [inputA.Input, notGate2.Output]);
        AndGate andGate3 = new("And", [notGate1.Output, inputB.Input]);
        AndGate andGate4 = new("And", [inputA.Input, inputB.Input]);

        OutputComponent output1 = new("Y0", andGate1.Output);
        OutputComponent output2 = new("Y1", andGate2.Output);
        OutputComponent output3 = new("Y2", andGate3.Output);
        OutputComponent output4 = new("Y3", andGate4.Output);

        Gate?[,] gates =
        {
            { notGate1, notGate2, null, null },
            { andGate1, andGate2, andGate3, andGate4 }
        };
        Circuit circuit = new(gates, [inputA, inputB], [output1, output2, output3, output4]);
        circuit.Evaluate();
        File.WriteAllText(RENDER_PATH, CircuitRenderer.Render(circuit));
    }
}