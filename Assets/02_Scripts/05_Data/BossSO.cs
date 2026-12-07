using System.Collections.Generic;
using UnityEngine;

public class BossClassDropdownAttribute : PropertyAttribute { }
[CreateAssetMenu(fileName = "Boss", menuName = "SO/Boss/Boss")]
public class BossSO : ScriptableObject
{
    public List<BossPatternSO> patterns = new List<BossPatternSO>();
    public string bossName;
    public string bossDesc;
    public string sceneName;
    public Sprite bossImg;
    public List<MaterialSO> drops = new List<MaterialSO>();
    public BossStateType stateType;
    public Vector2 width;
    public Vector2 height;

    public int TotalWeight
    {
        get
        {
            int total = 0;
            foreach(BossPatternSO pattern in patterns)
                total += pattern.weight;

            return total;
        }
    }

    [BossClassDropdown]
    public string bossClass;
}