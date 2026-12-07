namespace SynDev.Endstack.Lexer;

public enum TokenType
{
    Int,    // 67
    Float,  // 6.7f
    Short,  // 67s
    Long,   // 67l
    Double, // 6.7
    Bool,   // true
    String, // "67"
    Char,   // 's'
    Byte,   // 1b
    Null,   // null
    Void,   // null
    Any,   // object
    Array,   // Array
    Stream,

    Import, //for later, so you can split files
    FuncReference,
    Variable,
    GlobalVariable,
    Identifier,

    If,
    Else,
    EndIf,
    While,
    Do,
    EndWhile,
    For,
    EndFor,
    Each,
    EndEach,

    LeftBracket,
    RightBracket,
    LeftParen,
    RightParen,
    Arrow,
    Comma,

    True,
    False,

    Return,
    EOF,
    Unknown,
    Comment,
}
