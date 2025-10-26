namespace Utils.Math
{
    internal sealed class BinaryIntsAdd : Expr<int>
    {
        private readonly Expr<int> _left;
        private readonly Expr<int> _right;
        public BinaryIntsAdd(Expr<int> left, Expr<int> right)
        {
            _left = left;
            _right = right;
        }
        
        public override int Evaluate()
        {
            return checked(_left.Evaluate() + _right.Evaluate());
        }
    }
}