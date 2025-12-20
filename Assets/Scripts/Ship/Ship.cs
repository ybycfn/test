using UnityEngine;

public class Ship : MonoBehaviour
{
    // ===== 基础属性 =====
    private static int maxHealth = 100;
    public int health;
    public float velocity;
    public bool canMove = true;

    public static int ShipCount = 0;
    public int MaxHealth => maxHealth;

    // ===== UI 刷新计时 =====
    private float timer = 0f;
    private const float uiRefreshInterval = 2f;

    // ===== 生命周期 =====
    private void OnEnable()
    {
        health = MaxHealth;
        ShipCount++;
        timer = 0f;
    }

    private void OnDisable()
    {
        ShipCount--;
    }

    private void Update()
    {
        // 定时刷新血量 UI（调试 / 演示用）
        timer += Time.deltaTime;
        if (timer >= uiRefreshInterval)
        {
            timer = 0f;

            if (ShipUI.instance != null)
            {
                ShipUI.instance.Show(transform, health, MaxHealth);
            }
        }
    }

    // ===== 受伤逻辑 =====
    public void TakeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, MaxHealth);

        if (ShipUI.instance != null)
        {
            ShipUI.instance.Show(transform, health, MaxHealth);
        }

        if (health <= 0)
        {
            Die();
        }
        else
        {
            Debug.Log("小船受伤了！");
        }
    }

    // ===== 碰撞岛屿 =====
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Castle"))
        {
            EnemyManager.Instance?.OnEnemyDied();
            EnemyPool.Instance?.Release(transform.root.gameObject);

            Debug.Log("hit castle");
        }
    }

    // ===== 死亡处理 =====
    private void Die()
    {
        // 如果你之后要加爆炸、音效，在这里
        Destroy(gameObject);
    }
}
