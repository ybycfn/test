using UnityEngine;

public class IceTrailController : MonoBehaviour
{
    public TrailRenderer trail;
    public CharacterController controller;
    public float minSpeed = 0.1f;

    void Update()
    {
        if (controller.velocity.magnitude > minSpeed)
        {
            trail.emitting = true;
        }
        else
        {
            trail.emitting = false;
        }
    }
}
