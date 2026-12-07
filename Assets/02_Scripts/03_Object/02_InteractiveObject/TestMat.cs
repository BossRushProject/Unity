using UnityEngine;

public class TestMat : InteractiveObject
{
    [SerializeField] private InventoryInteractEvent inventoryEvent;
    [SerializeField] private MaterialSO mat;

    public override void Interact()
    {
        inventoryEvent.MaterialAdded(mat, 1);
        gameObject.SetActive(false);
    }

    public override void UnInteract()
    {
        
    }
}
