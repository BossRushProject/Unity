using UnityEngine;

public class Shop : InteractiveObject
{
    [SerializeField] private GameObject canvas;

    public override void Interact()
    {
        canvas.SetActive(true);
    }

    public override void UnInteract()
    {
        canvas.SetActive(false);
    }
}
