using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopDesc : MonoBehaviour
{
    [SerializeField] private Image preImg;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descText;

    public void SetAll(Sprite img, string name, string desc)
    {
        preImg.gameObject.SetActive(true);
        preImg.sprite = img;
        nameText.text = name;
        descText.text = desc;
    }
}