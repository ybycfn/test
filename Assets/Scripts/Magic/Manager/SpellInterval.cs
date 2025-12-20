using UnityEngine;
using UnityEngine.UI;

public class SpellInterval : MonoBehaviour
{
    [Header("Reference")]
    public SpellManager spellManager;

    [Header("Cached Cooldown")]
    public float spell1CD;
    public float spell2CD;
    public float spell3CD;

    [Header("Cooldown Slider")]
    public Slider spell1Slider;
    public Slider spell2Slider;
    public Slider spell3Slider;

    private void Start()
    {
        // Slider 最大值 = CD 最大值
        spell1Slider.maxValue = 5f;
        spell2Slider.maxValue = 5f;
        spell3Slider.maxValue = 5f;

        // 初始满条
        spell1Slider.value = 5f;
        spell2Slider.value = 5f;
        spell3Slider.value = 5f;
    }

    private void Update()
    {
        CacheCD();
        UpdateSlider();
        

    }
    void CacheCD()
    {
        spell1CD = spellManager.spell1Timer;
        spell2CD = spellManager.spell2Timer;
        spell3CD = spellManager.spell3Timer;
    }

    void UpdateSlider()
    {
        spell1Slider.value = spell1CD;
        spell2Slider.value = spell2CD;
        spell3Slider.value = spell3CD;
    }
}
