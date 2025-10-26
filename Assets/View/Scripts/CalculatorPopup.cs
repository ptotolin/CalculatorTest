using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Linq;

public class CalculatorPopup : MonoBehaviour, ICalculatorView
{
    [SerializeField] private Button resultButton;
    [SerializeField] private TextMeshProUGUI expressionPrefab;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Transform content;

    private List<string> expessionHistory = new();
    
    public event Action<string> EventCalculateRequested;
    public event Action<string> EventInputChanged;

    public IReadOnlyList<string> ExpressionHistory => expessionHistory;
    
    public string CurrentExpression { get; private set; }

    private void OnEnable()
    {
        if (resultButton != null) {
            resultButton.onClick.AddListener(() => EventCalculateRequested?.Invoke(GetInputText()));
        }

        if (inputField != null) {
            inputField.onValueChanged.AddListener(OnInputFieldValueChanged);
        }
    }

    private void OnDisable()
    {
        if (resultButton != null)
            resultButton.onClick.RemoveAllListeners();

        if (inputField != null)
            inputField.onValueChanged.RemoveListener(OnInputFieldValueChanged);
    }

    public void Initialize(string expression, List<string> expressionsHistory)
    {
        inputField.text = expression;
        foreach (var expressionString in expressionsHistory) {
            var textObject = Instantiate(expressionPrefab, content);
            textObject.text = expressionString;
        }
        
        CurrentExpression = expression;
        expessionHistory = expressionsHistory;
    }

    public void DisplayResult(string expression, int result)
    {
        var textObject = Instantiate(expressionPrefab, content);
        textObject.text = expression.Replace(" ", "") + "=" + result;
        expessionHistory.Add(textObject.text);
    }

    public void DisplayError(string expression, string error)
    {
        var textObject = Instantiate(expressionPrefab, content);
        textObject.text = expression.Replace(" ", "") + "= ERROR";
        expessionHistory.Add(textObject.text);
    }

    public void SetCalculateButtonEnabled(bool enabled)
    {
        if (resultButton != null)
            resultButton.interactable = enabled;
    }

    public void ClearHistory()
    {
        foreach (Transform child in content) {
            Destroy(child.gameObject);
        }
    }

    private string GetInputText()
    {
        return inputField?.text ?? "";
    }
    
    private void OnInputFieldValueChanged(string value)
    {
        CurrentExpression = value;
        EventInputChanged?.Invoke(value);
    }
}