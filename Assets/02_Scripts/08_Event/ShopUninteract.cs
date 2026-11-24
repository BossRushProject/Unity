using System;
using UnityEngine;

public class ShopUninter : MonoBehaviour
{
    public event Action shopUninter;

    public void UnInteract()
    {
        shopUninter?.Invoke();
    }
}