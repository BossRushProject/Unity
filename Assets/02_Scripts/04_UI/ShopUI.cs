using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [Serializable]
    private struct ItemTab
    {
        public GameObject scroll;
        public RectTransform content;
        public List<ItemSO> items;
        public bool built;
        public ItemType type;
    }

    [SerializeField] private ItemTab[] tabs; // 0 무기 1 방어구 2 장비
    [SerializeField] private RectTransform matContent;
    [SerializeField] private MatRow matPrefab;
    [SerializeField] private ItemRow itemButtonPrefab;
    [SerializeField] private ShopDesc preDesc;
    [SerializeField] private ItemDatabase itemDatabase;
    [SerializeField] private ShopUninter shopUninter;
    private List<MatRow> materials = new List<MatRow>();
    private ItemSO selected;
    private event Action<ItemSO> clickSlot;

    private void Awake()
    {
        clickSlot = OnItem;
        preDesc.Reset();

        for(int i = 0; i < 8; i++)
        {
            materials.Add(Instantiate(matPrefab, matContent));
            materials[i].gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        InventoryManager.inventory.Changed += OnInventoryChanged;
        shopUninter.shopUninter += Reset;    
    }
    private void OnDisable()
    {
        InventoryManager.inventory.Changed -= OnInventoryChanged;
        shopUninter.shopUninter -= Reset;
    }

    private void Reset()
    {
        selected = null;
        foreach(ItemTab tab in tabs)
        {
            tab.scroll.gameObject.SetActive(false);
        }

        foreach(MatRow mat in materials)
        {
            mat.gameObject.SetActive(false);
        }

        preDesc.Reset();
    }

    private void OnInventoryChanged(ItemType type, int id)
    {
        if(selected == null) return;
        if(!itemDatabase.TryGetValue(selected.type, selected.id, out ItemSO item)) return;

        for(int i = 0; i < item.materials.Count; i++)
        {
            MatRow material = null;
            if(i >= materials.Count)
            {
                material = Instantiate(matPrefab, matContent);
                materials.Add(material);
            }
            else
            {
                material = materials[i];
                materials[i].gameObject.SetActive(true);
            }

            if(!InventoryManager.inventory.TryGetCountbyId(ItemType.MATERIAL, item.materials[i].id, out int ownedMat))
                ownedMat = 0;
            material.Set(item.materials[i], ownedMat, item.materialNeed[i]);
        }
    }

    public void Show(int index)
    {
        foreach(ItemTab tab in tabs)
        {
            tab.scroll.gameObject.SetActive(false);
        }

        foreach(MatRow mat in materials)
        {
            mat.gameObject.SetActive(false);
        }
        tabs[index].scroll.gameObject.SetActive(true);

        if(!tabs[index].built) Build(index);
    }

    private void Build(int index)
    {
        ItemTab tab = tabs[index];
        List<ItemSO> items = tab.items;

        for(int i = 0; i < items.Count; i++)
        {
            ItemRow row = Instantiate(itemButtonPrefab, tab.content);
            row.Bind(items[i], clickSlot);
        }
        tabs[index].built = true;
    }

    public void OnItem(ItemSO item)
    {
        selected = item;
        foreach(MatRow mat in materials)
        {
            mat.Clear();
            mat.gameObject.SetActive(false);
        }

        for(int i = 0; i < item.materials.Count; i++)
        {
            MatRow material = null;
            if(i >= materials.Count)
            {
                material = Instantiate(matPrefab, matContent);
                materials.Add(material);
            }
            else
            {
                material = materials[i];
                materials[i].gameObject.SetActive(true);
            }

            if(!InventoryManager.inventory.TryGetCountbyId(ItemType.MATERIAL, item.materials[i].id, out int ownedMat))
                ownedMat = 0;
            material.Set(item.materials[i], ownedMat, item.materialNeed[i]);
        }
        preDesc.SetAll(item.img, item.itemName, item.itemDesc);
    }

    public void OnCraft()
    {
        if(selected == null) return;
        Inventory inv = InventoryManager.inventory;
        int n = selected.materials.Count;

        for (int i = 0; i < n; i++)
        {
            if (inv.GetCount(ItemType.MATERIAL, selected.materials[i].id) < selected.materialNeed[i])
            {
                Debug.Log("재료 부족");
                return;
            }
        }

        for(int i = 0; i < n; i++)
        {
            MaterialSO mat = selected.materials[i];
            int count = selected.materialNeed[i];

            inv.RemoveItem(ItemType.MATERIAL, mat.id, count);
        }

        inv.AddItem(selected.type, selected.id, 1);

    }
}