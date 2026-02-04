using Calculator.Exceptions;

namespace Calculator.Tokens;

public class Lexer
{
    private int position = 0;
    private string source;
    private void advance() => position++;
    private bool isAtEnd => position == source.Length;
    private char current => source[position];
    private char last => source[position - 1];
    private char next => source[position + 1];

    public Lexer(string source)
    {
        this.source = source;
    }

    public Token[] Tokenize()
    {
        position = 0;
        var tokens = new List<Token>();

        while (!isAtEnd)
        {
            if (char.IsWhiteSpace(current))SkipSpaces();
            if (char.IsDigit(current) || current == ',') tokens.Add(getNumber());
            else if (char.IsLetter(current) || current == '_') throw new CalcException("To do: constants and functions", position);
            else
            {
                var res = getSymbols();
                foreach (var item in res) tokens.Add(item);
            }
        }
        
        tokens.Add(new Token(-1, Types.TokenType.EOF, ""));

        return tokens.ToArray();
    }

    public void SkipSpaces()
    {
        while (!isAtEnd && char.IsWhiteSpace(current)) advance();
    }

    public Token[] getSymbols()
    {
        int start = position;
        string symbol = "";

        while (!isAtEnd && isSymbol)
        {
            symbol += current;
            advance();
        }

        var res = Token.FindInSymbols(symbol);

        if (res == Types.TokenType.Error)
        {
            var list = new List<Token>();
            for(int i = 0; i < symbol.Length; i++)
            {
                var type = Token.FindInSymbols(symbol[i].ToString());
                if (type == Types.TokenType.Error) throw new CalcException("Unknown symbol " + symbol[i], position);
                list.Add(new Token(start + i, type, symbol[i].ToString()));
            }
            return list.ToArray();
        }
        else return new[] {new Token(start, res, symbol)};
    }

    private bool isSymbol => !(current == '_' || char.IsLetterOrDigit(current) || char.IsWhiteSpace(current));

    public Token getNumber()
    {
        int start = position;
        var number = "";
        while(!isAtEnd && (char.IsDigit(current) || current == ','))
        {
            number += current;
            advance();
        }
        return new Token(start, Types.TokenType.Number, number);
    }
}