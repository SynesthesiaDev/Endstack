// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.Lexer;

namespace SynDev.Endstack.AST;

public class AstBuilder(List<Token> tokens)
{
    public readonly List<Token> Tokens = tokens;

    private int position;
    private bool atEnd => position >= Tokens.Count;
    public Token Current => position < Tokens.Count ? Tokens[position] : Token.EOF;

    public static AbstractSyntaxTree From(List<Token> tokens)
    {
        try
        {
            return new AstBuilder(tokens).Parse();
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

    public AbstractSyntaxTree Parse()
    {
        List<FuncDefinition> functions = [];
        List<string> imports = [];

        while (!atEnd && Current.Type != TokenType.EOF)
        {
            if (Current.Type == TokenType.LeftBracket && Peek().Type == TokenType.Identifier)
            {
                functions.Add(ReadFunction());
            }
            else if (Current.Type == TokenType.Import)
            {
                imports.Add(AdvanceAndExpect(TokenType.String).Value);
                Advance();
            }
            else
            {
                var found = Current.Type == TokenType.LeftBracket ? Peek() : Current;
                throw new CompilerException(
                    $"Expected function definition or import, got {found.Type} '{found.Value}'",
                    found.Line, found.Col, found.File);
            }
        }

        return new AbstractSyntaxTree(functions, imports);
    }

    public FuncDefinition ReadFunction()
    {
        Advance();
        var funcName = Current.Value;
        List<TypeDef> args = [];

        // We have params
        if (Peek().Type == TokenType.LeftParen)
            args.AddRange(ReadArgs());

        // Read return type(s)
        AdvanceAndExpect(TokenType.Arrow);
        Advance();
        var returnType = TypeDef.NAME_DEFS[Current.Value];
        AdvanceAndExpect(TokenType.RightBracket);

        var instructions = ReadInstructions();

        return new FuncDefinition(funcName, returnType, [.. args], [.. instructions]);
    }

    public List<IInstructionCall> ReadInstructions(Func<Token, bool>? customEval = null)
    {
        var list = new List<IInstructionCall>();

        while (true)
        {
            InstructionParam? param = null;

            Advance();

            if (Current.Type is TokenType.EOF)
            {
                throw new CompilerException("Reached end of file before 'Return' instruction", Current.Line, Current.Col, Current.File, "Add 'Return' at the end!!");
            }

            if (Current.Type is TokenType.Return)
            {
                list.Add(new InstructionCall("Return", null));
                Advance();
                break;
            }

            if (customEval != null)
            {
                var stop = customEval.Invoke(Current);
                if (stop) break;
            }

            if (Current.Type == TokenType.While)
            {
                // read instructions until we hit #Do
                var whileInstructions = ReadInstructions(c => c.Type is TokenType.Do);

                List<IInstructionCall> doInstructions = [];
                if (Current.Type == TokenType.Do)
                {
                    doInstructions.AddRange(ReadInstructions(c => c.Type is TokenType.EndWhile));
                }

                list.Add(new WhileInstructions(whileInstructions, doInstructions));
                continue;
            }

            if (Current.Type == TokenType.For)
            {
                var nextToken = Peek();
                string? variableName = null;

                if (nextToken.Type == TokenType.Variable)
                {
                    variableName = nextToken.Value;
                    Advance();
                }

                var forInstructions = ReadInstructions(c => c.Type is TokenType.EndFor);

                list.Add(new ForInstructions(forInstructions, variableName));
                continue;
            }

            if (Current.Type == TokenType.Each)
            {
                var nextToken = Peek();
                string? variableName = null;

                if (nextToken.Type == TokenType.Variable)
                {
                    variableName = nextToken.Value;
                    Advance();
                }

                var forInstructions = ReadInstructions(c => c.Type is TokenType.EndEach);

                list.Add(new EachInstructions(forInstructions, variableName));
                continue;
            }

            if (Current.Type == TokenType.If)
            {
                // read instructions until we hit #Else or #EndIf
                var thenBranch = ReadInstructions(c => c.Type is TokenType.Else or TokenType.EndIf);

                List<IInstructionCall> elseInstructions = [];
                if (Current.Type == TokenType.Else)
                {
                    elseInstructions.AddRange(ReadInstructions(c => c.Type is TokenType.EndIf));
                }

                list.Add(new ConditionalInstructions(thenBranch, elseInstructions));
                continue;
            }

            var name = ExpectCurrent(TokenType.Identifier).Value;

            // Arg
            var peek = Peek();

            if (TypeDef.ALLOWED_PARAMS.Contains(peek.Type))
            {
                Advance();
                var typeDef = TypeDef.TYPE_DEFS[Current.Type];
                param = new InstructionParam(typeDef, typeDef.TypeFactory.Invoke(Current.Value));
            }

            var call = new InstructionCall(name, param);
            list.Add(call);
        }

        return list;
    }

    public List<TypeDef> ReadArgs()
    {
        AdvanceAndExpect(TokenType.LeftParen);
        List<TypeDef> argTypes = [];
        while (true)
        {
            Advance();
            if (Current.Type is TokenType.EOF or TokenType.RightParen)
            {
                break;
            }
            if(Current.Type is TokenType.Comma) continue;

            ExpectCurrent(TokenType.Identifier);
            argTypes.Add(TypeDef.NAME_DEFS[Current.Value]);
        }

        return argTypes;
    }

    public Token AdvanceAndExpect(TokenType type)
    {
        Advance();

        if (Current.Type != type)

            throw new CompilerException($"Expected {type} but got {Current.Type}", Current.Line, Current.Col, Current.File);

        return Current;
    }

    public Token ExpectCurrent(TokenType type)
    {
        return Current.Type != type ? throw new CompilerException($"Expected {type} but got {Current.Type}", Current.Line, Current.Col, Current.File) : Current;
    }

    public Token Peek(int offset = 1) =>
        position + offset < Tokens.Count
            ? Tokens[position + offset]
            : Token.EOF;

    protected Token Advance()
    {
        Token c = Current;
        position++;
        return c;
    }
}
