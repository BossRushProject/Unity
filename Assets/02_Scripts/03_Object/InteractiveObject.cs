using UnityEngine;

public class InteractiveObject : MonoBehaviour
{
    [SerializeField] private Canvas interactiveCanvas;

    public void SetUI()
    {
        interactiveCanvas.gameObject.SetActive(true);
    }

    public void RemoveUI()
    {
        UnInteract();
        interactiveCanvas.gameObject.SetActive(false);
    }

    public virtual void Interact()
    {
        
    }

    public virtual void UnInteract() // 취소될 때(Esc, 멀리 이동 등) 가독성 용으로 UnInteract로 함
    {
        
    }
}