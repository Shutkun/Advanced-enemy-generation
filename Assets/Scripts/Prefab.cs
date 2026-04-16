using System;
using UnityEngine;

public abstract class Prefab : MonoBehaviour
{
    [SerializeField] private float _speed;

    private Transform _target;

    public event Action<Prefab> LifeIsEnd;

    private void Update()
    {
        Move();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Target target))
        {
            LifeIsEnd?.Invoke(this);
        }
    }

    public virtual void Move()
    {
        transform.position = Vector3.MoveTowards(transform.position, _target.position, _speed * Time.deltaTime);
    }

    public virtual void SetTarget(Transform target)
    {
        _target = target;
    }
}
