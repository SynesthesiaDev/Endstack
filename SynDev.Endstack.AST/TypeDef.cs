// Copyright (c) 2026 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using SynDev.Endstack.Lexer;

namespace SynDev.Endstack.AST;

public record TypeDef(string Name, Type Type)
{
    public static readonly TypeDef INT = new TypeDef("Int", typeof(long));
    public static readonly TypeDef FLOAT = new TypeDef("Float", typeof(float));
    public static readonly TypeDef SHORT = new TypeDef("Short", typeof(short));
    public static readonly TypeDef DOUBLE = new TypeDef("Double", typeof(double));
    public static readonly TypeDef LONG = new TypeDef("Long", typeof(long));
    public static readonly TypeDef BOOL = new TypeDef("Bool", typeof(bool));
    public static readonly TypeDef TRUE = new TypeDef("Bool", typeof(bool));
    public static readonly TypeDef FALSE = new TypeDef("Bool", typeof(bool));
    public static readonly TypeDef STRING = new TypeDef("String", typeof(string));
    public static readonly TypeDef CHAR = new TypeDef("Char", typeof(char));
    public static readonly TypeDef BYTE = new TypeDef("Byte", typeof(byte));
    public static readonly TypeDef NULL = new TypeDef("Null", typeof(void));
    public static readonly TypeDef VOID = new TypeDef("Void", typeof(void));
    public static readonly TypeDef ANY = new TypeDef("Any", typeof(object));
    public static readonly TypeDef FUNC_REFERENCE = new TypeDef("FuncReference", typeof(void));
    public static readonly TypeDef VARIABLE = new TypeDef("Variable", typeof(void));
    public static readonly TypeDef ARRAY = new TypeDef("Array", typeof(object[]));
    public static readonly TypeDef STREAM = new TypeDef("Stream", typeof(EndstackStream));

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
        { "Stream", STREAM }
    };

    public override string ToString() => $"TypeDef(Name={Name})";
}
