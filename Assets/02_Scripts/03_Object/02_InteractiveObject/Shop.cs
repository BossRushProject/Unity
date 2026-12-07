using UnityEngine;

public class Shop : InteractiveObject
{
    [SerializeField] private GameObject canvas;
    [SerializeField] private ShopUninter shopUninter;

    public override void Interact()
    {
        if(canvas != null)
            canvas.SetActive(true);
    }

    public override void UnInteract()
    {
        if(shopUninter != null)
            shopUninter.UnInteract();
        if(canvas != null)
            canvas.SetActive(false);
    }
}
