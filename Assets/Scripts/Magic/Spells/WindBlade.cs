using Unity.Mathematics;
using UnityEngine;

public class WindBlade : MonoBehaviour, ISpell
{
    // ===== 宏定义最大敌人数 =====
    private const int MAX_ENEMY_COUNT = 10;

    public float knockbackDistance = 60f;
    public int damage = 10;
    public GameObject windFxPrefab;

    // 静态敌人位置数组
    public static float3[] enemypos = new float3[MAX_ENEMY_COUNT];
    //记录当前敌人物体
    
    // 当前记录的敌人数（可选但很有用）
    public static int enemyCount = 0;

    public void Cast()
    {
        //获取当前敌人的位置
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        enemyCount = Mathf.Min(enemies.Length, MAX_ENEMY_COUNT);

        for (int i = 0; i < enemyCount; i++)
        {
            enemypos[i] = enemies[i].transform.position;
        }
        //生成风的特效实例
        for (int i = 0; i < enemyCount; i++)
        {
            GameObject fx = Instantiate(windFxPrefab, enemypos[i], Quaternion.identity);
            Destroy(fx, 3f);

        }
        //击退并造成伤害


        foreach (GameObject enemy in enemies)
        {
            Ship ship = enemy.GetComponentInChildren<Ship>();
            if (ship != null)
            {
                ship.TakeDamage(10);
            }
        }
        foreach (GameObject enemy in enemies)
        {
            Transform enemyRoot = enemy.transform;

            // 从施法者指向敌人的方向
            Vector3 dir = (enemyRoot.position - transform.position).normalized;

            // 击退 60
            enemyRoot.position += dir * 60f;
        }

    }
}
