using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Item", fileName = "item")]
public class ItemSO : ScriptableObject
{
    [Header("아이템 필수")]
    public int id;
    public Sprite img;
    public List<MaterialSO> materials;
    public List<int> materialNeed;
    public string itemName;

    [Header("아이템 스탯")]
    public int hp;
    public int damage;
    public int defense;
    public float damageMulti;
    public float defenseMulti;
    public bool equiped;

    [TextArea(3, 5)] public string itemDesc;
    public ItemType type;
}