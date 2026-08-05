public enum TokenType
{
    Add, 
    Subtract,
    Multiply,
    Divide,
    Integer
}

abstract class Token
{
    public TokenType Type;
    
    public Token(TokenType type)
    {
        this.Type = type;
    }
}

class OperatorToken : Token
{
   public OperatorToken(TokenType type) : base(type)
    {
    
    }
}

class IntegerToken : Token
{
    public int value;
    public IntegerToken(TokenType type, int value) : base(type)
    {
        this.value = value;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please enter a valid math expression using +, -, *, /, and numbers. \n");
        string userInput = Console.ReadLine() ?? "";

        List<Token> tokens = new List<Token>();

        foreach (char character in userInput)
        {
            switch (character)
            {
                if (!char.IsDigit(character))
                {
                switch (character)
                {
                    case '+':
                        OperatorToken newToken = new OperatorToken(TokenType.Add);
                        tokens.Add(newToken);
                        break;
                    case '-':
                        OperatorToken newToken = new OperatorToken(TokenType.Subtract);
                        tokens.Add(newToken);
                        break;
                    case '*':
                        Console.WriteLine("a");
                        break;
                    case '/':
                        Console.WriteLine("a");
                        break;
                    default:
                        Console.WriteLine("Passed");
                        break;
                }
            }
        }
    }
}
