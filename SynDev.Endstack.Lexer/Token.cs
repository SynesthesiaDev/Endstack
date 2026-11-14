namespace SynDev.Endstack.Lexer;

public record Token(TokenType Type, string Value, int Line, int Col, string File)
{
    public static readonly Token EOF = new Token(TokenType.EOF, "\0", 0, 0, string.Empty);
}
