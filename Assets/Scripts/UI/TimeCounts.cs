using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TimeCounts : MonoBehaviour
{
    public TMP_Text time_M;
    public TMP_Text time_S;

    public int M_initial = 5;
    public int S_initial = 60;

    private int M_current;
    private int S_current;

    private float timer;

    private void Start()
    {
        M_current = M_initial;
        S_current = 0;          // 5:00 的正确初始秒数
        timer = 1f;

        UpdateUI();
    }

    private void Update()
    {
        if (M_current <= 0 && S_current <= 0)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 1f;
            Tick();
        }
    }

    void Tick()
    {
        if (S_current > 0)
        {
            S_current--;
        }
        else
        {
            if (M_current > 0)
            {
                M_current--;
                S_current = 59;
            }
            else
            {
                // 时间到
                TimeUp();
            }
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        time_M.text = M_current.ToString("00");
        time_S.text = S_current.ToString("00");
    }

    void TimeUp()
    {
        Debug.Log("Time Up - Victory");
        Time.timeScale = 0f;
        // TODO：触发胜利逻辑
    }
   
}
