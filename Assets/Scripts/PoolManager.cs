using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    [System.Serializable]
    public struct Pool
    {
        public GameObject prefab;
        public int initialSize;
    }

    public List<Pool> pools;
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    public static PoolManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else Destroy(this);

        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (var pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.initialSize; i++) // Use initial pool size from struct
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary.Add(pool.prefab.name, objectPool);
        }
    }

    public T GetFromPool<T>(T prefabObject, Vector3 position, Quaternion rotation) where T : Component
    {
        string prefabName = prefabObject.name;
        if (!poolDictionary.ContainsKey(prefabName))
        {
            Debug.LogWarning($"Pool with name {prefabName} doesn't exist.");
            return null;
        }

        GameObject objectToSpawn = poolDictionary[prefabName].Dequeue();

        // Check if the object is already active
        if (objectToSpawn.activeInHierarchy)
        {
            // If all objects are in use, create a new one
            objectToSpawn = Instantiate(poolDictionary[prefabName].Peek());
            poolDictionary[prefabName].Enqueue(objectToSpawn);
        }

        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;

        poolDictionary[prefabName].Enqueue(objectToSpawn);

        return objectToSpawn.GetComponent<T>();
    }

    public void ReturnToPool(GameObject objectToReturn)
    {
        objectToReturn.SetActive(false);
    }
}

