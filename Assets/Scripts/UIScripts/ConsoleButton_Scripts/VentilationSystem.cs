using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class VentilationSystem : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private Transform submarine;
    [SerializeField] private float fillSpeed = 1f; // procenta po sekundi

    private Button ventButton;
    private Label hpAirLabel;

    private float hpAirValue;
    private bool isFilling = false;

    private void OnEnable()
    {
        var root = controlRoomUI.rootVisualElement;

        ventButton = root.Q<Button>("VentButton");
        hpAirLabel = root.Q<Label>("HPAirValue");

        if (ventButton == null || hpAirLabel == null)
        {
            Debug.LogError("❌ VentButton ili HPAirValue nije pronađen u ControlRoomUI!");
            return;
        }

        ventButton.clicked += OnVentClicked;
    }

    private void Update()
    {
        // Ako je podmornica zaronila ispod -1 → odmah prekini ventilaciju
        if (submarine.position.y < -1f && isFilling)
        {
            StopAllCoroutines();
            isFilling = false;
            Debug.Log("⚠️ Ventilacija prekinuta: podmornica je ispod površine!");
        }
    }

    private void OnVentClicked()
    {
        // Učitaj trenutnu vrednost iz labela (npr. ako je smanjena od strane drugog sistema)
        hpAirValue = ParseHPValueFromLabel();

        // Radi samo ako smo blizu površine
        if (submarine.position.y > -0.5f)
        {
            if (!isFilling && hpAirValue < 100f)
            {
                StartCoroutine(FillAir());
            }
        }
        else
        {
            Debug.Log("❌ Ne možeš ventilisati dok si ispod površine!");
        }
    }

    private IEnumerator FillAir()
    {
        isFilling = true;

        while (hpAirValue < 100f)
        {
            // Ako je zaronio → prekini odmah
            if (submarine.position.y < -1f)
            {
                Debug.Log("⚠️ Prekid ventilacije: podmornica zaronila.");
                break;
            }

            hpAirValue += fillSpeed * Time.deltaTime;
            hpAirValue = Mathf.Clamp(hpAirValue, 0f, 100f);
            UpdateLabel();
            yield return null;
        }

        isFilling = false;
        Debug.Log("✅ HP Air Tank Full!");
    }

    private void UpdateLabel()
    {
        if (hpAirLabel != null)
            hpAirLabel.text = $"{hpAirValue:F0}%";
    }

    private float ParseHPValueFromLabel()
    {
        if (hpAirLabel == null || string.IsNullOrEmpty(hpAirLabel.text))
            return 0f;

        string text = hpAirLabel.text.Replace("%", "").Trim();

        if (float.TryParse(text, out float value))
            return Mathf.Clamp(value, 0f, 100f);

        return 0f;
    }
}
