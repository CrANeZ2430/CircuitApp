using System.Text.RegularExpressions;
using CircuitApp.CLI.Cli;
using DotMake.CommandLine;
using Spectre.Console;

namespace CircuitApp.CLI;

internal static class Program
{
    private static void RenderCliLogo()
    {
        if (!Console.IsOutputRedirected)
            AnsiConsole.Clear();

        var logoText = new FigletText("CircuitApp-CLI")
            .Color(Color.Cyan1);

        AnsiConsole.Write(
            new Panel(logoText)
                .Header("[bold yellow] v1.0.0 [/]")
                .BorderColor(Color.MediumPurple1)
                .Padding(2, 1, 2, 1)
        );

        Console.WriteLine("\nType \"--help\" to view available commands, or \"exit\" to quit.\n");
    }

    private static int Main(string[] args)
    {
        bool restored = AppState.Initialize();

        if (args.Length > 0)
            return DotMake.CommandLine.Cli.Run<RootCliCommand>(args);

        RenderCliLogo();

        if (restored)
        {
            Console.WriteLine(
                $"Restored circuit from '{AppState.ActiveFilePath}' " +
                $"({AppState.Graph.Inputs.Count} input(s), {AppState.Graph.AllGates.Count()} gate(s), {AppState.Graph.Outputs.Count} output(s)).\n");
        }

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();

            if (line is null)
                break;

            line = line.Trim();

            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
                line.Equals("quit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (line.Equals("help", StringComparison.OrdinalIgnoreCase))
                line = "--help";

            string[] commandArgs = SplitCommandLineArguments(line);

            try
            {
                DotMake.CommandLine.Cli.Run<RootCliCommand>(commandArgs);
            }
            catch (Exception err)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {err.Message}");
                Console.ResetColor();
            }
        }

        return 0;
    }

    private static string[] SplitCommandLineArguments(string commandLine)
    {
        var matches = Regex.Matches(commandLine, @"[\""].+?[\""]|[^ ]+");
        var list = new List<string>();

        foreach (Match match in matches)
            list.Add(match.Value.Trim('"'));

        return list.ToArray();
    }
}
