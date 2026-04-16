using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Prefab _prefab;
    [SerializeField] private Transform _target;

    public Transform TargetPosition { get { return _target; } }
    public Prefab Prefab { get { return _prefab; } }
}
