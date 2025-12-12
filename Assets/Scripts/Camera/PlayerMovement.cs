using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("移动参数")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("摄像机参考")]
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 moveDirection;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null)
            cameraTransform = Camera.main.transform; // 自动获取
    }

    void Update()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(h, 0, v).normalized;

        // 始终根据摄像机方向移动
        if (inputDir.sqrMagnitude > 0.01f)
        {
            Vector3 camForward = Vector3.Scale(cameraTransform.forward, new Vector3(1, 0, 1)).normalized;
            Vector3 camRight = Vector3.Scale(cameraTransform.right, new Vector3(1, 0, 1)).normalized;
            Vector3 moveDir = camForward * v + camRight * h;
            moveDir.Normalize();

            // 平滑旋转角色朝向
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

            // 移动
            moveDirection = moveDir * moveSpeed;
        }
        else
        {
            moveDirection = Vector3.zero;
        }

        // 重力
        if (controller.isGrounded)
            verticalVelocity = -2f;
        else
            verticalVelocity += Physics.gravity.y * Time.deltaTime;

        moveDirection.y = verticalVelocity;

        // 关键：在 Update 里移动，用相机最新方向
        controller.Move(moveDirection * Time.deltaTime);
    }
}
