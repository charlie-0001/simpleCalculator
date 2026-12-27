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

            List<Token> orderedTokens = new List<Token>();

            while (true)
            {
                OperatorToken? foundOperator = tokens.Find(f => f is OperatorToken) as OperatorToken;
                if (foundOperator == null) // if there are no operations left then current value = result and break the loop
                { 
                    break; 
                }
                else
                {

                    bool foundPriority = false;
                    int accumulated = 0;
                    int currentIndex;
                    int prevIndex;
                    int nextIndex;

                    bool hasPriority = tokens.Any(u => u.Type == TokenType.Multiply || u.Type == TokenType.Divide);
                    if (hasPriority)
                    {
                        foundPriority = true;
                        currentIndex = tokens.FindIndex(p => (p.Type == TokenType.Multiply || p.Type == TokenType.Divide));
                        prevIndex = currentIndex - 1;
                        nextIndex = currentIndex + 1;

                        if (tokens[currentIndex].Type == TokenType.Multiply)
                        {
                            accumulated = ((IntegerToken)tokens[prevIndex]).value * ((IntegerToken)tokens[nextIndex]).value;
                        }
                        if (tokens[currentIndex].Type == TokenType.Divide)
                        {
                            accumulated = ((IntegerToken)tokens[prevIndex]).value / ((IntegerToken)tokens[nextIndex]).value;
                        }
                        tokens.RemoveAt(nextIndex);
                        tokens.RemoveAt(currentIndex);
                        tokens.RemoveAt(prevIndex);
                        tokens.Insert(prevIndex, new IntegerToken(TokenType.Integer, accumulated));
                    }

                    if (!foundPriority)
                    {
                        if (tokens[1] is OperatorToken t && t.Type == TokenType.Add)
                        {
                            accumulated = ((IntegerToken)tokens[0]).value + ((IntegerToken)tokens[2]).value;
                        }
                        if (tokens[1] is OperatorToken x && x.Type == TokenType.Subtract)
                        {
                            accumulated = ((IntegerToken)tokens[0]).value - ((IntegerToken)tokens[2]).value;
                        }
                        tokens.RemoveAt(2);
                        tokens.RemoveAt(1);
                        tokens.RemoveAt(0);
                        tokens.Insert(0, new IntegerToken(TokenType.Integer, accumulated));
                    }
                }
            }
            Console.WriteLine($"{((IntegerToken)tokens[0]).value}");
        }
    }
}
