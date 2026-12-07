using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private InventoryInteractEvent interactEvent;
    public static Inventory inventory { get; private set; } = new Inventory();
    private bool dirty = false;

    private void Awake()
    {
        InventorySaveService.Load(inventory);
        interactEvent.OnItemAdded += ItemAdd;
        interactEvent.OnMaterialAdded += MaterialAdd;
        inventory.Changed += InventoryChanged;
    }

    private void OnDestroy()
    {
        InventorySaveService.Save(inventory);
        interactEvent.OnItemAdded -= ItemAdd;
        interactEvent.OnMaterialAdded -= MaterialAdd;
        inventory.Changed -= InventoryChanged;
    }

    private void ItemAdd(ItemSO data, int amount) => inventory.AddItem(data.type, data.id, amount);
    private void MaterialAdd(MaterialSO data, int amount) => inventory.AddItem(ItemType.MATERIAL, data.id, amount);
    private void InventoryChanged(ItemType type, int id) => dirty = true;

    public void SaveInventory()
    {
        if(!dirty) return;
        InventorySaveService.Save(inventory);
        dirty = false;
    }

    private void OnApplicationPause(bool paused) { if (paused) SaveInventory(); }
    private void OnApplicationQuit() => SaveInventory();
}