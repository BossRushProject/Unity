using System.Collections.Generic;
using UnityEngine;

public enum ItemType
{
    WEAPON,
    ARMOR,
    GEAR
}

[CreateAssetMenu(menuName = "SO/Item", fileName = "item")]
public class ItemSO : ScriptableObject
{
    public List<MaterialSo> materials;
    public List<int> materialNeed;
    public string itemName;
    public ItemType type;
}