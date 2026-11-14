// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynDev.Endstack.Lexer;

public class CompilerException(string message, int line, int col, string file, string? howToFix = null) : Exception
{
    public readonly int Line = line;
    public readonly int Col = col;
    public readonly string File = file;
    public readonly string? HowToFix = howToFix;
    public override string Message { get; } = message;

    public override string ToString() => $"CompilerException(Message={Message}, Line={Line}, Col={Col}, File={File}, HowToFix={HowToFix ?? "null"})";
}
