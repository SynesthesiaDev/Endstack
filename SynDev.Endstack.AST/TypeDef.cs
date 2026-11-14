// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.Lexer;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.AST;

public record TypeDef(string Name, Func<string, object> TypeFactory)
{
    public TypeDef(string Name) : this(Name, s => s) { }

    public static readonly TypeDef INT = new TypeDef("Int", s => long.Parse(s));
    public static readonly TypeDef FLOAT = new TypeDef("Float", s => float.Parse(s.RemoveSuffix("f")));
    public static readonly TypeDef SHORT = new TypeDef("Short", s => short.Parse(s.RemoveSuffix("s")));
    public static readonly TypeDef DOUBLE = new TypeDef("Double", s => double.Parse(s));
    public static readonly TypeDef LONG = new TypeDef("Long", s => long.Parse(s.RemoveSuffix("l")));
    public static readonly TypeDef BOOL = new TypeDef("Bool", s => bool.Parse(s));
    public static readonly TypeDef STRING = new TypeDef("String", s => s);
    public static readonly TypeDef CHAR = new TypeDef("Char", s => char.Parse(s));
    public static readonly TypeDef BYTE = new TypeDef("Byte", s => byte.Parse(s.RemoveSuffix("b")));
    public static readonly TypeDef NULL = new TypeDef("Null", s => s);
    public static readonly TypeDef VOID = new TypeDef("Void", s => s);
    public static readonly TypeDef FUNC_REFERENCE = new TypeDef("FuncReference", s => s);

    public static readonly TokenType[] ALLOWED_PARAMS =
    [
        TokenType.Int,
        TokenType.Float,
        TokenType.Short,
        TokenType.Long,
        TokenType.Bool,
        TokenType.String,
        TokenType.Char,
        TokenType.Byte,
        TokenType.Null,
        TokenType.Void,
        TokenType.FuncReference,
    ];

    public static readonly Dictionary<TokenType, TypeDef> TYPE_DEFS = new Dictionary<TokenType, TypeDef>()
    {
        { TokenType.Int, INT },
        { TokenType.Float, FLOAT },
        { TokenType.Short, SHORT },
        { TokenType.Long, LONG },
        { TokenType.Bool, BOOL },
        { TokenType.String, STRING },
        { TokenType.Char, CHAR },
        { TokenType.Byte, BYTE },
        { TokenType.Null, NULL },
        { TokenType.Void, VOID },
        { TokenType.FuncReference, FUNC_REFERENCE },
    };

    public static readonly Dictionary<string, TypeDef> NAME_DEFS = new Dictionary<string, TypeDef>()
    {
        { "Int", INT },
        { "Float", FLOAT },
        { "Short", SHORT },
        { "Long", LONG },
        { "Bool", BOOL },
        { "String", STRING },
        { "Char", CHAR },
        { "Byte", BYTE },
        { "Null", NULL },
        { "Void", VOID },
        { "FuncReference", FUNC_REFERENCE },
    };

    public override string ToString() => $"TypeDef(Name={Name})";
}
