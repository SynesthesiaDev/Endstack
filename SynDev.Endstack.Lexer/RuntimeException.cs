// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

namespace SynDev.Endstack.Lexer;

public class RuntimeException(string message, string? howToFix = null) : Exception
{
    public readonly string? HowToFix = howToFix;
    public override string Message { get; } = message;

    public override string ToString() => $"RuntimeException(Message={Message}, HowToFix={HowToFix ?? "null"})";
}
