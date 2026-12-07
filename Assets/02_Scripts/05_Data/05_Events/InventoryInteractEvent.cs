using System;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryInteractEvent", menuName = "SO/Event/InventoryInteractEvent")]
public class InventoryInteractEvent : ScriptableObject
{
    public event Action<ItemSO, int> OnItemAdded;
    public event Action<MaterialSO, int> OnMaterialAdded;

    public void ItemAdded(ItemSO data, int amount) => OnItemAdded?.Invoke(data, amount);
    public void MaterialAdded(MaterialSO data, int amount) => OnMaterialAdded?.Invoke(data, amount);
} 