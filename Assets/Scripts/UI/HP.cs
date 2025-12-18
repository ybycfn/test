using UnityEngine;
using UnityEngine.UI;

public class HP : MonoBehaviour
{
    public Slider hpSlider;

    public int maxHP = 100;
    private int currentHP;
    


    void Start()
    {
        currentHP = maxHP;
        hpSlider.maxValue = maxHP;
        hpSlider.value = currentHP;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {

            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        hpSlider.value = currentHP;

        if (currentHP <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Time.timeScale = 0;
        Debug.Log("Game Over");
        // TODO£º´¥·¢Ê§°ÜÁ÷³Ì
        // Time.timeScale = 0;
    }
}
