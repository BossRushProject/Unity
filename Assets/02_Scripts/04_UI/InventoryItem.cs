using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text itemText;
    [SerializeField] private TMP_Text countText;
    private ItemSO itemData;
    private MaterialSO materialData;
    private Action<ItemSO> itemClick;
    private Action<MaterialSO> materialClick;
    private UnityAction clickHandler;

    private void Awake()
    {
        clickHandler = HandleClick;
        button.onClick.AddListener(clickHandler);
    }

    public void BindItem(ItemSO item, int count, Action<ItemSO> click)
    {
        itemData = item;
        itemClick = click;
        itemText.text = item.itemName;
        countText.text = count.ToString();
        materialClick = null;
    }

    public void BindMaterial(MaterialSO mat, int count, Action<MaterialSO> click)
    {
        materialData = mat;
        materialClick = click;
        itemText.text = mat.matName;
        countText.text = count.ToString();
        itemClick = null;
    }

    private void HandleClick()
    {
        itemClick?.Invoke(itemData);
        materialClick?.Invoke(materialData);
    }
}