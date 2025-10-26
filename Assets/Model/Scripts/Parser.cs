using System;

namespace Utils.Math
{
    /// <summary>
    /// Works only with expressions that are ints
    /// </summary>
    internal class Parser
    {
        private IToken current;
        private readonly Tokenizer tokenizer;

        public Parser(string text)
        {
            tokenizer = new Tokenizer(text);
        }

        public Expr<int> DoParse()
        {
            current = tokenizer.Next();
            
            var node = ParseNumber();

            while (current is PlusToken)
            {
                if (current is PlusToken)
                {
                    Consume<PlusToken>();
                    var right = ParseNumber();
                    node = new BinaryIntsAdd(node, right);
                }
            }

            return node;
        }
        
        private Expr<int> ParseNumber()
        {
            if (current is IntNumberToken num)
            {
                Consume<IntNumberToken>();
                return new ConstantInt(num.Value);
            }

            throw new Exception($"Unexpected token {current?.GetType().Name ?? "null"} in ParseNumber");
        }
        
        private void Consume<T>() where T : IToken
        {
            if (current is T)
                current = tokenizer.Next();
            else
                throw new Exception($"Expected token {typeof(T).Name}, got {current?.GetType().Name ?? "null"}");
        }
    }
}