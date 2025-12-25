using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float _speed = 0.1f;

    private Material _material;
    private Vector2 _offset;

    private void Start()
    {
        _material = GetComponent<Renderer>().material;
    }

    private void Update()
    {
        _offset.x += _speed * Time.deltaTime;
        _material.mainTextureOffset = _offset;
    }
}
