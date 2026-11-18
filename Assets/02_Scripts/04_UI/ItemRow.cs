using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ItemRow : MonoBehaviour
{
    [SerializeField] private Button button;
    private ItemSO itemData;
    private Action<ItemSO> onClicked;
    private UnityAction clickHandler;
    public TMP_Text itemText;

    private void Awake()
    {
        clickHandler = HandleClick;
        button.onClick.AddListener(clickHandler);
    }

    private void OnDestroy() => button.onClick.RemoveListener(clickHandler);

    public void Bind(ItemSO item, Action<ItemSO> clicked)
    {
        itemData = item;
        onClicked = clicked;
        itemText.text = item.itemName;
    }

    private void HandleClick() => onClicked?.Invoke(itemData);
}