using System;
using System.Collections.Generic;
using UnityEngine;

public class BossClassDropdownAttribute : PropertyAttribute { }

public enum BossPosition
{
    UP,
    DOWN,
    LEFT,
    RIGHT,
}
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
    public Vector2 up => new Vector2((width.x + width.y) / 2, height.y * 0.2f);
    public Vector2 down => new Vector2((width.x + width.y) / 2, height.x * 0.3f);
    public Vector2 left => new Vector2(width.x * 0.3f, 0f);
    public Vector2 right => new Vector2(width.y * 0.3f, 0f); 

    [BossClassDropdown]
    public string bossClass;
}