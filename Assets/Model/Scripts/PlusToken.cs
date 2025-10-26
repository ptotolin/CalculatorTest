namespace Utils.Math
{
    internal class PlusToken : IOperatorToken
    {
        public string Text => "+";
        public int Priority => 1;
    }
}