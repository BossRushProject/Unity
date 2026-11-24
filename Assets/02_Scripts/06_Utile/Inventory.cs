using System;
using System.Collections.Generic;

public struct ItemSave
{
    public ItemSave(int type, int id, int count)
    {
        this.type = type;
        this.id = id;
        this.count = count;
    }
    public int type;
    public int id;
    public int count;
}
public class Inventory
{
    private readonly Dictionary<int, int>[] counts = new Dictionary<int, int>[4];
    public event Action<ItemType, int> Changed; // 타입, id

    public Inventory()
    {
        for(int i = 0; i < counts.Length; i++)
            counts[i] = new Dictionary<int, int>();
    }

    public Dictionary<int, int> GetbyType(ItemType type) => counts[(int)type];

    public bool TryGetCountbyId(ItemType type, int id, out int count) => counts[(int)type].TryGetValue(id, out count);

    public void AddItem(ItemType type, int id, int amount)
    {
        if(amount <= 0) return;
        counts[(int)type][id] = GetCount(type, id) + amount;
        Changed?.Invoke(type, id);
    }

    public void RemoveItem(ItemType type, int id, int amount)
    {
        if(amount <= 0) return;

        int current = GetCount(type, id);
        int result = current - amount;
        if(result < 0) result = 0;

        counts[(int)type][id] = result;
        Changed?.Invoke(type, id);
    }

    public void SaveInventory(List<ItemSave> result)
    {
        result.Clear();
        for(int i = 0; i < counts.Length; i++)
            foreach(KeyValuePair<int, int> pair in counts[i])
                result.Add(new ItemSave(i, pair.Key, pair.Value));
    }

    public void SaveInventory(ItemType type, List<ItemSave> result)
    {
        result.Clear();
        foreach(KeyValuePair<int, int> pair in counts[(int)type])
            if(pair.Value > 0)
                result.Add(new ItemSave((int)type, pair.Key, pair.Value));
    }

    public void LoadInventory(List<ItemSave> input)
    {
        for(int i = 0; i < counts.Length; i++) counts[i].Clear();

        foreach(ItemSave save in input)
        {
            if(save.count > 0 && save.type < counts.Length)
                counts[save.type][save.id] = save.count;
        }
    }

    public int GetCount(ItemType type, int id) => counts[(int)type].TryGetValue(id, out int value) ? value : 0;
}