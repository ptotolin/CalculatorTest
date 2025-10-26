using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class MinimalScrollResizer : MonoBehaviour
{
    private const float Epsilon = 0.5f;
    
    [SerializeField] private RectTransform contentRect;    // Content inside Viewport
    [SerializeField] private LayoutElement scrollLayoutEl; // LayoutElement on ScrollView or wrapper
    [SerializeField] private ScrollRect scrollRect;        // ScrollRect component
    [SerializeField] private float maxHeight = 400f;       // Max height before enabling scroll
    [SerializeField] private float minHeight = 0f;         // Optional minimum height

    private float prevMeasured = -1f;

    private void OnEnable()
    {
        ApplyIfNeeded();
    }

    private void Update()
    {
        ApplyIfNeeded();
    }

    private void ApplyIfNeeded()
    {
        if (contentRect == null || scrollLayoutEl == null || scrollRect == null)
            return;

        // Force layout rebuild so measurements are correct
        LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);

        // Get preferred height from layout system
        var measured = LayoutUtility.GetPreferredHeight(contentRect);
        if (measured <= 0f)
            measured = Mathf.Abs(contentRect.sizeDelta.y);

        // Only apply when change is significant to avoid constant rebuilds
        if (Mathf.Abs(measured - prevMeasured) < Epsilon)
            return;

        prevMeasured = measured;

        // Clamp to min/max
        var target = Mathf.Clamp(measured, minHeight, maxHeight);
        
        // Directly set the height of ScrollView RectTransform
        (scrollLayoutEl.GetComponent<RectTransform>()).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, target);

        // // Apply preferred height to LayoutElement so parent layout will adapt
        // scrollLayoutEl.preferredHeight = target;
        
        // Enable vertical scrolling only when content is larger than maxHeight
        scrollRect.vertical = (measured > maxHeight);

        // If scrolling is disabled, optionally ensure content is at top
        if (!scrollRect.vertical)
            contentRect.anchoredPosition = new Vector2(contentRect.anchoredPosition.x, 0f);

        // Force parent rebuild (optional but keeps UI immediate)
        var parent = scrollLayoutEl.transform.parent as RectTransform;
        if (parent != null)
            parent.GetComponent<LayoutElement>().preferredHeight = target + 400;
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollLayoutEl.GetComponent<RectTransform>());

            LayoutRebuilder.ForceRebuildLayoutImmediate(parent);
        
    }
}