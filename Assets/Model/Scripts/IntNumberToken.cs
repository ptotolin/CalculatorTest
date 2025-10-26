using System.Globalization;

namespace Utils.Math
{
    internal sealed class IntNumberToken : IToken
    {
        public string Text { get; }
        public int Value { get; }

        public IntNumberToken(string text)
        {
            Text = text;
            Value = int.Parse(text, CultureInfo.InvariantCulture);
        }
    }
}