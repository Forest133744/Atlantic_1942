using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform submarine; // podmornica
    public Transform cameraTransform;
    public float zoomSpeed = 5f;
    public float rotationSpeed = 100f;
    public float minZoom = 5f;
    public float maxZoom = 30f;
    public bool followSubmarine = true;

    private float currentZoom = 10f;
    private Vector3 currentRotation = Vector3.zero;

    void Update()
    {
        // Scroll za zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        currentZoom -= scroll * zoomSpeed;
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);

        // Desni klik za rotaciju kamere
        if (Input.GetMouseButton(1))
        {
            currentRotation.y += Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            currentRotation.x -= Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;
            currentRotation.x = Mathf.Clamp(currentRotation.x, 5, 80); // ograniči ugao
        }

        // Space – uključuje/isključuje praćenje
        if (Input.GetKeyDown(KeyCode.Space))
        {
            followSubmarine = !followSubmarine;
        }
    }

    void LateUpdate()
    {
        if (followSubmarine && submarine != null)
        {
            transform.position = submarine.position;
        }

        transform.rotation = Quaternion.Euler(currentRotation);
        cameraTransform.localPosition = new Vector3(0, 0, -currentZoom);
    }
}
