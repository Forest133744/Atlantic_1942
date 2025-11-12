using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class EmergencyBlow : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private Transform submarine;
    [SerializeField] private EngineTelegraph engineTelegraph;

    [Header("Blow Settings")]
    [SerializeField] private float riseSpeed = 6f;
    [SerializeField] private float tiltAngle = 45f;
    [SerializeField] private float tiltSpeed = 3f;
    [SerializeField] private float targetSurfaceY = 0f;
    [SerializeField] private float hpAirReduction = 45f;

    private Button emergencyButton;
    private Label hpAirLabel;

    private float hpAirValue;
    private bool isBlowing = false;

    private void OnEnable()
    {
        var root = controlRoomUI.rootVisualElement;

        emergencyButton = root.Q<Button>("EmergencyButton");
        hpAirLabel = root.Q<Label>("HPAirValue");

        emergencyButton.clicked += OnEmergencyClicked;
    }

    private void OnEmergencyClicked()
    {
        hpAirValue = ParseHPValueFromLabel();

        if (!isBlowing && hpAirValue >= hpAirReduction)
        {
            // ✅ Zaustavi podmornicu odmah i brzo
            if (engineTelegraph != null)
                engineTelegraph.ForceFullStop(0.6f);

            StartCoroutine(EmergencyBlowRoutine());
        }
        else if (hpAirValue < hpAirReduction)
        {
            Debug.Log("⚠️ Nema dovoljno HP Air za emergency blow!");
        }
    }

    private IEnumerator EmergencyBlowRoutine()
    {
        isBlowing = true;

        hpAirValue -= hpAirReduction;
        hpAirValue = Mathf.Clamp(hpAirValue, 0f, 100f);
        UpdateLabel();

        float startY = submarine.position.y;
        float totalDistance = Mathf.Abs(targetSurfaceY - startY);
        float currentTilt = 0f;

        if (totalDistance < 0.1f)
        {
            isBlowing = false;
            yield break;
        }

        while (Mathf.Abs(submarine.position.y - targetSurfaceY) > 0.05f)
        {
            float currentDistance = Mathf.Abs(submarine.position.y - startY);
            float progress = Mathf.Clamp01(currentDistance / totalDistance);

            float targetTilt = (1f - progress) * -tiltAngle;
            currentTilt = Mathf.Lerp(currentTilt, targetTilt, Time.deltaTime * tiltSpeed);

            submarine.localRotation = Quaternion.Euler(
                submarine.localEulerAngles.x,
                submarine.localEulerAngles.y,
                currentTilt
            );

            Vector3 pos = submarine.position;
            pos.y = Mathf.MoveTowards(pos.y, targetSurfaceY, riseSpeed * Time.deltaTime);
            submarine.position = pos;

            yield return null;
        }

        float smoothReturn = 0f;
        while (smoothReturn < 1f)
        {
            smoothReturn += Time.deltaTime * tiltSpeed;
            float easedTilt = Mathf.Lerp(currentTilt, 0f, smoothReturn);

            submarine.localRotation = Quaternion.Euler(
                submarine.localEulerAngles.x,
                submarine.localEulerAngles.y,
                easedTilt
            );

            yield return null;
        }

        isBlowing = false;
        Debug.Log("✅ Emergency Blow Complete – Submarine Surfaced Smoothly!");
    }

    private void UpdateLabel()
    {
        hpAirLabel.text = $"{hpAirValue:F0}%";
    }

    private float ParseHPValueFromLabel()
    {
        string text = hpAirLabel.text.Replace("%", "").Trim();

        if (float.TryParse(text, out float value))
            return Mathf.Clamp(value, 0f, 100f);

        return 0f;
    }
}
