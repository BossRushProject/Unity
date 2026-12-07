using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStatusInput : MonoBehaviour
{
    [SerializeField] private GameObject statusCanvas;

    public void OnStatus(InputAction.CallbackContext context)
    {
        statusCanvas.SetActive(!statusCanvas.activeSelf);
    }
}