using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform target; // 拖 Player

    public float interval = 3f;
    float timer;
   
    void Update()
    {
        
        timer += Time.deltaTime;
        
        
        if (timer >= interval&&EnemyManager.Instance.CanSpawn())
        {
            SpawnEnemy();
          
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        Vector3 spawnPos = transform.position;

        if (NavMesh.SamplePosition(spawnPos, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            GameObject enemy = EnemyPool.Instance.Get();
            enemy.transform.SetPositionAndRotation(hit.position, transform.rotation);

            NavMeshAgent agent = enemy.GetComponentInChildren<NavMeshAgent>();
            agent.Warp(hit.position);

            ai ai = enemy.GetComponentInChildren<ai>();
            ai.SetTarget(target);

            EnemyManager.Instance.OnEnemySpawned();
        }
    }

}
