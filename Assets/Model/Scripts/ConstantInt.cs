namespace Utils.Math
{
    internal sealed class ConstantInt : Expr<int>
    {
        private readonly int _value;
        public ConstantInt(int value) => _value = value;
        public override int Evaluate() => _value;
    }
}