// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Text;
using Spectre.Console;

namespace SynDev.Endstack.Lexer;

public static class Log
{
    public static void ParsingError(string filePath, int line, int col, string message, string? extraInfo = null)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string location = $"{filePath}:{line}:{col}";

        string fullPath = Path.GetFullPath(filePath).Replace('\\', '/');

        AnsiConsole.MarkupLine($"[red bold]Error:[/] [red]{message}[/]");
        AnsiConsole.MarkupLine($"[grey]  ↪ [Gray58]at [/][blue underline link=file://{fullPath}]{location}[/][/]");
        if (extraInfo != null)
        {
            AnsiConsole.MarkupLine($"[gray]  ↪ [/][Gray58]{extraInfo}[/]");
        }

        Console.WriteLine();
    }

    public static void RuntimeError(string message, string functionName, int instructionIndex, string? howToFix)
    {
        Console.OutputEncoding = Encoding.UTF8;
        // string location = $"{filePath}:{line}:{col}";

        // string fullPath = Path.GetFullPath(filePath).Replace('\\', '/');

        AnsiConsole.MarkupLine($"[red bold]Error:[/] [red]{Markup.Escape(message)}[/]");
        AnsiConsole.MarkupLine($"[grey]  ↪ [Gray58]at [/][blue underline]{Markup.Escape(functionName)}:{instructionIndex}[/][/]");
        if (howToFix != null)
        {
            AnsiConsole.MarkupLine($"[gray]  ↪ [/][Gray58]{Markup.Escape(howToFix)}[/]");
        }

        Console.WriteLine();
    }

    public static void Debugging(string stack, string variables, int instructionIndex, string currentFunction)
    {
        AnsiConsole.MarkupLine($"[Gray85]Debug statement at [blue underline]{currentFunction}:{instructionIndex}[/][/]");
        AnsiConsole.MarkupLine($"[grey]  ↪ [Gray58] Stack: [/][Gray85]{Markup.Escape(stack)}[/][/]");
        AnsiConsole.MarkupLine($"[grey]  ↪ [Gray58] Variables: [/][Gray85]{Markup.Escape(variables)}[/][/]");
    }

    public static void GeneralException(string message)
    {
        Console.OutputEncoding = Encoding.UTF8;

        AnsiConsole.MarkupLine($"[red bold]Error:[/] [red]{message}[/]");
        Console.WriteLine();
    }

    public static void Warning(string message)
    {
        Console.OutputEncoding = Encoding.UTF8;

        AnsiConsole.MarkupLine($"[yellow bold]Warning:[/] [yellow]{message}[/]");
    }


    public static void ServiceTime(string name, long time)
    {
        Console.OutputEncoding = Encoding.UTF8;
        AnsiConsole.MarkupLine($"[Gray66]{name} finished in[/] [Gray85]{time}[/][Gray66]ms[/]");
    }
}
