using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ai : MonoBehaviour
{
    // Start is called before the first frame update
    public Transform target;
    public Transform Boat;
    private NavMeshAgent agent;
    private WaterBoat boat;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(target.position);
        agent.isStopped = false;
        boat = Boat.GetComponent<WaterBoat>();
    }
    
    // Update is called once per frame
    void Update()
    {
        float y = Waves.instance.GetHeight(transform.position) + 3.5f;
        float x = transform.position.x;
        float z = transform.position.z;
        Vector3 position = new Vector3(x, y, z);
        boat.setposition(position);
        boat.transform.rotation = Quaternion.RotateTowards(boat.transform.rotation, transform.rotation, 90 * Time.deltaTime);
    }
}
