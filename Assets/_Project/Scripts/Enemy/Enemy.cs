using UnityEngine;

public class Enemy : PoolableObject
{
    [SerializeField] private float _shootDelay;
    [SerializeField] private Health _health;
    [SerializeField] private SawShooter _sawShooter;

    private void OnEnable()
    {
        _health.Died += Release;
    }

    private void OnDisable()
    {
        _health.Died -= Release;
    }

    public void Initialize(SawSpawner sawSpawner)
    {
        _sawShooter.Initialize(sawSpawner);

        _sawShooter.StartShootingCoroutine(_shootDelay);
    }

    public override void ResetState()
    {
        base.ResetState();

        _health.ResetHealth();
        _sawShooter.StopShootingCoroutine();
    }
}
