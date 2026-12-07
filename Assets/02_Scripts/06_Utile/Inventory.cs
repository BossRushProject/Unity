using System;
using System.Collections.Generic;

[Serializable]
public struct ItemSave
{
    public ItemSave(int type, int id, int count, bool equiped)
    {
        this.type = type;
        this.id = id;
        this.count = count;
        this.equiped = equiped;
    }
    public int type;
    public int id;
    public int count;
    public bool equiped;
}
public class Inventory
{
    private readonly Dictionary<int, int>[] counts = new Dictionary<int, int>[4];
    private readonly Dictionary<int, bool>[] equips = new Dictionary<int, bool>[4];
    public event Action<ItemType, int> Changed; // 타입, id
    public event Action<ItemType, int, bool> Equiped;

    public Inventory()
    {
        for(int i = 0; i < counts.Length; i++)
        {
            counts[i] = new Dictionary<int, int>();
            equips[i] = new Dictionary<int, bool>();
        }
    }

    public Dictionary<int, int> GetbyType(ItemType type) => counts[(int)type];

    public bool TryGetCountbyId(ItemType type, int id, out int count) => counts[(int)type].TryGetValue(id, out count);

    public int TryGetEquip(ItemType type)
    {
        foreach(KeyValuePair<int, bool> pair in equips[(int)type])
            if(pair.Value)
                return pair.Key;

        return -1;
    }

    public void AddItem(ItemType type, int id, int amount)
    {
        if(amount <= 0) return;
        counts[(int)type][id] = GetCount(type, id) + amount;
        equips[(int)type][id] = false;
        Changed?.Invoke(type, id);
    }

    public bool RemoveItem(ItemType type, int id, int amount)
    {
        if(amount <= 0) return false;

        int current = GetCount(type, id);
        if(amount > current) return false;

        if(amount == current) { counts[(int)type].Remove(id); equips[(int)type].Remove(id); }
        else counts[(int)type][id] = current - amount;

        Changed?.Invoke(type, id);
        return true;
    }

    public void EquipItem(ItemType type, int id)
    {
        if(type == ItemType.MATERIAL) return;

        if(GetCount(type, id) == 0) return;
        if(!equips[(int)type][id]) equips[(int)type][id] = true;
        Equiped?.Invoke(type, id, true);
    }

    public void UnEquipItem(ItemType type, int id)
    {
        if(type == ItemType.MATERIAL) return;

        if(GetCount(type, id) == 0) return;
        
        if(equips[(int)type][id]) equips[(int)type][id] = false;
        Equiped?.Invoke(type, id, false);
    }

    public void SaveInventory(List<ItemSave> result)
    {
        result.Clear();
        for(int i = 0; i < counts.Length; i++)
            foreach(KeyValuePair<int, int> pair in counts[i])
                result.Add(new ItemSave(i, pair.Key, pair.Value, equips[i][pair.Key]));
    }

    public void SaveInventory(ItemType type, List<ItemSave> result)
    {
        result.Clear();
        foreach(KeyValuePair<int, int> pair in counts[(int)type])
            if(pair.Value > 0)
                result.Add(new ItemSave((int)type, pair.Key, pair.Value, equips[(int)type][pair.Key]));
    }

    public void LoadInventory(List<ItemSave> input)
    {
        for(int i = 0; i < counts.Length; i++) counts[i].Clear();

        foreach(ItemSave save in input)
        {
            if(save.count > 0 && save.type < counts.Length && save.type >= 0)
            {
                counts[save.type][save.id] = save.count;
                equips[save.type][save.id] = save.equiped;               
            }
        }
    }

    public int GetCount(ItemType type, int id) => counts[(int)type].TryGetValue(id, out int value) ? value : 0;
}