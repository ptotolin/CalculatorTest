public interface ICalculatorView
{
    event System.Action<string> EventCalculateRequested;
    event System.Action<string> EventInputChanged;
    
    void DisplayResult(string expression, int result);
    void DisplayError(string expression, string error);
    void SetCalculateButtonEnabled(bool enabled);
    void ClearHistory();
}