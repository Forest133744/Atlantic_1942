using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class EngineTelegraph : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private UIDocument mainUI;
    [SerializeField] private Rigidbody submarineRb;

    [Header("Engine Settings")]
    [SerializeField] private float thrustForce = 15f;
    [SerializeField] private float brakingForce = 20f;
    [SerializeField] private float speedSmooth = 2f;
    [SerializeField] private float engineShutdownSmooth = 0.2f;

    private Label speedLabel;
    private Dictionary<string, float> engineSpeeds;
    private Coroutine throttleRoutine;
    private Coroutine shutdownRoutine;
    private float targetSpeed = 0f;

    private bool engineControlEnabled = false;

    private Button engineControlOnButton;
    private Button engineControlOffButton;

    // 🚫 Ovaj lock blokira engine kontrole dok je Launch Mode ON
    [HideInInspector] public bool launchModeLock = false;

    private void OnEnable()
    {
        var controlRoot = controlRoomUI.rootVisualElement;
        var mainRoot = mainUI.rootVisualElement;

        speedLabel = mainRoot.Q<Label>("Speed_Value");
        if (speedLabel == null)
        {
            Debug.LogError("❌ Label 'Speed_Value' nije pronađen u MainUI!");
            return;
        }

        engineControlOnButton = controlRoot.Q<Button>("Engine_Control_On");
        engineControlOffButton = controlRoot.Q<Button>("Engine_Control_Off");

        if (engineControlOnButton != null)
            engineControlOnButton.clicked += EnableEngineControl;
        if (engineControlOffButton != null)
            engineControlOffButton.clicked += DisableEngineControl;

        engineSpeeds = new Dictionary<string, float>()
        {
            { "Engine13", 2.5f },
            { "Engine23", 5f },
            { "EngineFull", 10f },
            { "EngineFlank", 12f },
            { "EngineStop", 0f },
            { "EngineReverse", -5f }
        };

        foreach (var entry in engineSpeeds)
        {
            var btn = controlRoot.Q<Button>(entry.Key);
            if (btn != null)
            {
                btn.clicked += () => OnEngineButtonClicked(entry.Value);
            }
        }
    }

    public void EnableEngineControl()
    {
        if (launchModeLock)
        {
            Debug.Log("⛔ Cannot enable engines during Launch Mode!");
            return;
        }

        engineControlEnabled = true;
        Debug.Log("🟢 ENGINE CONTROL ENABLED");
    }

    public void DisableEngineControl()
    {
        if (!engineControlEnabled) return;

        engineControlEnabled = false;
        Debug.Log("🔴 ENGINE CONTROL DISABLED — slowing down...");

        if (throttleRoutine != null)
            StopCoroutine(throttleRoutine);

        if (shutdownRoutine != null)
            StopCoroutine(shutdownRoutine);

        shutdownRoutine = StartCoroutine(SlowDownToStop());
    }

    private void OnEngineButtonClicked(float newTargetSpeed)
    {
        if (launchModeLock)
        {
            Debug.Log("⛔ Engines locked — Launch Mode active!");
            return;
        }

        if (!engineControlEnabled)
        {
            Debug.Log("⚠️ Engine control is OFF — cannot engage engine!");
            return;
        }

        targetSpeed = newTargetSpeed;

        if (throttleRoutine != null)
            StopCoroutine(throttleRoutine);

        throttleRoutine = StartCoroutine(EngineRoutine());
    }

    private IEnumerator EngineRoutine()
    {
        while (engineControlEnabled)
        {
            Vector3 horizontalVel = new Vector3(submarineRb.linearVelocity.x, 0, submarineRb.linearVelocity.z);
            float currentSpeed = horizontalVel.magnitude;

            Vector3 direction = -submarineRb.transform.right;
            if (targetSpeed < 0f) direction *= -1f;

            float absTarget = Mathf.Abs(targetSpeed);

            if (currentSpeed < absTarget - 0.2f)
            {
                submarineRb.AddForce(direction * thrustForce, ForceMode.Force);
            }
            else if (currentSpeed > absTarget + 0.2f)
            {
                submarineRb.AddForce(-direction * brakingForce, ForceMode.Force);
            }
            else
            {
                Vector3 desiredVel = direction * targetSpeed;
                submarineRb.linearVelocity = Vector3.Lerp(submarineRb.linearVelocity, desiredVel, Time.deltaTime * speedSmooth);
            }

            submarineRb.linearVelocity = Vector3.ClampMagnitude(submarineRb.linearVelocity, 25f);

            float signedSpeed = Vector3.Dot(submarineRb.linearVelocity, -submarineRb.transform.right);
            UpdateSpeedLabel(signedSpeed);

            yield return null;
        }
    }

    private IEnumerator SlowDownToStop()
    {
        Vector3 startVel = submarineRb.linearVelocity;
        float elapsed = 0f;

        while (submarineRb.linearVelocity.magnitude > 0.05f)
        {
            elapsed += Time.deltaTime * engineShutdownSmooth;
            submarineRb.linearVelocity = Vector3.Lerp(startVel, Vector3.zero, elapsed);

            float signedSpeed = Vector3.Dot(submarineRb.linearVelocity, -submarineRb.transform.right);
            UpdateSpeedLabel(signedSpeed);

            yield return null;
        }

        submarineRb.linearVelocity = Vector3.zero;
        UpdateSpeedLabel(0f);
    }

    public void ForceFullStop(float duration = 0.8f)
    {
        if (shutdownRoutine != null)
            StopCoroutine(shutdownRoutine);
        if (throttleRoutine != null)
            StopCoroutine(throttleRoutine);

        shutdownRoutine = StartCoroutine(ForceStopRoutine(duration));
    }

    private IEnumerator ForceStopRoutine(float duration)
    {
        Vector3 startVel = submarineRb.linearVelocity;
        float elapsed = 0f;

        while (submarineRb.linearVelocity.magnitude > 0.05f)
        {
            elapsed += Time.deltaTime / duration;
            submarineRb.linearVelocity = Vector3.Lerp(startVel, Vector3.zero, elapsed);

            float signedSpeed = Vector3.Dot(submarineRb.linearVelocity, -submarineRb.transform.right);
            UpdateSpeedLabel(signedSpeed);

            yield return null;
        }

        submarineRb.linearVelocity = Vector3.zero;
        UpdateSpeedLabel(0f);
    }

    private void UpdateSpeedLabel(float signedSpeed)
    {
        if (speedLabel == null) return;
        speedLabel.text = $"{signedSpeed:F0}";
    }
}
