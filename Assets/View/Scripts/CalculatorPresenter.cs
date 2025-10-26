using System;
using System.Linq;
using UnityEngine;
using Utils.Math;

public class CalculatorPresenter : IDisposable
{
    private const string SaveKey = "calculatorSaveKey";
    
    private readonly ICalculatorViewFactory viewFactory;
    private readonly IDialogFactory dialogFactory;
    private readonly ISaver<CalculatorData> calculatorSaver;
    private readonly Calculator calculator;

    private ICalculatorView view;
    private CalculatorData data;

    public CalculatorPresenter(
        ICalculatorViewFactory viewFactory, 
        IDialogFactory dialogFactory, 
        ISaver<CalculatorData> calculatorSaver)
    {
        this.viewFactory = viewFactory;
        this.dialogFactory = dialogFactory;
        this.calculatorSaver = calculatorSaver;
        this.calculator = new Calculator();

        data = calculatorSaver.Load(SaveKey);
        if (data == null) {
            data = new CalculatorData();
            data.ExpressionsHistory = new();
            calculatorSaver.Save(SaveKey, data);
        }
        
        view = viewFactory.CreateView();
        view.Initialize(data.LastExpression, data.ExpressionsHistory);
        SubscribeToViewEvents();
    }
    
    public void Dispose()
    {
        data.LastExpression = view.CurrentExpression;
        data.ExpressionsHistory = view.ExpressionHistory.ToList();
        calculatorSaver.Save(SaveKey, data);
        
        UnSubscribeFromEvents();
        
        //viewFactory.DestroyView(view);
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