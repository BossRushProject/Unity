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

    public void Reset()
    {
        preImg.sprite = null;
        preImg.gameObject.SetActive(false);

        nameText.text = "아이템의 이름";
        nameText.gameObject.SetActive(false);
        
        descText.text = "아이템의 설명";
        descText.gameObject.SetActive(false);
    }
}