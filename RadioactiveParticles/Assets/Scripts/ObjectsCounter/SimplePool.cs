using System.Collections.Generic;
using UnityEngine;

public class SimplePool : MonoBehaviour, IObjectPool
{
    public GameObject prefab;
    public int initialSize = 5;

    private Queue<GameObject> _pool = new Queue<GameObject>();
    private List<GameObject> _activeObjects = new List<GameObject>();

    public int ActiveCount => _activeObjects.Count;

    private void Awake()
    {
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }

    public GameObject GetObject()
    {
        GameObject obj;
        if (_pool.Count > 0)
        {
            obj = _pool.Dequeue();
        }
        else
        {
            obj = Instantiate(prefab, transform);
        }

        obj.SetActive(true);
        _activeObjects.Add(obj);
        return obj;
    }

    public void ReturnObject(GameObject obj)
    {
        if (_activeObjects.Contains(obj))
        {
            _activeObjects.Remove(obj);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }
}