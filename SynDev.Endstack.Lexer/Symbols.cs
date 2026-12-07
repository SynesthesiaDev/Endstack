namespace SynDev.Endstack.Lexer;

public static class Symbols
{
    public static Token Read(Lexer lexer, int startLine, int startColumn, string file)
    {
        var c = lexer.Current;
        return c switch
        {
            '(' => lexer.Single(TokenType.LeftParen),
            ')' => lexer.Single(TokenType.RightParen),
            '[' => lexer.Single(TokenType.LeftBracket),
            ']' => lexer.Single(TokenType.RightBracket),
            ',' => lexer.Single(TokenType.Comma),
            '"' => lexer.ReadString(),
            '\'' => lexer.ReadChar(),
            '-' => lexer.MatchIfNext('>', TokenType.Arrow, TokenType.Unknown),
            '.' => lexer.MatchIfNext('.', TokenType.VarArgs, TokenType.Unknown),
            '=' when lexer.Peek() == '>' => throw new CompilerException($"Unknown token '=>'", startLine, startColumn, file, "Did you mean to use '->'?"),
            '+' => throw new CompilerException($"Unknown token '+'", startLine, startColumn, file, "Addition is done by calling 'Add' instruction with two numbers in stack"),
            '|' => throw new CompilerException($"Unknown token '|'", startLine, startColumn, file, "*metal pipe sfx*"),
            _ => throw new CompilerException($"Unknown token '{c}'", startLine, startColumn, file)
        };
    }
}
