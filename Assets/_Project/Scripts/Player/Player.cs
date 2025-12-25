using System;
using UnityEngine;

[RequireComponent(typeof(PlayerMover), typeof(SawShooter), typeof(HealthAnimation))]
public class Player : BaseEntity
{
    [SerializeField] private Health _health;
    [SerializeField] private SawSpawner _sawSpawner;

    public event Action Died;

    private SawShooter _sawShooter;
    private PlayerMover _playerMover;
    private HealthAnimation _healthAnimation;

    private bool _isAlive = false;

    private void Awake()
    {
        _playerMover = GetComponent<PlayerMover>();
        _playerMover.Initialize(Rigidbody2D);

        _sawShooter = GetComponent<SawShooter>();
        _sawShooter.Initialize(_sawSpawner);

        _healthAnimation = GetComponent<HealthAnimation>();
    }

    private void Update()
    {
        if (_isAlive)
        {
            _playerMover.Move();
            _playerMover.Jump();

            _sawShooter.ShootByClick();
        }
    }

    private void OnEnable()
    {
        _health.Died += OnDie;
    }

    private void OnDisable()
    {
        _health.Died -= OnDie;
    }

    public override void ResetState()
    {
        base.ResetState();

        _health.ResetHealth();
        _playerMover.ResetTransform();
        _healthAnimation.ResetToIdle();

        _isAlive = true;
    }

    private void OnDie()
    {
        _isAlive = false;
        Died?.Invoke();
    }
}
