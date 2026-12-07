using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class InventorySaveData
{
    public List<ItemSave> inventory = new List<ItemSave>();
}

public static class InventorySaveService
{
    private static readonly InventorySaveData buffer = new InventorySaveData();
    private static string inventoryPath => Path.Combine(Application.persistentDataPath, "inventory.json");

    public static void Save(Inventory inventory)
    {
        inventory.SaveInventory(buffer.inventory);

        string temp = inventoryPath + ".tmp";
        File.WriteAllText(temp, JsonUtility.ToJson(buffer));
        if(File.Exists(inventoryPath)) File.Delete(inventoryPath);
        File.Move(temp, inventoryPath);
    }

    public static void Load(Inventory inventory)
    {
        string tmp = inventoryPath + ".tmp";
        if(!File.Exists(inventoryPath) && File.Exists(tmp)) File.Move(tmp, inventoryPath);
        if(!File.Exists(inventoryPath)) return;

        try
        {
            InventorySaveData save = JsonUtility.FromJson<InventorySaveData>(File.ReadAllText(inventoryPath));
            inventory.LoadInventory(save.inventory);
        }
        catch (Exception e)
        {
            Debug.LogError($"[Save] 불러오기 실패 : {e.Message}");
            string corrupt = inventoryPath + ".corrupt";
            if (File.Exists(corrupt)) File.Delete(corrupt);
            File.Move(inventoryPath, corrupt);
        }
    }
}