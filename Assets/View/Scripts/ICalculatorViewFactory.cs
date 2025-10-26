public interface ICalculatorViewFactory
{
    ICalculatorView CreateView();
    void DestroyView(ICalculatorView view);
}