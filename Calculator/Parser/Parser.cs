using Calculator.Exceptions;
using Calculator.Parser.AST;
using Calculator.Tokens;
using Calculator.Tokens.Types;

namespace Calculator.Parser;

public sealed class Parser
{
    private int position;
    private void advance() => position++;
    private Token current => tokens[position];
    private Token last => tokens[position - 1];
    private Token next => tokens[position + 1];
    private readonly Token[] tokens;

    private bool match(TokenType expected, out int pos)
    {
        if (current.Type == expected)
        {
            pos = current.Position;
            advance();
            return true;
        }
        pos = -1;
        return false;
    }

    private Token consume(TokenType expected, string errorMsg)
    {
        if (current.Type == expected)
        {
            var res = current;
            advance();
            return res;
        }
        else throw new CalcException(errorMsg, current.Position);
    }

    private Expression parseExpression()
    {
        return parsePlusMinus();
    }

    private Expression parsePlusMinus()
    {
        var expr = parseMultiplyDivide();

        var pos = 0;

        while(match(TokenType.Plus, out pos) || match(TokenType.Minus, out pos))
        {
            var op = last.Lexeme;
            var right = parseMultiplyDivide();
            expr = new BinaryExpression(expr, op, right, pos);
        }

        return expr;
    }

    private Expression parseMultiplyDivide()
    {
        var expr = parsePrimary();

        var pos = 0;

        while(match(TokenType.Multiply, out pos) || match(TokenType.Divide, out pos))
        {
            var op = last.Lexeme;
            var right = parsePrimary();
            expr = new BinaryExpression(expr, op, right, pos);
        }

        return expr;
    }

    private Expression parsePrimary()
    {
        switch (current.Type)
        {
            case TokenType.Number:
                {
                    advance();
                    return new NumberExpression(last.Lexeme, last.Position);
                }
            case TokenType.OpenParenthesis:
                {
                    advance();
                    var expr = parseExpression();
                    if (position + 1 != tokens.Length) consume(TokenType.CloseParenthesis, "Expected closing parenthesis");
                    return expr;
                }
        }
        throw new CalcException("Expected expression", last.Position);
    }

    public Expression[] Parse()
    {
        position = 0;
        var exprs = new List<Expression>();

        while(!match(TokenType.EOF, out _))
        {
            exprs.Add(parseExpression());
        }

        return exprs.ToArray();
    }

    public Parser(Token[] tokens)
    {
        this.tokens = tokens;
    }
}