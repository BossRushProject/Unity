using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Item", fileName = "item")]
public class ItemSO : ScriptableObject
{
    public int id;
    public Sprite img;
    public List<MaterialSO> materials;
    public List<int> materialNeed;
    public string itemName;
    [TextArea(3, 5)] public string itemDesc;
    public ItemType type;
}