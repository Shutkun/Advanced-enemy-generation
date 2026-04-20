using System;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;

    private Transform _target;

    public event Action<Enemy> Encountered;

    private void Update()
    {
        Move();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out TargetMove target) || other.TryGetComponent(out DeadZone deadZone))
        {
            Encountered?.Invoke(this);
        }
    }

    public virtual void Move()
    {
        MovementUtils.MoveToTarget(transform, _target.position, _speed);
    }

    public virtual void SetTarget(Transform target)
    {
        _target = target;
    }
}
