using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Serializable]
    private struct Tab
    {
        public GameObject scroll;
        public RectTransform content;
    }

    [SerializeField] private Tab[] tabs; // 0: weapon, 1: armor, 2: gear, 3: material
    [SerializeField] private InventoryItem itemPrefab;
    [SerializeField] private ItemDatabase itemDatabase;
    [SerializeField] private MaterialDatabase matDatabase;
    [SerializeField] private InventoryDesc descBoard;
    [SerializeField] private GameObject board;

    private readonly List<ItemSave> owned = new List<ItemSave>();   // 재사용 버퍼
    private List<InventoryItem>[] pools;                              // 탭별 슬롯 풀
    private bool[] dirty;
    public int current = -1;
    private Action<ItemSO> itemClicked;
    private Action<MaterialSO> matClicked;

    private void Start()
    {
        descBoard.gameObject.SetActive(false);

        itemClicked = OnItemClick;
        matClicked = OnMatClick;

        pools = new List<InventoryItem>[tabs.Length];
        dirty = new bool[tabs.Length];
        for (int i = 0; i < tabs.Length; i++)
        {
            pools[i] = new List<InventoryItem>();
            dirty[i] = true;                       // 처음 열 때는 무조건 채움
        }
    }

    private void OnEnable() => InventoryManager.inventory.Changed += OnInventoryChanged;
    private void OnDisable() => InventoryManager.inventory.Changed -= OnInventoryChanged;

    public void Show(int index)
    {
        foreach(Tab tab in tabs)
        {
            tab.scroll.gameObject.SetActive(false);
        }
        tabs[index].scroll.gameObject.SetActive(true);

        if(dirty[index]) Refill(index);
        current = index;
    }

    private void OnInventoryChanged(ItemType type, int id)
    {
        int tab = (int)type;
        dirty[tab] = true;
        if(tab == current) Refill(tab);
    }

    private void Refill(int index)
    {
        ItemType type = (ItemType)index;
        InventoryManager.inventory.SaveInventory(type, owned);
        List<InventoryItem> pool = pools[index];

        int shown = 0;
        for (int i = 0; i < owned.Count; i++)
        {
            if (shown >= pool.Count)                                           // 부족할 때만 생성
                pool.Add(Instantiate(itemPrefab, tabs[index].content));

            if(index == 3)
                if(matDatabase.TryGetValue(owned[i].id, out MaterialSO mat) && owned[i].count > 0)
                    pool[shown].BindMaterial(mat, owned[i].count, matClicked);
                else
                {
                    return;
                }

            else
                if (itemDatabase.TryGetValue(type, owned[i].id, out ItemSO item) && owned[i].count > 0)
                    pool[shown].BindItem(item, owned[i].count, itemClicked);

            pool[shown].gameObject.SetActive(true);
            shown++;
        }

        for (int i = shown; i < pool.Count; i++)
            pool[i].gameObject.SetActive(false);                               // 남는 슬롯은 숨기기만

        dirty[index] = false;
    }

    private void OnItemClick(ItemSO so)
    {
        descBoard.gameObject.SetActive(true);
        descBoard.SetAll(so.img, so.itemName, so.itemDesc);
    }

    private void OnMatClick(MaterialSO so)
    {
        descBoard.gameObject.SetActive(true);
        descBoard.SetAll(so.matImg, so.matName, so.matDesc);
    }

    public void OnClose()
    {
        board.SetActive(false);
    }
}