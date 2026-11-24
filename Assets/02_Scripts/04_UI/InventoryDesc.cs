using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryDesc : MonoBehaviour
{
    [SerializeField] private Image img;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descText;

    public void SetAll(Sprite newImg, string name, string desc)
    {
        img.gameObject.SetActive(true);
        img.sprite = newImg;
        nameText.text = name;
        descText.text = desc;
    }
}