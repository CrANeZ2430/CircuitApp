using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.IO;

namespace CircuitApp.Backend.Core;

public class Circuit(
    Gate?[,] gates,
    InputComponent[] inputs,
    OutputComponent[] outputs
)
{
    public Gate?[,] Gates { get; private set; } = gates;
    public InputComponent[] Inputs { get; private set; } = inputs;
    public OutputComponent[] Outputs { get; private set; } = outputs;

    public void Evaluate()
    {
        for (int layer = 0; layer < Gates.GetLength(0); layer++)
        {
            for (int row = 0; row < Gates.GetLength(1); row++)
                Gates[layer, row]?.Evaluate();
        }
    }
}