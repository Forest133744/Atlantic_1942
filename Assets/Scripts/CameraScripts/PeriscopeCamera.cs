using UnityEngine;

public class PeriscopeCamera : MonoBehaviour
{
    [Header("References")]
    public Camera MainCamera;
    public Camera Periscope_Camera;

    private bool periscopeActive = false;

    void Start()
    {
        MainCamera.enabled = true;
        Periscope_Camera.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // nema rotacije
        // nema zooma
    }

    public void TogglePeriscope()
    {
        periscopeActive = !periscopeActive;

        MainCamera.enabled = !periscopeActive;
        Periscope_Camera.enabled = periscopeActive;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
