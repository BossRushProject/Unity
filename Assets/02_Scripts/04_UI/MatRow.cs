using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MatRow : MonoBehaviour
{
    public MaterialSO existence;
    public TMP_Text matText;
    public TMP_Text countText;
    public Image matImg;
    public int owned;

    public void Clear()
    {
        matText.text = "";
        matImg.sprite = null;
        existence = null;
        countText.text = "0/0";
        owned = 0;
    }

    public void Set(MaterialSO matData, int owned, int count)
    {
        existence = matData;
        matText.text = matData.matName;
        matImg.sprite = matData.matImg;
        this.owned = owned;
        countText.SetText("{0:0}/{1:0}", (float)owned, (float)count);
    }
}