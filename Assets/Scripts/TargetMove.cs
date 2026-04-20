using UnityEngine;

public class TargetMove : MonoBehaviour
{
    [SerializeField] private Transform[] _wayPoint;
    [SerializeField] private float _speed;

    private int _currentWaypoint = 0;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (transform.position == _wayPoint[_currentWaypoint].position)
        {
            _currentWaypoint = (_currentWaypoint + 1) % _wayPoint.Length;
        }

        MovementUtils.MoveToTarget(transform, _wayPoint[_currentWaypoint].position, _speed);
    }
}
