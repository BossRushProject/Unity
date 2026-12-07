using System;

public class PlayerStatus
{
    private readonly ItemSO[] equipped = new ItemSO[3];

    public int maxHp { get; private set; } = 100;
    public int baseDamage { get; private set; }
    public int baseDefense { get; private set; }
    public float damageMulti { get; private set; }
    public float defenseMulti { get; private set; }
    private ItemDatabase itemDatabase;

    public float Damage => baseDamage * (1 + damageMulti);
    public float Defense => baseDefense * (1 + defenseMulti);

    public event Action ChangeStat;

    public void InventoryLoad(Inventory inventory, ItemDatabase itemDatabase)
    {
        for(int i = 0; i < 3; i++)
        {
            this.itemDatabase = itemDatabase;
            int id = inventory.TryGetEquip((ItemType)i);
            if(id < 0) continue;

            itemDatabase.TryGetValue((ItemType)i, id, out equipped[i]);
        }
        UpdateStat();
    }

    public void Equip(ItemType slot, int id)
    {
        itemDatabase.TryGetValue(slot, id, out equipped[(int)slot]);
        UpdateStat();
    }

    public void UnEquip(ItemType slot)
    {
        equipped[(int)slot] = null;
        UpdateStat();
    }

    public ItemSO GetEquipbyType(ItemType slot) => equipped[(int)slot];

    private void UpdateStat()
    {
        maxHp = 100;
        baseDamage = 0;
        baseDefense = 0;
        damageMulti = 0f;
        defenseMulti = 0f;

        for(int i = 0; i < equipped.Length; i++)
        {
            ItemSO item = equipped[i];
            if(item == null) continue;

            maxHp += item.hp;
            baseDamage += item.damage;
            baseDefense += item.defense;
            damageMulti += item.damageMulti;
            defenseMulti += item.defenseMulti;
        }
        ChangeStat?.Invoke();
    }
}