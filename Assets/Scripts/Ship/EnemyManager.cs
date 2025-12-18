using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    public int maxEnemyCount = 5;
    private int currentEnemyCount = 0;

    void Awake()
    {
        Instance = this;
    }

    public bool CanSpawn()
    {
        return currentEnemyCount < maxEnemyCount;
    }

    public void OnEnemySpawned()
    {
        currentEnemyCount++;
    }

    public void OnEnemyDied()
    {
        currentEnemyCount--;
    }
}
