using UnityEngine;

public class CalculatorViewFactory : ICalculatorViewFactory
{
    private readonly GameObject viewPrefab;
    private readonly Transform parent;

    public CalculatorViewFactory(GameObject viewPrefab, Transform parent)
    {
        this.viewPrefab = viewPrefab;
        this.parent = parent;
    }

    public ICalculatorView CreateView()
    {
        var viewObject = Object.Instantiate(viewPrefab, parent);
        return viewObject.GetComponent<ICalculatorView>();
    }

    public void DestroyView(ICalculatorView view)
    {
        if (view is MonoBehaviour monoBehaviour) {
            Object.Destroy(monoBehaviour.gameObject);
        }
    }
}