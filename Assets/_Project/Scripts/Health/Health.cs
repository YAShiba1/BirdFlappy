using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] protected int Max;

    public event Action Damaged;
    public event Action Died;

    public int Current { get; private set; }

    private void Awake()
    {
        ResetHealth();
    }

    public void TakeDamage(int damage)
    {
        if(damage >= 0)
        {
            Current -= damage;

            Damaged?.Invoke();
        }

        if (Current <= 0)
        {
            Current = 0;

            Die();
        }
    }

    public void ResetHealth()
    {
        Current = Max;
    }

    public void Die()
    {
        Died?.Invoke();
    }
}
