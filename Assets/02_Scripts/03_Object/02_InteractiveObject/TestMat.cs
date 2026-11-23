using UnityEngine;

public class TestMat : InteractiveObject
{
    public override void Interact()
    {
        InventoryManager.inventory.AddItem(ItemType.MATERIAL, 0, 1);
        gameObject.SetActive(false);
    }

    public override void UnInteract()
    {
        
    }
}
