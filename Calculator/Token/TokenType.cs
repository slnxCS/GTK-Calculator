namespace Calculator.Tokens.Types;

public enum TokenType
{
    Number,
    Identifier,
    Plus,
    Minus,
    Multiply,
    Divide,
    EOF,
    OpenParenthesis,
    CloseParenthesis,
    Error
}