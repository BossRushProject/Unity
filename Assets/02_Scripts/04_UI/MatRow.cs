using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MatRow : MonoBehaviour
{
    public TMP_Text matText;
    public TMP_Text countText;
    public Image matImg;

    public void Clear()
    {
        matText.text = "";
        matImg.sprite = null;
    }

    public void Set(MaterialSo matData, int count)
    {
        matText.text = matData.matName;
        matImg.sprite = matData.matImg;
        int owned = 0;
        countText.SetText("{0:0}/{1:0}", (float)owned, (float)count);
    }
}