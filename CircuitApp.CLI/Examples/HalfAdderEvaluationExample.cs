using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using CircuitApp.Backend.Gates;

namespace CircuitApp.CLI.Examples;

public static class HalfAdderEvaluationExample
{
    public static void Run()
    {
        #region Setup, Initial Values
        InputComponent inputA = new("A", new("Input", PinType.Input, SignalState.Low));
        Console.WriteLine($"Initially, let {inputA.Name} be {inputA.Input.SignalState}.");
        InputComponent inputB = new("B", new("Input", PinType.Input, SignalState.Low));
        Console.WriteLine($"Initially, let {inputB.Name} be {inputB.Input.SignalState}.");

        XorGate xorGate = new("Xor", [inputA.Input, inputB.Input]);
        string xorInputsPrinted = string.Join(", ", xorGate.Inputs.Select(i => i.SignalState));
        Console.WriteLine($"There shall be a {xorGate.Name} gate with inputs of {xorInputsPrinted}.");
        AndGate andGate = new("And", [inputA.Input, inputB.Input]);
        string andInputsPrinted = string.Join(", ", andGate.Inputs.Select(i => i.SignalState));
        Console.WriteLine($"There shall be an {andGate.Name} gate with inputs of {andInputsPrinted}.");

        OutputComponent outputS = new("S", xorGate.Output);
        Console.WriteLine($"Before evaluating, {outputS.Name} is {outputS.Output.SignalState}.");

        OutputComponent outputC = new("C", andGate.Output);
        Console.WriteLine($"Before evaluating, {outputC.Name} is {outputC.Output.SignalState}.");

        Gate?[,] gates = { { xorGate, andGate } };
        Circuit circuit = new(gates, [inputA, inputB], [outputS, outputC]);
        EvaluateAndPrint();
        #endregion

        #region Carry
        Console.WriteLine("\nNow, let's try getting a carry out.");

        inputA.Input.SignalState = SignalState.High;
        Console.WriteLine($"Let {inputA.Name} be {inputA.Input.SignalState}.");
        inputB.Input.SignalState = SignalState.High;
        Console.WriteLine($"Let {inputB.Name} be {inputB.Input.SignalState}.");

        EvaluateAndPrint();
        #endregion

        #region Sum
        Console.WriteLine("\nNow, let's try getting a sum.");

        inputA.Input.SignalState = SignalState.Low;
        Console.WriteLine($"Let {inputA.Name} be {inputA.Input.SignalState}.");
        inputB.Input.SignalState = SignalState.High;
        Console.WriteLine($"Let {inputB.Name} be {inputB.Input.SignalState}.");

        EvaluateAndPrint();
        #endregion

        #region Undefined
        Console.WriteLine("\nNow, let's try setting an unknown input.");

        inputA.Input.SignalState = SignalState.Unknown;
        Console.WriteLine($"Let {inputA.Name} be {inputA.Input.SignalState}.");
        inputB.Input.SignalState = SignalState.Low;
        Console.WriteLine($"Let {inputB.Name} be {inputB.Input.SignalState}.");

        EvaluateAndPrint();

        Console.WriteLine($"Notice: {outputC.Name} is {outputC.Output.SignalState}. " +
            $"That's because one {inputA.Input.SignalState} input does not matter " +
            $"when evaluating AND gate with another input being {inputB.Input.SignalState}.");
        #endregion

        void EvaluateAndPrint()
        {
            circuit.Evaluate();
            Console.WriteLine($"After evaluating, {outputS.Name} is {outputS.Output.SignalState}.");
            Console.WriteLine($"After evaluating, {outputC.Name} is {outputC.Output.SignalState}.");
        }
    }
}