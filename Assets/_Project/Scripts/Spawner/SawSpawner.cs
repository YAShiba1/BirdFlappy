using System.Collections.Generic;
using UnityEngine;

public class SawSpawner : Spawner<Saw>
{
    private List<Saw> _saws = new List<Saw>();

    public void ResetSpawner()
    {
        for (int i = 0; i < _saws.Count; i++)
        {
            if (_saws[i].gameObject.activeSelf)
            {
                _saws[i].Release();
            }
        }

        _saws.Clear();
    }

    public override Saw Spawn(Vector3 position, Quaternion rotation)
    {
        Saw saw = base.Spawn(position, rotation);

        _saws.Add(saw);

        return saw;
    }
}
