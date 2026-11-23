using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Database/Material", fileName = "MaterialDatabase")]
public class MaterialDatabase : ScriptableObject
{
    [SerializeField] private MaterialSO[] allMat;
    private Dictionary<int, MaterialSO> maps;

    private void OnEnable() => maps = null;

    public bool TryGetValue(int id, out MaterialSO item)
    {
        if(maps == null) BuildMap();
        return maps.TryGetValue(id, out item);
    }

    private void BuildMap()
    {
        maps = new Dictionary<int, MaterialSO>();

        for (int i = 0; i < allMat.Length; i++)
        {
            MaterialSO so = allMat[i];
            if (so == null) continue;

            if (!maps.TryAdd(so.id, so))
                Debug.LogError($"[MatDatabase] ID 중복: Material {so.id} ({so.name})");
        }
    }
}