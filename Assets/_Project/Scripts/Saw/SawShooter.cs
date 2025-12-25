using System.Collections;
using UnityEngine;

public class SawShooter : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Transform _spawnPosition;

    private SawSpawner _sawSpawner;
    private Coroutine _shootCoroutine;

    public void Initialize(SawSpawner sawSpawner)
    {
        _sawSpawner = sawSpawner;
    }

    public void ShootByClick()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Shoot();
        }
    }

    public void StartShootingCoroutine(float delay)
    {
        StopShootingCoroutine();

        _shootCoroutine = StartCoroutine(ShootWithDelay(delay));
    }

    public void StopShootingCoroutine()
    {
        if (_shootCoroutine != null)
        {
            StopCoroutine(_shootCoroutine);
            _shootCoroutine = null;
        }
    }

    private void Shoot()
    {
        Saw saw = _sawSpawner.Spawn(_spawnPosition.position, _spawnPosition.transform.rotation);

        saw.Launch(_speed);
    }

    private IEnumerator ShootWithDelay(float delay)
    {
        var waitForSeconds = new WaitForSeconds(delay);

        while (enabled && gameObject.activeInHierarchy)
        {
            Shoot();

            yield return waitForSeconds;
        }
    }
}
