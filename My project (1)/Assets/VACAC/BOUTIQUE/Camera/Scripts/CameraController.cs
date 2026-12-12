using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float zoomSpeed = 1.5f;
    public float rotateSpeed = 60f;
    public float tiltSpeed = 40f;

    void Update()
    {
        // WASD / arrows: pan along the ground
        Vector3 fwd = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        Vector3 move = fwd * Input.GetAxisRaw("Vertical") + right * Input.GetAxisRaw("Horizontal");
        transform.position += move * moveSpeed * Time.deltaTime;

        // Scroll wheel: zoom in and out
        transform.position += transform.forward * Input.mouseScrollDelta.y * zoomSpeed;

        // Q / E: turn left and right
        float turn = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
        transform.Rotate(0f, turn * rotateSpeed * Time.deltaTime, 0f, Space.World);

        float lift = (Input.GetKey(KeyCode.Space) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftControl) ? 1f : 0f);
        transform.position += Vector3.up * lift * moveSpeed * Time.deltaTime;

        // Page Up / Page Down: tilt the view up and down
        float tilt = (Input.GetKey(KeyCode.PageUp) ? 1f : 0f) - (Input.GetKey(KeyCode.PageDown) ? 1f : 0f);
        if (tilt != 0f)
        {
            float pitch = transform.eulerAngles.x;
            if (pitch > 180f) pitch -= 360f;
            pitch = Mathf.Clamp(pitch - tilt * tiltSpeed * Time.deltaTime, -20f, 85f);
            transform.rotation = Quaternion.Euler(pitch, transform.eulerAngles.y, 0f);
        }
    }
}