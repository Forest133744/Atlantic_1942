using UnityEngine;
using UnityEngine.UIElements;

public class HP_Air_UI_Sync : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private UIDocument fireControlUI;

    private Label controlRoomLabel;
    private Label fireControlLabel;

    private void OnEnable()
    {
        if (!controlRoomUI.gameObject.activeSelf) controlRoomUI.gameObject.SetActive(true);
        if (!fireControlUI.gameObject.activeSelf) fireControlUI.gameObject.SetActive(true);

        controlRoomLabel = controlRoomUI.rootVisualElement.Q<Label>("HPAirValue");
        fireControlLabel = fireControlUI.rootVisualElement.Q<Label>("HighPressureAir_Label");

        if (controlRoomLabel == null)
            Debug.LogWarning("⚠️ 'HPAirValue' not found in ControlRoom UI!");

        if (fireControlLabel == null)
            Debug.LogWarning("⚠️ 'HighPressureAir_Label' not found in FireControl UI!");
    }

    private void Update()
    {
        if (controlRoomLabel == null || fireControlLabel == null) return;

        // Sync value every frame (very cheap, labels are light)
        fireControlLabel.text = controlRoomLabel.text;
    }
}
