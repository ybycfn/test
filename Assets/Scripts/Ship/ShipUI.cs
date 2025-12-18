using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShipUI : MonoBehaviour
{
    public static ShipUI instance;
    // 小船血量 ui
    // 漂浮血量滑动条预制件
    public GameObject HealthBarPre;
    //同一艘船只允许一个血条
    private Dictionary<Transform, RectTransform> ShipBarDic = new Dictionary<Transform, RectTransform>();

    //血条世界空间偏移
    [Header("血条世界空间偏移")]
    public Vector3 WorldOffset = new Vector3(0, 1.5f, 0);

    // 字典保存血量条与显示时间
    private Dictionary<RectTransform, float> Dic;
    // 列表保存血量条
    private List<RectTransform> RectList;

    //存目标 Transform
    private Dictionary<RectTransform, Transform> TargetDic = new Dictionary<RectTransform, Transform>();

    private Camera mainCam;

    void Awake()
    {
        Dic = new Dictionary<RectTransform, float>();
        RectList = new List<RectTransform>();
        mainCam = Camera.main;
        instance = this;
    }

public void Show(Transform target, int health, int MaxHealth)
{
    RectTransform trans;

    // 如果该船已经有血条
    if (ShipBarDic.ContainsKey(target))
    {
        trans = ShipBarDic[target];

        // 刷新显示时间
        Dic[trans] = 2f;

        // 刷新血量
        Slider slider = trans.GetComponent<Slider>();
        slider.value = (float)health / MaxHealth;

        return;
    }

    //否则，创建新的血条
    GameObject obj = Instantiate(HealthBarPre, transform);

    Slider s = obj.GetComponent<Slider>();
    s.value = (float)health / MaxHealth;

    trans = obj.GetComponent<RectTransform>();

    RectList.Add(trans);
    Dic.Add(trans, 2f);
    TargetDic.Add(trans, target);

    //记录该船对应的血条
    ShipBarDic.Add(target, trans);
}


    void Update()
    {
        RectTransform delObj = null;

        for (int i = 0; i < RectList.Count; i++)
        {
            RectTransform trans = RectList[i];

            //倒计时
            Dic[trans] -= Time.deltaTime;
            if (Dic[trans] <= 0)
            {
                delObj = trans;
                break;
            }

            //每帧获取小船实时位置
            Transform target = TargetDic[trans];
            if (target == null)
            {
                delObj = trans;
                break;
            }

            Vector3 worldPos = target.position + WorldOffset;
            Vector3 screenPos = mainCam.WorldToScreenPoint(worldPos);

            trans.position = screenPos;
        }

      if (delObj != null)
    {
        Transform target = TargetDic[delObj];
        Dic.Remove(delObj);
        TargetDic.Remove(delObj);
        RectList.Remove(delObj);
        //同步移除船 → 血条映射
        if (target != null)
            ShipBarDic.Remove(target);
        Destroy(delObj.gameObject);
    }
    }
}
