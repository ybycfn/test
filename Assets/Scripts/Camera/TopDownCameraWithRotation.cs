using UnityEngine;

public class TopDownCameraWithRotation : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform target;

    [Header("摄像机设置")]
    public float distance = 15f;
    public float smoothSpeed = 5f;

    [Header("距离设置")]
    public float minDistance = 10f;
    public float maxDistance = 50f;
    public float zoomSpeed = 5f;

    [Header("旋转设置")]
    public bool enableRotation = true;
    public float rotationSpeed = 2f;
    public KeyCode rotationKey = KeyCode.Mouse1; // 右键旋转

    [Header("视角限制")]
    public float minVerticalAngle = 10f;  // 最小垂直角度（避免完全水平）
    public float maxVerticalAngle = 80f;  // 最大垂直角度（避免完全垂直）

    private float currentHorizontalAngle = 0f;
    private float currentVerticalAngle = 45f; // 默认45度俯角
    private Vector3 currentOffset;

    void Start()
    {
        // 初始化摄像机位置
        if (target != null)
        {
            SetupInitialCameraPosition();
        }

        // 计算初始偏移
        CalculateCameraPosition();
    }

    void LateUpdate()
    {
        if (target == null) return;

        HandleRotation();
        HandleZoom(); // 新增：处理缩放
        FollowTarget();
    }

    void HandleRotation()
    {
        if (enableRotation && Input.GetKey(rotationKey))
        {
            // 水平旋转
            currentHorizontalAngle += Input.GetAxis("Mouse X") * rotationSpeed;

            // 垂直旋转
            currentVerticalAngle -= Input.GetAxis("Mouse Y") * rotationSpeed;
            currentVerticalAngle = Mathf.Clamp(currentVerticalAngle, minVerticalAngle, maxVerticalAngle);
        }

        // 计算摄像机位置
        CalculateCameraPosition();
    }

    void HandleZoom()
    {
        // 获取鼠标滚轮输入
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            // 根据滚轮方向调整距离
            distance -= scroll * zoomSpeed;

            // 限制距离在最小和最大值之间
            distance = Mathf.Clamp(distance, minDistance, maxDistance);

            // 距离改变后重新计算摄像机位置
            CalculateCameraPosition();
        }
    }

    void CalculateCameraPosition()
    {
        // 将角度转换为弧度
        float horizontalRad = currentHorizontalAngle * Mathf.Deg2Rad;
        float verticalRad = currentVerticalAngle * Mathf.Deg2Rad;

        // 计算球面坐标
        float x = distance * Mathf.Sin(verticalRad) * Mathf.Sin(horizontalRad);
        float z = distance * Mathf.Sin(verticalRad) * Mathf.Cos(horizontalRad);
        float y = distance * Mathf.Cos(verticalRad);

        // 设置偏移量
        currentOffset = new Vector3(x, y, z);
    }

    void FollowTarget()
    {
        if (target == null) return;

        // 计算期望的摄像机位置
        Vector3 desiredPosition = target.position + currentOffset;

        // 平滑移动摄像机
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // 始终看向目标
        transform.LookAt(target.position);
    }

    void SetupInitialCameraPosition()
    {
        CalculateCameraPosition();
        Vector3 desiredPosition = target.position + currentOffset;
        transform.position = desiredPosition;
        transform.LookAt(target.position);
    }

    // 在编辑器中可视化摄像机位置
    void OnDrawGizmosSelected()
    {
        if (target != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(target.position, transform.position);
            Gizmos.DrawWireSphere(transform.position, 0.5f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(target.position, 0.3f);

            // 显示距离范围
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(target.position, minDistance);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(target.position, maxDistance);
        }
    }

    // 公共方法，用于外部控制摄像机旋转
    public void SetCameraRotation(float horizontalAngle, float verticalAngle)
    {
        currentHorizontalAngle = horizontalAngle;
        currentVerticalAngle = Mathf.Clamp(verticalAngle, minVerticalAngle, maxVerticalAngle);
        CalculateCameraPosition();
    }

    // 公共方法，用于外部控制摄像机距离
    public void SetCameraDistance(float newDistance)
    {
        distance = Mathf.Clamp(newDistance, minDistance, maxDistance);
        CalculateCameraPosition();
    }

    // 获取当前摄像机旋转角度
    public Vector2 GetCameraRotation()
    {
        return new Vector2(currentHorizontalAngle, currentVerticalAngle);
    }

    // 获取当前摄像机距离
    public float GetCameraDistance()
    {
        return distance;
    }
}