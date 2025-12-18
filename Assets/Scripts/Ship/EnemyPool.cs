using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;

    public GameObject prefab;
    public int preloadCount = 10;

    private Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        Instance = this;

        for (int i = 0; i < preloadCount; i++)
        {
            GameObject e = Instantiate(prefab);
            e.SetActive(false);
            pool.Enqueue(e);
        }
    }

    public GameObject Get()
    {
        if (pool.Count > 0)
        {
            GameObject e = pool.Dequeue();
            e.SetActive(true);
            return e;
        }

        return Instantiate(prefab);
    }

    public void Release(GameObject e)
    {
        e.SetActive(false);
        pool.Enqueue(e);
    }
}
