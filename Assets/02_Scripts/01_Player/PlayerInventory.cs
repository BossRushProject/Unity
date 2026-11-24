using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private GameObject inventoryCanvas;
    public void OnInventory(InputAction.CallbackContext context)
    {
        inventoryCanvas.SetActive(!inventoryCanvas.activeSelf);
    }
}