using System;
using System.Collections.Generic;

public class Pool<Prefab>
{
    private readonly Action<Prefab> _got;
    private readonly Action<Prefab> _returned;

    private Dictionary<string, Queue<Prefab>> _pools = new Dictionary<string, Queue<Prefab>>();

    public Pool(Action<Prefab> got, Action<Prefab> returned)
    {
        _got = got;
        _returned = returned;
    }

    public Prefab Get(string prefabName)
    {
        if (!_pools.ContainsKey(prefabName) || _pools[prefabName].Count == 0)
        {
            return default(Prefab);
        }
        else
        {
            Prefab item = _pools[prefabName].Dequeue();
            _got(item);

            return item;
        }
    }

    public void Return(Prefab item, string prefabName)
    {
        if (!_pools.ContainsKey(prefabName))
        {
            _pools[prefabName] = new Queue<Prefab>();
        }
        else
        {
            _returned(item);
            _pools[prefabName].Enqueue(item);
        }
    }

}
