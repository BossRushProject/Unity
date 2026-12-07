using UnityEngine;

public class Enter : InteractiveObject
{
    [SerializeField] private GameObject enterCanvas;
    public override void Interact()
    {
        base.Interact();
        if(enterCanvas != null)
            enterCanvas.SetActive(true);
    }

    public override void UnInteract()
    {
        base.UnInteract();
        if(enterCanvas != null)
            enterCanvas.SetActive(false);
    }
}
