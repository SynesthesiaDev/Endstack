// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Globalization;
using SynDev.Endstack.Lexer;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.AST;

public record TypeDef(string Name, Type Type, Func<string, object> TypeFactory)
{
    public TypeDef(string Name, Type type) : this(Name, type, s => s) { }

    public static readonly TypeDef INT = new TypeDef("Int", typeof(long), s => long.Parse(s));
    public static readonly TypeDef FLOAT = new TypeDef("Float", typeof(float), s => float.Parse(s.RemoveSuffix("f"), CultureInfo.InvariantCulture));
    public static readonly TypeDef SHORT = new TypeDef("Short", typeof(short), s => short.Parse(s.RemoveSuffix("s")));
    public static readonly TypeDef DOUBLE = new TypeDef("Double", typeof(double), s => double.Parse(s, CultureInfo.InvariantCulture));
    public static readonly TypeDef LONG = new TypeDef("Long", typeof(long), s => long.Parse(s.RemoveSuffix("l")));
    public static readonly TypeDef BOOL = new TypeDef("Bool", typeof(bool), s => bool.Parse(s));
    public static readonly TypeDef TRUE = new TypeDef("Bool", typeof(bool), s => bool.Parse(s));
    public static readonly TypeDef FALSE = new TypeDef("Bool", typeof(bool), s => bool.Parse(s));
    public static readonly TypeDef STRING = new TypeDef("String", typeof(string), s => s);
    public static readonly TypeDef CHAR = new TypeDef("Char", typeof(char), s => char.Parse(s));
    public static readonly TypeDef BYTE = new TypeDef("Byte", typeof(byte), s => byte.Parse(s.RemoveSuffix("b")));
    public static readonly TypeDef NULL = new TypeDef("Null", typeof(void), s => s);
    public static readonly TypeDef VOID = new TypeDef("Void", typeof(void), s => s);
    public static readonly TypeDef ANY = new TypeDef("Any", typeof(object), s => s);
    public static readonly TypeDef FUNC_REFERENCE = new TypeDef("FuncReference", typeof(void), s => s);
    public static readonly TypeDef VARIABLE = new TypeDef("Variable", typeof(void), s => s);
    public static readonly TypeDef ARRAY = new TypeDef("Array", typeof(object[]), s => s);
    public static readonly TypeDef STREAM = new TypeDef("Stream", typeof(EndstackStream), s => s);

    public static readonly TokenType[] ALLOWED_PARAMS =
    [
        TokenType.Int,
        TokenType.Any,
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
        TokenType.Variable,
        TokenType.True,
        TokenType.False,
        TokenType.Array,
        TokenType.Stream,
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
        { TokenType.Variable, VARIABLE },
        { TokenType.True, TRUE },
        { TokenType.False, FALSE },
        { TokenType.Any, ANY },
        { TokenType.Array, ARRAY },
        { TokenType.Stream, STREAM },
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
        { "Any", ANY },
        { "FuncReference", FUNC_REFERENCE },
        { "Variable", VARIABLE },
        { "Array", ARRAY },
        { "Stream", STREAM },
    };

    public override string ToString() => $"TypeDef(Name={Name})";
}
