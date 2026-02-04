using Calculator.Tokens.Types;

namespace Calculator.Tokens;

public class Token
{
    public int Position; 
    public TokenType Type;
    public string Lexeme;

    public Token(int position, TokenType type, string lexeme)
    {
        Position = position;
        Type = type;
        Lexeme = lexeme;
    }

    public static TokenType FindInSymbols(string lexeme)
    {
        switch (lexeme)
        {
            case "+": return TokenType.Plus; 
            case "-": return TokenType.Minus; 
            case "*": return TokenType.Multiply; 
            case "/": return TokenType.Divide; 
            case "(": return TokenType.OpenParenthesis; 
            case ")": return TokenType.CloseParenthesis; 
            default : return TokenType.Error;
        }
    }

    public Token(int position, string lexeme)
    {
        Position = position;
        Lexeme = lexeme;
        Type = FindInSymbols(lexeme);
    }
}