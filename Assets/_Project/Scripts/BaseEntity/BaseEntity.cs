using UnityEngine;

public abstract class BaseEntity : MonoBehaviour
{
    [SerializeField] protected Rigidbody2D Rigidbody2D;

    public virtual void ResetState()
    {
        Rigidbody2D.linearVelocity = Vector2.zero;
        Rigidbody2D.angularVelocity = 0;
    }
}
