using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyAttacker : MonoBehaviour
{
    [SerializeField] private int _damage;

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(_damage);

            _health.Die();
        }
    }
}
