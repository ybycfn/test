using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship : MonoBehaviour
{
    //小船属性
    private static int maxHealth = 100;//最大生命基本值
    public int health;//当前生命
    public float velocity;//速度

    //静态属性 - 当前船数量 - 由ship类维护
    public static int ShipCount = 0;//当前船数量


    public int MaxHealth
    {
        get { return maxHealth; }
    }
    //创建小船时自动调用
    public Ship()
    {
        health = MaxHealth;
        ShipCount++;
    }
   
    private double timer = 0;
    void Update()
    {
        #region 测试血量UI
        //每两秒刷新一次血量ui
        timer += Time.deltaTime;
        if (timer >= 2)
        {
            timer = 0;
            //刷新血量ui
            ShipUI.instance.Show(transform, health, MaxHealth);
        }
        #endregion

    }
    //小船受到伤害
    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
        health = 0;
        //死亡处理
        Destroy(gameObject);
        ShipCount--;
        }
        else
        {
        //受伤处理
        Debug.Log("小船受伤了！");
        //显示血条UI
        ShipUI.instance.Show(transform, health, MaxHealth);
        }
    }
}
