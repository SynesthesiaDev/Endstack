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

    Import, //for later, so you can split files
    FuncReference,
    Identifier,



    If,
    Else,
    EndIf,
    While,
    Do,
    EndWhile,
    For,
    EndFor,

    LeftBracket,
    RightBracket,
    LeftParen,
    RightParen,
    Arrow,

    Return,
    EOF,
    Unknown,
    Comment,
}
