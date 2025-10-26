using System;
using UnityEngine;
using Utils.Math;

public class CalculatorPresenter : IDisposable
{
    private readonly ICalculatorViewFactory viewFactory;
    private readonly IDialogFactory dialogFactory;
    private readonly Calculator calculator;

    private ICalculatorView view;

    public CalculatorPresenter(ICalculatorViewFactory viewFactory, IDialogFactory dialogFactory)
    {
        this.viewFactory = viewFactory;
        this.dialogFactory = dialogFactory;
        this.calculator = new Calculator();
        
        view = viewFactory.CreateView();
        SubscribeToViewEvents();
    }
    
    public void Dispose()
    {
        UnSubscribeFromEvents();
        
        viewFactory.DestroyView(view);
        view = null;
    }

    private void HandleCalculateRequest(string expression)
    {
        if (string.IsNullOrEmpty(expression.Trim())) {
            view.DisplayError(expression, "Empty expression");
            var dialog = dialogFactory.CreateDialog();
            dialog.Show("Error", "Please check expression you've just entered");
            return;
        }

        if (calculator.TryEvaluate(expression, out int result, out string errorDescription)) {
            Debug.Log($"Calculated successfully! Result is: {result}");
            view.DisplayResult(expression, result);
        }
        else {
            Debug.LogWarning($"Calculation failed. Error: {errorDescription}");
            view.DisplayError(expression, errorDescription);
            var dialog = dialogFactory.CreateDialog();
            dialog.Show("Error", "Please check expression you've just entered");
        }
    }

    private void HandleInputChanged(string input)
    {
        var isValidInput = !string.IsNullOrEmpty(input.Trim());
        view.SetCalculateButtonEnabled(isValidInput);
    }
    
    private void SubscribeToViewEvents()
    {
        if (view != null) {
            view.EventCalculateRequested += HandleCalculateRequest;
            view.EventInputChanged += HandleInputChanged;
        }
    }

    private void UnSubscribeFromEvents()
    {
        if (view != null) {
            view.EventCalculateRequested -= HandleCalculateRequest;
            view.EventInputChanged -= HandleInputChanged;
        }
    }
}