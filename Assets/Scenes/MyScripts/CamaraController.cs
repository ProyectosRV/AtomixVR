using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float rotateSpeed = 50f;
    public float zoomSpeed = 10f;
    public float moveSpeed = 5f;
    void Update()
    {
        if (Input.GetMouseButton(1)) // Right-click to rotate
        {
            float horizontal = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
            float vertical = -Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
            transform.Rotate(vertical, horizontal, 0);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        transform.position += transform.forward * scroll;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        Vector3 forward = Camera.main.transform.right;
        Vector3 right = -Camera.main.transform.forward;
        Vector3 move = (forward * input.x + -right * input.z) * moveSpeed * Time.deltaTime;
        transform.position += move;

    }
}
