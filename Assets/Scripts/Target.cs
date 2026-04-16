using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private Transform[] _wayPoint;
    [SerializeField] private float _speed;

    private int _currentWaypoint = 0;

    private void Update()
    {
        if (transform.position == _wayPoint[_currentWaypoint].position)
        {
            _currentWaypoint = (_currentWaypoint +1 ) % _wayPoint.Length;
        }

        transform.position = Vector3.MoveTowards(transform.position, _wayPoint[_currentWaypoint].position, _speed*Time.deltaTime);
    }

}
