namespace Calculator.Parser.AST;

public abstract class AST
{
    public int Position;

    public AST(int position) => Position = position;
}

public abstract class Expression : AST
{
    public Expression(int position) : base(position) {}
}

public class NumberExpression : Expression
{
    public readonly double Number;

    public NumberExpression(double number, int position) : base(position) => Number = number;

    public NumberExpression(string number, int position) : base(position) => Number = double.Parse(number.Replace('.', ','));
}

public class BinaryExpression : Expression
{
    public readonly Expression Left;
    public readonly string Op;
    public readonly Expression Right;

    public BinaryExpression(Expression left, string op, Expression right, int position) : base(position)
    {
        Left = left;
        Op = op;
        Right = right;
    }
}