using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Transform[] _spawnPoints;

    private float _timeOfWaiting = 2f;

    private Pool<Enemy> _prefabPool;
    private Coroutine _coroutine;

    private void Awake()
    {
        _prefabPool = new Pool<Enemy>(SetActivePrefab, TurnOffPrefab);
    }

    private void Start()
    {
        _coroutine = StartCoroutine(SpawnWithDelay());
    }

    private void OnDisable()
    {
        StopCoroutine(_coroutine);
    }

    private void Spawn()
    {
        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            if(_spawnPoints[i].TryGetComponent<SpawnPoint>(out SpawnPoint component))
            {
                Enemy tempPrefab = component.Prefab;
                string prefabName = tempPrefab.name;

                Enemy prefab = _prefabPool.Get(prefabName);

                if (prefab == null)
                {
                    prefab = Instantiate(tempPrefab);
                }

                prefab.transform.position = _spawnPoints[i].position;
                SetActivePrefab(prefab);
                prefab.Encountered += ReturnPrefabInPool;
                prefab.SetTarget(GetTargetPosition(i));
            }
        }
    }

    private Transform GetTargetPosition(int number)
    {
        _spawnPoints[number].TryGetComponent<SpawnPoint>(out SpawnPoint component);

        return component.TargetPosition;
    }

    private void TurnOffPrefab(Enemy capsule)
    {
        capsule.Encountered -= ReturnPrefabInPool;
        capsule.gameObject.SetActive(false);
    }

    private IEnumerator SpawnWithDelay()
    {
        WaitForSeconds _waitForSeconds = new WaitForSeconds(_timeOfWaiting);

        while (true)
        {
            Spawn();
            yield return _waitForSeconds;
        }
    }

    private void ReturnPrefabInPool(Enemy prefab)
    {
        string prefabName = prefab.name.Replace("(Clone)", "").Trim(); 
        TurnOffPrefab(prefab);
        _prefabPool.Return(prefab, prefabName);
    }

    private void SetActivePrefab(Enemy prefab) => prefab.gameObject.SetActive(true);
}
