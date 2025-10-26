using System;

namespace Utils.Math
{
    internal class Tokenizer
    {
        private readonly string _input;
        private int _pos;

        public Tokenizer(string input)
        {
            _input = input;
        }

        public IToken Next()
        {
            SkipSpaces();

            if (_pos >= _input.Length)
                return null;

            char c = _input[_pos];

            if (char.IsDigit(c)) {
                int start = _pos;
                while (_pos < _input.Length && char.IsDigit(_input[_pos])) {
                    _pos++;
                }

                return new IntNumberToken(_input.Substring(start, _pos - start));
            }

            _pos++;
            return c switch
            {
                '+' => new PlusToken(),
                _ => throw new Exception($"Unexpected character '{c}'")
            };
        }

        private void SkipSpaces()
        {
            while (_pos < _input.Length && char.IsWhiteSpace(_input[_pos])) {
                _pos++;
            }
        }
    }
}