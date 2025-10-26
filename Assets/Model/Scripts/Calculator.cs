using System;

namespace Utils.Math
{
    public class Calculator
    {
        private Parser parser;
        
        public bool TryEvaluate(string expression, out int result, out string errorDescription)
        {
            errorDescription = "";
            parser = new Parser(expression);
            try {
                var expr = parser.DoParse();
                result = expr.Evaluate();
            }
            catch (Exception e) {
                errorDescription = e.Message;
                result = -1;
                return false;
            }

            return true;
        }
    }
}
