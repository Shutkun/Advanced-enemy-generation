using System;
using System.Collections.Generic;

public class Pool<Prefab>
{
    private readonly Action<Prefab> _getAction;
    private readonly Action<Prefab> _returnAction;

    private Dictionary<string, Queue<Prefab>> _pools = new Dictionary<string, Queue<Prefab>>();

    public Pool(Action<Prefab> getAction, Action<Prefab> returnAction)
    {
        _getAction = getAction;
        _returnAction = returnAction;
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
            _getAction(item);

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
            _returnAction(item);
            _pools[prefabName].Enqueue(item);
        }
    }

}
