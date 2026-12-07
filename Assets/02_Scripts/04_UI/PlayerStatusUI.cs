using UnityEngine;

public class PlayerStatusUI : MonoBehaviour
{
    public static PlayerStatus status { get; private set; } = new PlayerStatus();
    [SerializeField] private PlayerStatusBoard statusUI;
    [SerializeField] private ItemDatabase itemDatabase;

    private void Awake()
    {
        status.ChangeStat += OnStatChanged;
    }

    private void OnDestroy()
    {
        status.ChangeStat -= OnStatChanged;
    }

    private void Start()
    {
        status.InventoryLoad(InventoryManager.inventory,itemDatabase);
    }

    private void OnStatChanged()
    {
        statusUI.isDirty = true;
        if(statusUI.enabled) statusUI.StatusUpdate();
    }
}