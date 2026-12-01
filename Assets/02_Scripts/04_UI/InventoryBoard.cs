using UnityEngine;

public class InventoryBoard : MonoBehaviour
{
    [SerializeField] private InventoryUI ui;

    private void OnEnable()
    {
        if(ui.current >= 0)
            ui.Show(ui.current);
    }
}