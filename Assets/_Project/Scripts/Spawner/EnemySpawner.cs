using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : Spawner<Enemy>
{
    [SerializeField] private SawSpawner _sawSpawner;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _delay = 1f;

    private List<Enemy> _enemies = new List<Enemy>();

    private Coroutine _spawnCoroutine;

    public void ResetSpawner()
    {
        StopSpawnCoroutine();

        for (int i = 0; i < _enemies.Count; i++)
        {
            if (_enemies[i].gameObject.activeSelf)
            {
                _enemies[i].Release();
            }
        }

        _enemies.Clear();

        StartSpawnCoroutine();
    }

    private IEnumerator SpawnWithDelay()
    {
        var waitForSeconds = new WaitForSeconds(_delay);

        while (enabled)
        {
            Enemy enemy = Spawn(GetRandomPosition(), Quaternion.identity);

            enemy.Initialize(_sawSpawner);

            _enemies.Add(enemy);

            yield return waitForSeconds;
        }
    }

    private Vector3 GetRandomPosition() =>
        _spawnPoints[Random.Range(0, _spawnPoints.Length)].position;

    private void StartSpawnCoroutine()
    {
        StopSpawnCoroutine();

        _spawnCoroutine = StartCoroutine(SpawnWithDelay());
    }

    private void StopSpawnCoroutine()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
        }
    }
}
