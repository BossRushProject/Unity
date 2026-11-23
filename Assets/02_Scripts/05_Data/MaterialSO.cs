using UnityEngine;

[CreateAssetMenu(menuName = "SO/Material", fileName = "Material")]
public class MaterialSO : ScriptableObject
{
    public int id;
    public string matName;
    [TextArea(3, 5)] public string matDesc;
    public Sprite matImg;
}