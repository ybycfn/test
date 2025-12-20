using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Frozen : MonoBehaviour, ISpell
{
    public GameObject frozenPrefab;
    public int damage = 10;
    public float frozentime = 2.0f;
    public int frozendistance = 200;

    private const int MAX_ENEMY_COUNT = 15;
    public static GameObject[] frozenEnemies = new GameObject[MAX_ENEMY_COUNT];
    public static Vector3[] frozenEnemyPos = new Vector3[MAX_ENEMY_COUNT];
    public static int frozenEnemyCount = 0;

   
    public void Cast()
    {
        Debug.Log("calling of frozen");
        //保存技能范围内的敌人
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        frozenEnemyCount = 0;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (dist <= frozendistance)
            {
                frozenEnemies[frozenEnemyCount] = enemy;
                frozenEnemyPos[frozenEnemyCount] = enemy.transform.position;
                frozenEnemyCount++;

                if (frozenEnemyCount >= MAX_ENEMY_COUNT)
                    break;
            }
        }

    
        //在敌人处生成冰冻特效，造成伤害，并且冻住位移
        for (int i = 0; i < frozenEnemyCount; i++)
        {
            GameObject fx = Instantiate(
                frozenPrefab,
                frozenEnemyPos[i],
                Quaternion.identity
            );

            Destroy(fx, 3f);
        }
        for (int i = 0; i < frozenEnemyCount; i++)
        {
            Ship ship = frozenEnemies[i].GetComponentInChildren<Ship>();
            ai enemyai = frozenEnemies[i].GetComponentInChildren<ai>();
            if (ship != null)
            {
                ship.TakeDamage(damage);
            }
            if (enemyai != null)
            {
                StartCoroutine(FreezeShip(enemyai, frozentime));
            }

        }
        IEnumerator FreezeShip(ai enemyai, float time)
        {
            enemyai.canMove = false;
            yield return new WaitForSeconds(time);
            enemyai.canMove = true;
        }


    }
}
