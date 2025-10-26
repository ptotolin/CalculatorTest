using UnityEngine;

public class DialogFactory : IDialogFactory
{
    private readonly GameObject dialogPrefab;
    private readonly Transform parent;

    public DialogFactory(GameObject dialogPrefab, Transform parent)
    {
        this.dialogPrefab = dialogPrefab;
        this.parent = parent;
    }

    public IDialog CreateDialog()
    {
        GameObject dialogObject = Object.Instantiate(dialogPrefab, parent);
        return dialogObject.GetComponent<IDialog>();
    }
}