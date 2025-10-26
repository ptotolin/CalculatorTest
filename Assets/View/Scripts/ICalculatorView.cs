using System.Collections.Generic;

public interface ICalculatorView
{
    event System.Action<string> EventCalculateRequested;
    event System.Action<string> EventInputChanged;

    IReadOnlyList<string> ExpressionHistory { get; }
    string CurrentExpression { get; }
    
    void Initialize(string expression, List<string> expressionsHistory);
    void DisplayResult(string expression, int result);
    void DisplayError(string expression, string error);
    void SetCalculateButtonEnabled(bool enabled);
    void ClearHistory();
}