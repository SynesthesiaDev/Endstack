// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Globalization;
using SynDev.Endstack.Lexer;
using Synesthesia.Utils.Extensions;

namespace SynDev.Endstack.AST;

public static class Literals
{
    public static readonly Dictionary<TokenType, (TypeDef Type, Func<string, object> Parse)> TABLE = new()
    {
        { TokenType.Int, (TypeDef.INT, s => long.Parse(s)) },
        { TokenType.Float, (TypeDef.FLOAT, s => float.Parse(s.RemoveSuffix("f"), CultureInfo.InvariantCulture)) },
        { TokenType.Short, (TypeDef.SHORT, s => short.Parse(s.RemoveSuffix("s"), CultureInfo.InvariantCulture)) },
        { TokenType.Double, (TypeDef.DOUBLE, s => double.Parse(s, CultureInfo.InvariantCulture)) },
        { TokenType.Bool, (TypeDef.BOOL, s => bool.Parse(s)) },
        { TokenType.True, (TypeDef.TRUE, s => bool.Parse(s)) },
        { TokenType.False, (TypeDef.FALSE, s => bool.Parse(s)) },
        { TokenType.String, (TypeDef.STRING, s => s) },
        { TokenType.Char, (TypeDef.CHAR, s => char.Parse(s)) },
        { TokenType.Byte, (TypeDef.BYTE, s => byte.Parse(s.RemoveSuffix("b"))) },
        { TokenType.Null, (TypeDef.NULL, s => s) },
        { TokenType.Void, (TypeDef.VOID, s => s) },
        { TokenType.Any, (TypeDef.ANY, s => s) },
        { TokenType.FuncReference, (TypeDef.FUNC_REFERENCE, s => s) },
        { TokenType.Variable, (TypeDef.VARIABLE, s => s) },
        { TokenType.Array, (TypeDef.ARRAY, s => s) },
        { TokenType.Stream, (TypeDef.STREAM, s => s) },
    };
}
