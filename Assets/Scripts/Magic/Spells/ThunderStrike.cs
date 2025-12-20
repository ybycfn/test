using UnityEditor;
using UnityEngine;

public class ThunderStrike : MonoBehaviour, ISpell
{
    public int damage = 20;
    public Transform[] nearestEnemies = new Transform[3];
    public Vector3[] nearestEnemyPos = new Vector3[3];
    public GameObject thunderFxPrefab;

    public void Cast()
    {
        Debug.Log("⚡ Thunder Strike Cast!");

        //获取当前所有敌人位置，并存储距离当前transform最近的三个敌人
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // 临时数组存距离
        float[] distances = new float[enemies.Length];

        for (int i = 0; i < enemies.Length; i++)
        {
            distances[i] = Vector3.Distance(
                transform.position,
                enemies[i].transform.position
            );
        }

        // 选最近的 3 个
        for (int k = 0; k < 3 && k < enemies.Length; k++)
        {
            int minIndex = -1;
            float minDist = float.MaxValue;

            for (int i = 0; i < enemies.Length; i++)
            {
                if (distances[i] < minDist)
                {
                    minDist = distances[i];
                    minIndex = i;
                }
            }

            nearestEnemies[k] = enemies[minIndex].transform;
            nearestEnemyPos[k] = enemies[minIndex].transform.position;

            // 标记已使用，防止重复选中
            distances[minIndex] = float.MaxValue;
        }
        //在最近的三个敌人出生成特效prefab实例，并且造成点伤害
        for (int i = 0; i < nearestEnemies.Length; i++)
        {
            Transform enemy = nearestEnemies[i];
            if (enemy == null) continue;

            // 1️⃣ 生成雷击特效
            GameObject fx = Instantiate(thunderFxPrefab, enemy.position, Quaternion.identity);
            Destroy(fx, 3f);


            // 2️⃣ 造成伤害（Ship 在子物体）
            Ship ship = enemy.GetComponentInChildren<Ship>();
            if (ship != null)
            {
                ship.TakeDamage(damage); // damage
            }
        }

    }
}
