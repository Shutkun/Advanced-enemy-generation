using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Enemy _prefab;
    [field: SerializeField] public Transform TargetPosition { get; private set; }


    public Enemy Prefab { get { return _prefab; } }
}
