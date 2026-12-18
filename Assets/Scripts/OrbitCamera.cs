using UnityEngine;

[RequireComponent(typeof(Camera))]
public class OrbitCamera : MonoBehaviour
{
    [SerializeField, Min(1f)] private float distance = 6f;
    [SerializeField, Min(0.1f)] private float sensitivity = 3f;
    [SerializeField, Min(1f)] private float keyboardSpeed = 100f;
    [SerializeField, Range(5f, 60f)] private float minPitch = 10f;
    [SerializeField, Range(5f, 80f)] private float maxPitch = 60f;

    private Player player;
    private float yaw;
    private float pitch;
    private bool dragging;

    private void Awake()
    {
        player = GetComponentInParent<Player>();
        yaw = transform.localEulerAngles.y;
        pitch = transform.localEulerAngles.x;
        PositionCamera();
    }

    private void LateUpdate()
    {
        if (player == null || player.cart == null || !player.cart.Playing)
        {
            ReleaseCursor();
            return;
        }

        Vector2 direction = Vector2.zero;
        if (Input.GetKey(KeyCode.J)) direction.x -= 1f;
        if (Input.GetKey(KeyCode.L)) direction.x += 1f;
        if (Input.GetKey(KeyCode.I)) direction.y += 1f;
        if (Input.GetKey(KeyCode.K)) direction.y -= 1f;
        Vector2 rotation = direction * (keyboardSpeed * Time.deltaTime);

        if (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(1))
        {
            if (!dragging)
            {
                dragging = true;
                Cursor.lockState = CursorLockMode.Locked;
            }
            rotation.x += Input.GetAxis("Mouse X") * sensitivity;
            rotation.y += Input.GetAxis("Mouse Y") * sensitivity;
        }
        else
        {
            ReleaseCursor();
        }

        if (rotation == Vector2.zero)
            return;

        yaw += rotation.x;
        pitch -= rotation.y;
        PositionCamera();
    }

    private void PositionCamera()
    {
        pitch = Mathf.Clamp(pitch, minPitch, Mathf.Max(minPitch, maxPitch));
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.SetLocalPositionAndRotation(rotation * (Vector3.back * distance), rotation);
    }

    private void ReleaseCursor()
    {
        if (dragging)
        {
            dragging = false;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void OnDisable() => ReleaseCursor();

    private void OnApplicationFocus(bool focused)
    {
        if (!focused)
            ReleaseCursor();
    }
}
