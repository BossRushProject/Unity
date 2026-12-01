using UnityEngine;

public class Enter : InteractiveObject
{
    [SerializeField] private GameObject enterCanvas;
    public override void Interact()
    {
        base.Interact();
        enterCanvas.SetActive(true);
    }

    public override void UnInteract()
    {
        base.UnInteract();
        enterCanvas.SetActive(false);
    }
}
