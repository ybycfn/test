using UnityEngine;
using UnityEngine.AI;

public class ai : MonoBehaviour
{
    [Header("Auto Assigned")]
    [HideInInspector] public Transform target;

    public WaterBoat boat;
    public bool canMove = true;
    private NavMeshAgent agent;

    void Awake()
    {
        // 1️⃣ 自动找 NavMeshAgent
        agent = GetComponent<NavMeshAgent>();

        // 2️⃣ 查找船体控制脚本
        boat = transform.parent.GetComponentInChildren<WaterBoat>();

        // 3️⃣ 自动找玩家 / 目标
        if (target == null)
        {
            GameObject castle = GameObject.FindGameObjectWithTag("Castle");
            if (castle != null)
                target = castle.transform;
        }
    }

    public void SetTarget(Transform t)
    {
        target = t;
    }

    void Start()
    {
        if (target != null)
            GetComponent<NavMeshAgent>().SetDestination(target.position);
    }

    void Update()
    {
        if (canMove)
        {
            if (boat == null) return;
            if (target == null || agent == null) return;
            if (!agent.isOnNavMesh) return;

            if (!agent.hasPath)
                agent.SetDestination(target.position);

            float y = Waves.instance.GetHeight(transform.position) + 3.5f;
            Vector3 position = new Vector3(
                transform.position.x,
                y,
                transform.position.z
            );

            boat.setposition(position);

            boat.transform.rotation = Quaternion.RotateTowards(
                boat.transform.rotation,
                transform.rotation,
                90f * Time.deltaTime
            );
        }
    }
}
