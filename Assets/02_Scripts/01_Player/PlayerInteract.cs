using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private LayerMask interactiveLayer;
    private const int maxCandidate = 8;
    public event Action interact;
    private InteractiveObject current;
    private InteractiveObject[] candidates = new InteractiveObject[maxCandidate];
    private int count;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(count >= maxCandidate) return;
        
        if((interactiveLayer.value & 1 << other.gameObject.layer) == 0) return;
        if(other.gameObject.TryGetComponent(out InteractiveObject obj))
        {
            candidates[count++] = obj;
            Refresh();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        for (int i = 0; i < count; i++)
        {
            if (candidates[i] == other) continue;
            RemoveAt(i);
            break;
        }
        Refresh();
    }

    private void Update()
    {
        if(count >= 2) Refresh();
    }
    
    private void Refresh()
    {
        Vector2 pos = transform.position;
        float min = float.MaxValue;
        InteractiveObject old = null;
        if(current != null)
            old = current;

        InteractiveObject best = null;

        for(int i = count - 1; i >= 0; i--)
        {
            InteractiveObject candidate = candidates[i];
            if(candidate == null) { RemoveAt(i); continue; }
            Vector2 targetPos = candidate.transform.position;


            float result = (pos - targetPos).sqrMagnitude;
            if(result <= min)
            {
                min = result;
                best = candidate;
            }
        }

        if(best != null)
        {
            current = best;
            current.SetUI();
        }

        if(current != null && old != null && current != old)
        {
            current.SetUI();
            old.RemoveUI();
        }
        
        if(count <= 0 && current != null)
        {
            current.RemoveUI();
            current = null;
        }
    }

    private void RemoveAt(int index)
    {
        candidates[index] = candidates[--count];
        candidates[count] = null;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            if(current != null)
                current.Interact();
        }
    }
}
