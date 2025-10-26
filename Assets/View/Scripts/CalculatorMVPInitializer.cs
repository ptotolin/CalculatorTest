using UnityEngine;

public class CalculatorMVPInitializer : MonoBehaviour
{
    [SerializeField] private GameObject calculatorViewPrefab;
    [SerializeField] private GameObject dialogPrefab;
    [SerializeField] private Canvas uiCanvas;
    
    private CalculatorPresenter presenter;

    private void Start()
    {
        InitializeMVP();
    }

    private void InitializeMVP()
    {
        var viewFactory = new CalculatorViewFactory(calculatorViewPrefab, uiCanvas.transform);
        var dialogFactory = new DialogFactory(dialogPrefab, uiCanvas.transform);
        
        presenter = new CalculatorPresenter(viewFactory, dialogFactory);
    }

    private void OnDestroy()
    {
        presenter?.Dispose();
    }
}