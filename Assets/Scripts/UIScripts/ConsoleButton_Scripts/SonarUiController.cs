using UnityEngine;
using UnityEngine.UIElements;

public class SonarUIController : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private SonarBlipSystem blipSystem;
    [SerializeField] private SonarScript sonarScript;

    private Button btnOn;
    private Button btnOff;

    private void OnEnable()
    {
        var root = controlRoomUI.rootVisualElement;

        btnOn = root.Q<Button>("Sonar_Mode_On");
        btnOff = root.Q<Button>("Sonar_Mode_Off");

        btnOn.clicked += () => SetSonar(true);
        btnOff.clicked += () => SetSonar(false);

        SetSonar(false); // Default OFF
    }

    private void SetSonar(bool state)
    {
        blipSystem.SetSonarState(state);
        sonarScript.enabled = state;
    }
}
