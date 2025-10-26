using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class CalculatorPopup : MonoBehaviour, ICalculatorView
{
    [SerializeField] private Button resultButton;
    [SerializeField] private TextMeshProUGUI expressionPrefab;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Transform content;

    public event Action<string> EventCalculateRequested;
    public event Action<string> EventInputChanged;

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
    
    private void OnInputFieldValueChanged(string value)
    {
        EventInputChanged?.Invoke(value);
    }

    public void DisplayResult(string expression, int result)
    {
        var textObject = Instantiate(expressionPrefab, content);
        textObject.text = expression.Replace(" ", "") + "=" + result;
    }

    public void DisplayError(string expression, string error)
    {
        var textObject = Instantiate(expressionPrefab, content);
        textObject.text = expression.Replace(" ", "") + "= ERROR";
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
}

/*
    [SerializeField] private Button resultButton;
    [SerializeField] private TextMeshProUGUI expressionPrefab;
   [SerializeField] private TMP_InputField inputField;
   [SerializeField] private Transform content;
 
    private Calculator calculator;

   private void OnEnable()
   {
       if (resultButton != null) {
           resultButton.onClick.AddListener(OnResultClick);
       }

       if (inputField != null) {
           inputField.onValueChanged.AddListener(OnInputFieldValueChanged);
       }
   }

   private void OnDisable()
   {
       if (resultButton != null) {
           resultButton.onClick.RemoveListener(OnResultClick);

           if (inputField != null) {
               inputField.onValueChanged.RemoveListener(OnInputFieldValueChanged);
           }
       }
   }

   private void OnInputFieldValueChanged(string text)
   {
       resultButton.interactable = !string.IsNullOrEmpty(text.Trim());
   }

   private void OnResultClick()
   {
       var expression = RetrieveInputString();
       var textObject = Instantiate(expressionPrefab, content);
       if (PerformCalculation(expression, out var result)) {
           textObject.text = expression.Replace(" ", "") + "=" + result;
       }
       else {
           textObject.text = expression.Replace(" ", "") + "=" + "ERROR";
       }
   }

   private string RetrieveInputString()
   {
       if (inputField != null) {
           return inputField.text;
       }

       return "";
   }

   private bool PerformCalculation(string expression, out int result)
   {
       calculator = new Calculator();
       if (calculator.TryEvaluate(expression, out result, out var errorDescription)) {
           Debug.Log($"Calculated successfully! Result is: {result}");
           return true;

       }

       result = -1;
       Debug.LogWarning($"Something went wrong. Error: {errorDescription}");
       return false;
   }
 */