using System;
using UnityEngine;
using Utils.Math;

public class CalculatorTest : MonoBehaviour
{
    [SerializeField] private string expression;
    
    private Calculator calculator;

    private void Awake()
    {
        calculator = new Calculator();
        Debug.Log($"Expression: {expression}");
        if (calculator.TryEvaluate(expression, out var result, out var errorDescription)) {
            Debug.Log($"Calculated successfully! Result is: {result}");
        }
        else {
            Debug.LogError($"Something went wrong. Error: {errorDescription}");
        }
    }
}
