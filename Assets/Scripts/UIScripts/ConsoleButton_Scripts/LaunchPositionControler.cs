using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class LaunchPositionController : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private Transform submarine;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private EngineTelegraph engineTelegraph;

    [Header("Launch Position Settings")]
    [SerializeField] private float requiredDepth = 3.8f;
    [SerializeField] private float tiltAngle = 15f;
    [SerializeField] private float tiltSpeed = 2f;
    [SerializeField] private float stopThreshold = 0.3f;

    private Button launchButton;
    private bool isTilting = false;
    private bool launchModeActive = false;

    private void OnEnable()
    {
        var root = controlRoomUI.rootVisualElement;
        launchButton = root.Q<Button>("Launch_Position_Button");

        if (launchButton != null)
            launchButton.clicked += OnLaunchClicked;
        else
            Debug.LogWarning("⚠️ 'Launch_Position_Button' not found in ControlRoomUI!");
    }

    private void OnLaunchClicked()
    {
        if (isTilting) return;

        // Ako smo već u Launch Mode → odmah isključi bez provera
        if (launchModeActive)
        {
            StartCoroutine(ToggleLaunchTilt());
            return;
        }

        // Provera samo za ulazak u Launch Mode
        if (rb.linearVelocity.magnitude > stopThreshold)
        {
            Debug.Log("❌ Cannot enter Launch Position while moving.");
            return;
        }

        if (submarine.position.y > -requiredDepth)
        {
            Debug.Log($"❌ Too shallow for Launch Position (need depth > {requiredDepth}m).");
            return;
        }

        StartCoroutine(ToggleLaunchTilt());
    }

    private IEnumerator ToggleLaunchTilt()
    {
        isTilting = true;

        float startZ = Normalize(submarine.localEulerAngles.z);
        float targetZ = launchModeActive ? 0f : tiltAngle;

        // ULAZ u launch mode → ugasi motore
        if (!launchModeActive && engineTelegraph != null)
        {
            engineTelegraph.DisableEngineControl();
            engineTelegraph.launchModeLock = true;
        }

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * tiltSpeed;
            float newZ = Mathf.Lerp(startZ, targetZ, t);

            submarine.localRotation = Quaternion.Euler(
                submarine.localEulerAngles.x,
                submarine.localEulerAngles.y,
                newZ
            );

            yield return null;
        }

        // Snap
        submarine.localRotation = Quaternion.Euler(
            submarine.localEulerAngles.x,
            submarine.localEulerAngles.y,
            targetZ
        );

        // Toggle state
        launchModeActive = !launchModeActive;

        // IZLAZ iz launch mode → uključi motore
        if (!launchModeActive && engineTelegraph != null)
        {
            engineTelegraph.launchModeLock = false;
        }

        isTilting = false;

        Debug.Log(launchModeActive ? "🚀 Launch Mode ON" : "✅ Launch Mode OFF");
    }

    private float Normalize(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}
