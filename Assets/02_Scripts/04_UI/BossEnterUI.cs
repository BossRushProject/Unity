using System.Collections.Generic;
using UnityEngine;

public class BossEnterUI : MonoBehaviour
{
    [SerializeField] private BossButton bossPrefab;
    [SerializeField] private List<BossSO> bosses;
    [SerializeField] private Transform content;
    [SerializeField] private GameObject warning;

    public BossSO selected;

    private void Awake()
    {
        foreach(BossSO boss in bosses)
        {
            BossButton button = Instantiate(bossPrefab, content);

            button.bossName.text = boss.bossName;
            button.bossDesc.text = boss.bossDesc;
            button.boss = boss;
            button.warning = warning;
            button.ui = this;
        }
    }
}