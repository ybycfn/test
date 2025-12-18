using UnityEngine;

public class BaseSetting : MonoBehaviour
{
    [Header("Base HP")]
    public int maxHP = 100;
    public int currentHP;

    void Start()
    {
        currentHP = maxHP;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            
            TakeDamage(10);
        }
    }

    void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0);

        Debug.Log("Base HP: " + currentHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Base Destroyed!");
        // TODO: ÓÎÏ·Ê§°Ü / UI / ¶¯»­
    }
}
