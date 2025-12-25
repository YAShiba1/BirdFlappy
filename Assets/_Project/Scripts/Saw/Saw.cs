using System.Collections;
using UnityEngine;

public class Saw : PoolableObject
{
    [SerializeField] private int _damage;
    [SerializeField] private float _lifetime;

    private Coroutine _releaseAfterTimeCoroutine;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(_damage);

            Release();
        }
    }

    public void Launch(float speed)
    {
        Rigidbody2D.linearVelocity = transform.right * speed;

        _releaseAfterTimeCoroutine = StartCoroutine(ReleaseAfterTime());
    }

    public override void ResetState()
    {
        base.ResetState();

        StopReleaseAfterTimeCoroutine();
    }

    private IEnumerator ReleaseAfterTime()
    {
        var waitForSeconds = new WaitForSeconds(_lifetime);

        yield return waitForSeconds;

        Release();
    }

    private void StopReleaseAfterTimeCoroutine()
    {
        if (_releaseAfterTimeCoroutine != null)
        {
            StopCoroutine(_releaseAfterTimeCoroutine);
            _releaseAfterTimeCoroutine = null;
        }
    }
}
