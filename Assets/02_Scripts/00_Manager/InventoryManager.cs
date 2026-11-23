using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class InventoryManager : MonoBehaviour
{
    public static Inventory inventory { get; private set; } = new Inventory();
}