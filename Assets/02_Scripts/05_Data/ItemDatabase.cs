using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Database/Item", fileName = "ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private ItemSO[] allItem;
    private Dictionary<int, ItemSO>[] maps = null;

    private void OnEnable() => maps = null;

    public bool TryGetValue(ItemType type, int id, out ItemSO item)
    {
        if(maps == null) BuildMap();
        return maps[(int)type].TryGetValue(id, out item);
    }

    private void BuildMap()
    {
        maps = new Dictionary<int, ItemSO>[3];
        for (int i = 0; i < maps.Length; i++)
            maps[i] = new Dictionary<int, ItemSO>();

        for (int i = 0; i < allItem.Length; i++)
        {
            ItemSO so = allItem[i];
            if (so == null) continue;

            if (!maps[(int)so.type].TryAdd(so.id, so))
                Debug.LogError($"[ItemDatabase] ID 중복: {so.type} {so.id} ({so.name})");
        }
    }
}