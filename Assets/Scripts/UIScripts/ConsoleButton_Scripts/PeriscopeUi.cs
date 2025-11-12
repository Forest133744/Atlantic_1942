using UnityEngine;
using UnityEngine.UIElements;

public class PeriscopeUI : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private PeriscopeController periscopeController;

    private Button periscopeButton;

    private void OnEnable()
    {
        var root = controlRoomUI.rootVisualElement;

        // Naziv dugmeta u UXML-u mora biti tačan
        periscopeButton = root.Q<Button>("Periscope_Up_Button");

        if (periscopeButton != null)
        {
            periscopeButton.RegisterCallback<ClickEvent>(OnPeriscopeButtonClicked);
        }
        else
        {
            Debug.LogError("❌ Periscope_Up_Button not found in ControlRoomUI!");
        }
    }

    private void OnPeriscopeButtonClicked(ClickEvent evt)
    {
        periscopeController.TogglePeriscope();
    }
}
