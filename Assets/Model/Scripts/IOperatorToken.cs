namespace Utils.Math
{
    internal interface IOperatorToken : IToken
    {
        string Text { get; }
        int Priority { get; }
    }
}