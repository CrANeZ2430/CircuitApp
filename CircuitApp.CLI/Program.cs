using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;
using CircuitApp.Backend.Gates;

#region Setup, Initial Values
InputComponent inputA = new("A", new("Input", PinType.Input, SignalState.Low));
Console.WriteLine($"Initially, let A be {inputA.Input.SignalState}.");
InputComponent inputB = new("B", new("Input", PinType.Input, SignalState.Low));
Console.WriteLine($"Initially, let B be {inputB.Input.SignalState}.");

XorGate xorGate = new("Xor", [inputA.Input, inputB.Input]);
AndGate andGate1 = new("And", [inputA.Input, inputB.Input]);

OutputComponent outputS = new("S", xorGate.Output);
Console.WriteLine($"Before evaluating, {outputS.Name} is {outputS.Output.SignalState}.");

OutputComponent outputC = new("C", andGate1.Output);
Console.WriteLine($"Before evaluating, {outputC.Name} is {outputC.Output.SignalState}.");
#endregion

EvaluateAndPrint();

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
    xorGate.Evaluate();
    Console.WriteLine($"After evaluating, {outputS.Name} is {outputS.Output.SignalState}.");
    andGate1.Evaluate();
    Console.WriteLine($"After evaluating, {outputC.Name} is {outputC.Output.SignalState}.");
}