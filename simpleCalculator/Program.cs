namespace simpleCalculator
{
    public enum TokenType
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Integer
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter a valid math expression using +, -, *, /, and numbers. \n");
            string userInput = Console.ReadLine() ?? "";

            List<Token> tokens = new List<Token>();

            foreach (char character in userInput) // assign each character a type
            {
                if (!char.IsDigit(character))
                {
                    switch (character)
                    {
                        case '+':
                            tokens.Add(new OperatorToken(TokenType.Add));
                            break;
                        case '-':
                            tokens.Add(new OperatorToken(TokenType.Subtract));
                            break;
                        case '*':
                            tokens.Add(new OperatorToken(TokenType.Multiply));
                            break;
                        case '/':
                            tokens.Add(new OperatorToken(TokenType.Divide));
                            break;
                        default:
                            Console.WriteLine("Passed");
                            break;
                    }
                }
                else
                {
                    tokens.Add(new IntegerToken(TokenType.Integer, character - '0'));
                }
            }


            /*
            foreach (Token token in tokens)
            {
                if (token is OperatorToken t)
                {
                    Console.Write(t.Type);
                }
                if (token is IntegerToken i)
                {
                    Console.Write(i.value);
                }
            }
            */

        }
    }
}
