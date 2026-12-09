using System.Xml.Linq;
using CircuitApp.Backend.Core;
using CircuitApp.Backend.Core.Abstractions;
using CircuitApp.Backend.Core.Enums;
using CircuitApp.Backend.Core.IO;

namespace CircuitApp.CLI;

public static class CircuitRenderer
{
    private const int RENDER_MARGIN = 20;

    private const int ROW_GAP = 45, ROW_SPACING = BOX_HEIGHT + ROW_GAP;
    private const int COLUMN_SPACING =
        BOX_WIDTH + 2 * (PIN_BOX_SIZE + WIRE_PADDING) +
        (LANE_COUNT - 1) * BEND_LANE_SPACING;

    private const int BOX_WIDTH = 90, BOX_HEIGHT = 75;
    private const int PIN_BOX_SIZE = 20;
    private const int FONT_SIZE = 20, PIN_FONT_SIZE = PIN_BOX_SIZE * 5 / 6;
    
    private const bool UPPERCASE_NAMES = true;
    private const char LOW_SYMBOL = '0', HIGH_SYMBOL = '1', UNKNOWN_SYMBOL = '?', NONE_SYMBOL = 'X';

    private const int LANE_COUNT = 6;
    private const int BEND_LANE_SPACING = 10, GAP_LANE_SPACING = 4, EXIT_LANE_SPACING = 5;
    private const int WIRE_PADDING = 10;

    private static readonly XNamespace _svg = "http://www.w3.org/2000/svg";

    public static string Render(Circuit circuit)
    {
        int outputColumn = circuit.Gates.GetLength(0) + 1;
        int rowCount = new[] {
            circuit.Gates.GetLength(1),
            circuit.Inputs.Length,
            circuit.Outputs.Length
        }.Max();
        XElement render = new(
            _svg + "svg",
            new XAttribute("width", GetBoxXPos(outputColumn) + BOX_WIDTH + RENDER_MARGIN),
            new XAttribute("height", GetBoxYPos(rowCount - 1) + BOX_HEIGHT + RENDER_MARGIN)
        );
        XElement pinLayer = new(_svg + "g");

        Dictionary<Pin, (int X, int Y, int Lane)> startPins = [];

        for (int row = 0; row < circuit.Inputs.Length; row++)
        {
            InputComponent input = circuit.Inputs[row];

            int boxXPos = GetBoxXPos(0);
            int boxYPos = GetBoxYPos(row);

            DrawBox(render, boxXPos, boxYPos, input.Name);

            startPins[input.Input] = (
                boxXPos + BOX_WIDTH,
                boxYPos + BOX_HEIGHT / 2,
                startPins.Count % LANE_COUNT
            );
        }

        for (int layer = 0; layer < circuit.Gates.GetLength(0); layer++)
        {
            for (int row = 0; row < circuit.Gates.GetLength(1); row++)
            {
                if (circuit.Gates[layer, row] is not Gate gate)
                    continue;

                int boxXPos = GetBoxXPos(layer + 1);
                int boxYPos = GetBoxYPos(row);

                for (int i = 0; i < gate.Inputs.Length; i++)
                {
                    DrawWire(
                        render,
                        pinLayer,
                        startPins[gate.Inputs[i]].X,
                        startPins[gate.Inputs[i]].Y,
                        startPins[gate.Inputs[i]].Lane,
                        boxXPos,
                        boxYPos + BOX_HEIGHT * (i + 1) / (gate.Inputs.Length + 1),
                        gate.Inputs[i].SignalState
                    );
                }

                DrawBox(render, boxXPos, boxYPos, gate.Name);
                
                startPins[gate.Output] = (
                    boxXPos + BOX_WIDTH,
                    boxYPos + BOX_HEIGHT / 2,
                    startPins.Count % LANE_COUNT
                );
            }
        }

        for (int row = 0; row < circuit.Outputs.Length; row++)
        {
            OutputComponent output = circuit.Outputs[row];

            int boxXPos = GetBoxXPos(outputColumn);
            int boxYPos = GetBoxYPos(row);

            DrawWire(
                render,
                pinLayer,
                startPins[output.Output].X,
                startPins[output.Output].Y,
                startPins[output.Output].Lane,
                boxXPos,
                boxYPos + BOX_HEIGHT / 2,
                output.Output.SignalState
            );

            DrawBox(render, boxXPos, boxYPos, output.Name);
        }

        render.Add(pinLayer);

        return render.ToString();
    }

    private static int GetBoxXPos(int column) => RENDER_MARGIN + column * COLUMN_SPACING;

    private static int GetBoxYPos(int row) => RENDER_MARGIN + row * ROW_SPACING;

    private static void DrawBox(
        XElement root,
        int xPos,
        int yPos,
        string? name,
        int fontSize = FONT_SIZE,
        int width = BOX_WIDTH,
        int height = BOX_HEIGHT
    )
    {
        root.Add(
            new XElement(
                _svg + "rect",
                new XAttribute("x", xPos),
                new XAttribute("y", yPos),
                new XAttribute("width", width),
                new XAttribute("height", height),
                new XAttribute("fill", "white"),
                new XAttribute("stroke", "black")
            ),
            new XElement(
                _svg + "text",
                new XAttribute("x", xPos + width / 2),
                new XAttribute("y", yPos + height / 2),
                new XAttribute("text-anchor", "middle"),
                new XAttribute("dominant-baseline", "middle"),
                new XAttribute("font-size", fontSize),
                UPPERCASE_NAMES ? name?.ToUpper() : name
            )
        );
    }

    private static void DrawPinBox(XElement root, int xPos, int pinY, SignalState signalState)
    {
        char value = signalState switch
        {
            SignalState.Low => LOW_SYMBOL,
            SignalState.High => HIGH_SYMBOL,
            SignalState.Unknown => UNKNOWN_SYMBOL,
            _ => NONE_SYMBOL
        };

        DrawBox(
            root,
            xPos,
            pinY - PIN_BOX_SIZE / 2,
            value.ToString(),
            PIN_FONT_SIZE,
            PIN_BOX_SIZE,
            PIN_BOX_SIZE
        );
    }

    private static void DrawWire(
        XElement root,
        XElement pinLayer,
        int startPinX,
        int startPinY,
        int lane,
        int endPinX,
        int endPinY,
        SignalState signalState
    )
    {
        startPinX -= PIN_BOX_SIZE / 2;
        endPinX += PIN_BOX_SIZE / 2;

        string points = $"{startPinX},{startPinY} ";

        int bendX = endPinX - PIN_BOX_SIZE - WIRE_PADDING - lane * BEND_LANE_SPACING;

        if (endPinX - startPinX > COLUMN_SPACING)
        {
            int exitX = startPinX + PIN_BOX_SIZE + WIRE_PADDING + lane * EXIT_LANE_SPACING;
            int gapY = startPinY + BOX_HEIGHT / 2 + WIRE_PADDING + lane * GAP_LANE_SPACING;
            points += $"{exitX},{startPinY} {exitX},{gapY} {bendX},{gapY} ";
        }
        else points += $"{bendX},{startPinY} ";

        points += $"{bendX},{endPinY} {endPinX},{endPinY}";

        root.Add(
            new XElement(_svg + "polyline",
            new XAttribute("points", points),
            new XAttribute("fill", "none"),
            new XAttribute("stroke", "black"))
        );

        DrawPinBox(pinLayer, startPinX, startPinY, signalState);
        DrawPinBox(pinLayer, endPinX - PIN_BOX_SIZE, endPinY, signalState);
    }
}
