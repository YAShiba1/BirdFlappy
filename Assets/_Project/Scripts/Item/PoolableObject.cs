using System;

public abstract class PoolableObject : BaseEntity
{
    private Action<PoolableObject> _onRelease;

    public void Initialize(Action<PoolableObject> onRelease)
    {
        _onRelease = onRelease;
    }

    public void Release()
    {
        ResetState();

        _onRelease?.Invoke(this);
    }
}
