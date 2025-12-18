using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Magicbar : MonoBehaviour
{
    public Slider magicbar;
    public int maxmagic = 100;
    private int currentmagic = 0;

    private void Start()
    {
        currentmagic = maxmagic;
        magicbar.maxValue = maxmagic;
        magicbar.value = currentmagic;
        
    }
    //使用法术逻辑
    public void Callofmagic()
    {

    }

}
