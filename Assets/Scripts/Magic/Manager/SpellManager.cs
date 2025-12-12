using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SpellManager : MonoBehaviour
{
    public MonoBehaviour WindBlade;
    public MonoBehaviour ThunderStrike;
    private ISpell spell1;
    private ISpell spell2;
    private void Awake()
    {
        spell1 = WindBlade as ISpell;
        spell2 = ThunderStrike as ISpell;
    }
    //对应法术id调用
    public void CallSpell(int spellId)
    {
        switch (spellId)
        {
            case 1:spell1.Cast();
                break;
            case 2:spell2.Cast(); break;
        }

    }
}
