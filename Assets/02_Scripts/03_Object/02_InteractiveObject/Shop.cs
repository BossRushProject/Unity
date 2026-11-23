using UnityEngine;

public class Shop : InteractiveObject
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private ShopUninter shopUninter;

    public override void Interact()
    {
        canvas.SetActive(true);
    }

    public override void UnInteract()
    {
        shopUninter.UnInteract();
        canvas.SetActive(false);
    }
}
