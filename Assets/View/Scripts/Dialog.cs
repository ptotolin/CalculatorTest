using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour, IDialog
{
    [Header("UI Elements")]
    [SerializeField] private GameObject dialogPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Button okButton;

    private void OnEnable()
    {
        if (okButton != null)
            okButton.onClick.AddListener(HideAndDestroy);
    }

    private void OnDisable()
    {
        if (okButton != null)
            okButton.onClick.RemoveListener(HideAndDestroy);
    }

    public void Show(string title, string message)
    {
        if (titleText != null) {
            titleText.text = title;
        }

        if (messageText != null) {
            messageText.text = message;
        }

        if (dialogPanel != null) {
            dialogPanel.SetActive(true);
        }
    }

    private void HideAndDestroy()
    {
        if (dialogPanel != null) {
            dialogPanel.SetActive(false);
        }
        
        Destroy(this.gameObject);
    }
}