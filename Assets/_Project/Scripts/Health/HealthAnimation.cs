using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Health))]
public class HealthAnimation : MonoBehaviour
{
    [SerializeField] private string _hurtTrigger = "Hurt";
    [SerializeField] private string _idleStateName = "Idle";

    private Animator _animator;
    private Health _health;

    private int _hurtHash;
    private int _idleStateHash;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _animator = GetComponent<Animator>();

        _hurtHash = Animator.StringToHash(_hurtTrigger);
        _idleStateHash = Animator.StringToHash(_idleStateName);
    }

    private void OnEnable()
    {
        _health.Damaged += PlayHurt;
    }

    private void OnDisable()
    {
        _health.Damaged -= PlayHurt;
    }

    public void ResetToIdle()
    {
        _animator.ResetTrigger(_hurtHash);

        _animator.Play(_idleStateHash, 0, 0f);
    }

    private void PlayHurt() =>
        _animator.SetTrigger(_hurtHash);
}
