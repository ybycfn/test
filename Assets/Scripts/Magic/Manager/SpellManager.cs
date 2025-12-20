using UnityEngine;

public class SpellManager : MonoBehaviour
{
    public MonoBehaviour WindBlade;
    public MonoBehaviour ThunderStrike;
    public MonoBehaviour Frozen;

    private ISpell spell1;
    private ISpell spell2;
    private ISpell spell3;

    [Header("Spell Cooldown")]
    // 原来是 private
    public float spell1Timer;
    public float spell2Timer;
    public float spell3Timer;

    public float spell1CD = 5f;
    public float spell2CD = 5f;
    public float spell3CD = 5f;


    private void Awake()
    {
        spell1 = WindBlade as ISpell;
        spell2 = ThunderStrike as ISpell;
        spell3 = Frozen as ISpell;
    }

    private void Update()
    {
        if (spell1Timer > 0) spell1Timer -= Time.deltaTime;
        if (spell2Timer > 0) spell2Timer -= Time.deltaTime;
        if (spell3Timer > 0) spell3Timer -= Time.deltaTime;
    }

    // 对应法术 id 调用
    public void CallSpell(int spellId)
    {
        switch (spellId)
        {
            case 1:
                if (spell1Timer > 0) return;
                spell1.Cast();
                spell1Timer = spell1CD;
                break;

            case 2:
                if (spell2Timer > 0) return;
                spell2.Cast();
                spell2Timer = spell2CD;
                break;

            case 3:
                if (spell3Timer > 0) return;
                spell3.Cast();
                spell3Timer = spell3CD;
                break;
        }
    }
}
