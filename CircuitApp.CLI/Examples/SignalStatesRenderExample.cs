using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using CircuitApp.Backend.Gates;

namespace CircuitApp.CLI.Examples;

public static class SignalStatesRenderExample
{
    static readonly string RENDER_PATH = ".\\signal_states.svg";

    public static void Run()
    {
        InputComponent inputZero = new("Zero", new("Input", PinType.Input, SignalState.Low));
        InputComponent inputOne = new("One", new("Input", PinType.Input, SignalState.High));
        InputComponent inputMaybe = new("Maybe", new("Input", PinType.Input, SignalState.Unknown));
        InputComponent inputEmpty = new("Empty", new("Input", PinType.Input, SignalState.None));

        AndGate andGate1 = new("And", [inputZero.Input, inputMaybe.Input]);
        OrGate orGate1 = new("Or", [inputOne.Input, inputMaybe.Input]);
        AndGate andGate2 = new("And", [inputOne.Input, inputMaybe.Input]);
        OrGate orGate2 = new("Or", [inputOne.Input, inputEmpty.Input]);

        OutputComponent output1 = new("Y1", andGate1.Output);
        OutputComponent output2 = new("Y2", orGate1.Output);
        OutputComponent output3 = new("Y3", andGate2.Output);
        OutputComponent output4 = new("Y4", orGate2.Output);

        Gate?[,] gates = { { andGate1, orGate1, andGate2, orGate2 } };
        Circuit circuit = new(gates, [inputZero, inputOne, inputMaybe, inputEmpty], [output1, output2, output3, output4]);
        circuit.Evaluate();
        File.WriteAllText(RENDER_PATH, CircuitRenderer.Render(circuit));
    }
}