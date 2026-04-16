using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] _spawnPoints;

    private float _timeOfWaiting = 2f;

    private Pool<Prefab> _prefabPool;
    private Coroutine _counter;

    private void Awake()
    {
        _prefabPool = new Pool<Prefab>(GetAction, ReturnAction);
    }

    private void Start()
    {
        _counter = StartCoroutine(WaitOfAppeal());
    }

    private void OnDisable()
    {
        StopCoroutine(_counter);
    }

    private void Spawn()
    {
        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            if(_spawnPoints[i].TryGetComponent<SpawnPoint>(out SpawnPoint component))
            {
                Prefab tempPrefab = component.Prefab;
                string prefabName = tempPrefab.name;

                Prefab prefab = _prefabPool.Get(prefabName);

                if (prefab == null)
                {
                    prefab = Instantiate(tempPrefab);
                }

                prefab.transform.position = _spawnPoints[i].transform.position;
                GetAction(prefab);
                prefab.LifeIsEnd += ReturnPrefab;
                prefab.SetTarget(GetTargetPosition(i));
            }
        }
    }

    private Transform GetTargetPosition(int number)
    {
        _spawnPoints[number].TryGetComponent<SpawnPoint>(out SpawnPoint component);

        return component.TargetPosition;
    }

    private void ReturnAction(Prefab capsule)
    {
        capsule.LifeIsEnd -= ReturnPrefab;
        capsule.gameObject.SetActive(false);
    }

    private IEnumerator WaitOfAppeal()
    {
        WaitForSeconds _waitForSeconds = new WaitForSeconds(_timeOfWaiting);

        while (true)
        {
            Spawn();
            yield return _waitForSeconds;
        }
    }

    private void ReturnPrefab(Prefab prefab)
    {
        string prefabName = prefab.name.Replace("(Clone)", "").Trim(); 
        ReturnAction(prefab);
        _prefabPool.Return(prefab, prefabName);
    }

    private void GetAction(Prefab prefab) => prefab.gameObject.SetActive(true);
}
