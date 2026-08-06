using System.Linq;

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
                    tokens.Add(new IntegerToken(TokenType.Integer, character - '0')); // turns char into integer
                }
            }

            int current = 0;
            int nextNumber;
            int previousNumber;

            while (true)
            {
                OperatorToken? foundOperator = tokens.Find(f => f is OperatorToken) as OperatorToken;
                if (foundOperator == null) // if there are no operations left then current value = result and break the loop
                { 
                    if (tokens[0] is IntegerToken t)
                    {
                        current = t.value;
                    }
                    break; 
                }
                else
                {
                    /* make it so it finds the first instance of mult/division 
                     * then calculates left and right numbers with that operator
                     * then replaces all 3 numbers with that number
                    */
                }

                // 3 + 3 * 4 / 6
            }

            Console.WriteLine($"Your answer is: {current}");
        }
    }
}
