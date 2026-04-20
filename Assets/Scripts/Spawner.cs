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
            if (_spawnPoints[i].TryGetComponent(out SpawnPoint component))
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
            else
            {
                Debug.Log($"Spawn point #{i} hasn't component SpawnPoint");
            }
        }
    }

    private Transform GetTargetPosition(int number)
    {
        if (_spawnPoints[number].TryGetComponent(out SpawnPoint component))
        {
            return component.TargetPosition;
        }
        else
        {
            Debug.Log("Target hasn't component SpawnPoint");
            return default;
        }

    }

    private void TurnOffPrefab(Enemy prefab)
    {
        prefab.Encountered -= ReturnPrefabInPool;
        prefab.gameObject.SetActive(false);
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
        _prefabPool.Return(prefab, prefabName);
    }

    private void SetActivePrefab(Enemy prefab) =>
        prefab.gameObject.SetActive(true);
}
