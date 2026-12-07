using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    private int hp;

    private void Start()
    {
        hp = PlayerStatusUI.status.maxHp;
    }
    
    public void TakeDamage(int value)
    {
        hp -= value;
        if(hp <= 0)
        {
            hp = 0;
            Debug.Log("죽음...");
        }
    }
}