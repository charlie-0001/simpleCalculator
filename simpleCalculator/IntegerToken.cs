namespace simpleCalculator
{
    internal class IntegerToken : Token
    {
        public int value;
        public IntegerToken(TokenType type, int value) : base(type)
        {
            this.value = value;
        }
    }
}
