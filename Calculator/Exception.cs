namespace Calculator.Exceptions;

public class CalcException : Exception
{
    public int Position;
    private string message;
    public override string Message => message;

    public CalcException(string message, int position)
    {
        this.message = message;
        Position = position;
    }
}