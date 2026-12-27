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

            for (int i = 0; i < userInput.Length; i++) // assign each token a type
            {
                char character = userInput[i];
                if (char.IsWhiteSpace(character)) continue;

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
                            Console.WriteLine($"Invalid character: {character}");
                            return;
                    }
                }
                else
                {
                    int number = 0;
                    while (i < userInput.Length && char.IsDigit(userInput[i]))
                    {
                        number = number * 10 + (userInput[i] - '0');
                        i++;
                    }
                    i--; // step back so the for-loop doesn't skip the next char
                    tokens.Add(new IntegerToken(TokenType.Integer, number));
                }
            }

            if (tokens.Count == 0)
            {
                Console.WriteLine("No expression entered.");
                return;
            }

            while (true)
            {
                OperatorToken? foundOperator = tokens.Find(f => f is OperatorToken) as OperatorToken;
                if (foundOperator == null) // if there are no operations left then current value = result and break the loop
                {
                    break;
                }
                else
                {
                    int accumulated = 0;
                    bool hasPriority = tokens.Any(u => u.Type == TokenType.Multiply || u.Type == TokenType.Divide);
                    int currentIndex = hasPriority
                        ? tokens.FindIndex(p => p.Type == TokenType.Multiply || p.Type == TokenType.Divide)
                        : 1;
                    int prevIndex = currentIndex - 1;
                    int nextIndex = currentIndex + 1;

                    if (prevIndex < 0 || nextIndex >= tokens.Count ||
                        tokens[prevIndex] is not IntegerToken left || tokens[nextIndex] is not IntegerToken right)
                    {
                        Console.WriteLine("Invalid expression.");
                        return;
                    }

                    if (tokens[currentIndex].Type == TokenType.Multiply)
                    {
                        accumulated = left.value * right.value;
                    }
                    else if (tokens[currentIndex].Type == TokenType.Divide)
                    {
                        if (right.value == 0)
                        {
                            Console.WriteLine("Cannot divide by zero.");
                            return;
                        }
                        accumulated = left.value / right.value;
                    }
                    else if (tokens[currentIndex].Type == TokenType.Add)
                    {
                        accumulated = left.value + right.value;
                    }
                    else if (tokens[currentIndex].Type == TokenType.Subtract)
                    {
                        accumulated = left.value - right.value;
                    }

                    tokens.RemoveAt(nextIndex);
                    tokens.RemoveAt(currentIndex);
                    tokens.RemoveAt(prevIndex);
                    tokens.Insert(prevIndex, new IntegerToken(TokenType.Integer, accumulated));
                }
            }
            Console.WriteLine($"{((IntegerToken)tokens[0]).value}");
        }
    }
}
