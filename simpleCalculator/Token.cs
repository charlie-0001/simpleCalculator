namespace simpleCalculator
{
    internal abstract class Token
    {
        public TokenType Type;

        public Token(TokenType type)
        {
            this.Type = type;
        }
    }
}
