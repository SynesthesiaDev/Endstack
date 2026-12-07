using System.Text;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.Lexer;

public class Lexer(string source, string file)
{
    private int position;
    private int line = 1;
    private int col = 1;

    private static readonly List<char> allowed_identifier_chars = ['*', '#', ':', '_', '$'];

    private bool atEnd => position >= source.Length;
    public char Current => position < source.Length ? source[position] : '\0';


    public static List<Token> From(string source, string file)
    {
        try
        {
            var lexer = new Lexer(source, file);
            return lexer.Tokenize();
        }
        catch (Exception exception)
        {
            if (exception is CompilerException compEx)
            {
                Log.ParsingError(compEx.File, compEx.Line, compEx.Col, compEx.Message, compEx.HowToFix);
            }
            else
            {
                Log.GeneralException(exception.Message);
            }

            Environment.Exit(exception.HResult);
            throw;
        }
    }

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();

        while (true)
        {
            SkipWhitespaceAndComments();
            int startLine = line, startCol = col;
            var startPos = position;
            char c = Current;

            if (atEnd)
            {
                tokens.Add(new Token(TokenType.EOF, string.Empty, line, col, file));
                break;
            }

            Token token = c switch
            {
                _ when char.IsLetter(c) || allowed_identifier_chars.Contains(c) => ReadIdentifier(),
                _ when char.IsDigit(c) || c == '-' && char.IsDigit(Peek()) => ReadNumber(),
                _ => Symbols.Read(this, startLine, startCol, file)
            };

            if (startPos == position)
            {
                throw new CompilerException($"Failed to tokenize token '{Current}'", line, col, file);
            }

            tokens.Add(token);
        }

        return tokens;
    }


    protected Token ReadNumber()
    {
        int startLine = line;
        int startCol = col;
        int start = position;
        var hasDecimal = false;
        var isNegative = false;

        if (Current == '-')
        {
            Advance();
        }

        if (Current == '0' && (Peek() == 'b' || Peek() == 'B'))
        {
            if (isNegative)
                throw new CompilerException("byte cannot be negative", line, col, file, "Make the value positive or make the number integer");

            Advance();
            Advance();
            while (Current is '0' or '1' or '_') Advance();
            return new Token(TokenType.Byte, source[start..position].Replace("_", ""), line, col, file);
        }

        AdvanceUntilNonDigitOrDelimiter();

        if (Current == '.' && char.IsDigit(Peek()))
        {
            Advance();
            hasDecimal = true;
            AdvanceUntilNonDigitOrDelimiter();
        }

        TokenType type;
        if (Current is 'l' or 'L')
        {
            type = TokenType.Long;
            Advance();
        }
        else if (Current is 'f' or 'F')
        {
            type = TokenType.Float;
            Advance();
        }
        else if (Current is 'd' or 'D')
        {
            type = TokenType.Double;
            Advance();
        }
        else type = hasDecimal ? TokenType.Double : TokenType.Int;

        var final = source[start..position].Replace("_", "");

        return new Token(type, final, line, col, file);
    }

    protected void AdvanceUntilNonDigitOrDelimiter()
    {
        while (char.IsDigit(Current) || Current == '_') Advance();
    }

    protected Token ReadIdentifier()
    {
        int startLine = line;
        int startCol = col;
        int start = position;

        while (!atEnd && isLetterOrDigitOrAllowedIdentifierSymbol(Current)) Advance();
        var text = source[start..position];
        var tokenType = TokenType.Identifier;


        var precededByBracket = start > 0 && (source[start - 1] is '[' or '*');
        var isPrivFunctionCall = text.StartsWith("*_");

        if (text.StartsWith('*'))
        {
            text = text.RemovePrefix("*");
            tokenType = TokenType.FuncReference;
        }

        if (text.StartsWith('_') && !precededByBracket && !isPrivFunctionCall)
        {
            tokenType = TokenType.Variable;
        }
        if (text.StartsWith('$') && !precededByBracket && !isPrivFunctionCall)
        {
            tokenType = TokenType.Variable;
        }

        tokenType = text switch
        {
            "#If" => TokenType.If,
            "#Else" => TokenType.Else,
            "#EndIf" => TokenType.EndIf,
            "#While" => TokenType.While,
            "#Do" => TokenType.Do,
            "#EndWhile" => TokenType.EndWhile,
            "#For" => TokenType.For,
            "#EndFor" => TokenType.EndFor,
            "#Each" => TokenType.Each,
            "#EndEach" => TokenType.EndEach,
            "Return" => TokenType.Return,
            "import" => TokenType.Import,
            "True" => TokenType.True,
            "False" => TokenType.False,
            _ => tokenType
        };

        var token = new Token(tokenType, text, startLine, startCol, file);
        return token;
    }

    public Token Single(TokenType type)
    {
        int startCol = col;
        int startLine = line;
        char c = Advance();
        return new Token(type, c.ToString(), startLine, startCol, file);
    }

    public Token MatchIfNext(char ifNext, TokenType yes, TokenType no)
    {
        int startCol = col;
        int startLine = line;

        char current = Current;
        char next = Peek();
        Advance();

        if (next == ifNext)
        {
            Advance();
            return new Token(yes, current + next.ToString(), startLine, startCol, file);
        }

        return new Token(no, current.ToString(), startLine, startCol, file);
    }

    // UTILS

    public char Peek(int offset = 1) =>
        position + offset < source.Length
            ? source[position + offset]
            : '\0';

    protected char Advance()
    {
        char c = Current;
        position++;
        if (c == '\n')
        {
            line++;
            col = 1;
        }
        else col++;

        return c;
    }

    protected void SkipWhitespaceAndComments()
    {
        while (!atEnd)
        {
            if (char.IsWhiteSpace(Current))
            {
                Advance();
            }
            else if (Current == '/' && Peek() == '/')
            {
                while (!atEnd && Current != '\n') Advance();
            }
            else
            {
                break;
            }
        }
    }

    public Token ReadChar()
    {
        var startLine = line;
        var startColumn = col;

        Advance(); //'

        if (atEnd) throw new CompilerException($"Unterminated char literal", startLine, startColumn, file, "Close it with ' silly");

        char c = Advance();
        if (c == '\\')
        {
            c = Advance() switch
            {
                'n' => '\n',
                't' => '\t',
                'r' => '\r',
                '0' => '\0',
                '\\' => '\\',
                '\'' => '\'',
                var other => throw new CompilerException($"Invalid escape '\\{other}'", startLine, startColumn, file, @"Valid escapes are \n, \t, \r, \0, \\ and \'")
            };
        }

        if (Current != '\'')
            throw new CompilerException($"Unterminated char literal", startLine, startColumn, file, "Close it with ' silly");
        Advance(); // '

        return new Token(TokenType.Char, c.ToString(), startLine, startColumn, file);
    }

    public Token ReadString()
    {
        var startLine = line;
        var startColumn = col;

        Advance();

        var sb = new StringBuilder();

        while (true)
        {
            if (atEnd) throw new CompilerException($"Unterminated string literal", startLine, startColumn, file, "Close it with \" silly");
            if (Current == '"')
            {
                Advance();
                break;
            }

            if (Current == '\\')
            {
                Advance();
                var escape = Current;
                sb.Append(escape switch
                {
                    'n' => '\n',
                    't' => '\t',
                    'r' => '\r',
                    '\\' => '\\',
                    '"' => '"',
                    '0' => '\0',
                    var other => throw new CompilerException($"Invalid escape '\\{other}'", startLine, startColumn, file, @"Valid escapes are \n, \t, \r, \0, \\ and \'")
                });
                Advance();
                continue;
            }

            sb.Append(Advance());
        }

        return new Token(TokenType.String, sb.ToString(), startLine, startColumn, file);
    }

    private static bool isLetterOrDigitOrAllowedIdentifierSymbol(char c) => char.IsLetterOrDigit(c) || allowed_identifier_chars.Contains(c);
    private static bool isLetterOrAllowedIdentifierSymbol(char c) => char.IsLetter(c) || allowed_identifier_chars.Contains(c);
}
