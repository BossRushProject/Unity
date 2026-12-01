using TMPro;
using UnityEngine;

public class BossButton : MonoBehaviour
{
    public TMP_Text bossName;
    public TMP_Text bossDesc;
    public BossSO boss;
    public GameObject warning;
    public BossEnterUI ui;

    public void OnClicked()
    {
        ui.selected = boss;
        warning.SetActive(true);
    }
}