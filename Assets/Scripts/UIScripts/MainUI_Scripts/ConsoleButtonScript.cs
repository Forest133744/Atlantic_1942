using UnityEngine;
using UnityEngine.UIElements;

public class ConsoleButtonScript : MonoBehaviour
{
    [SerializeField] private UIDocument mainUI;
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private UIDocument fireControlUI;

    private Button consoleButton;
    private Button fireControlButton;

    private VisualElement controlRoot;
    private VisualElement fireControlRoot;

    private bool isConsoleOpen = false;

    private void OnEnable()
    {
        if (!mainUI.gameObject.activeSelf) mainUI.gameObject.SetActive(true);
        if (!controlRoomUI.gameObject.activeSelf) controlRoomUI.gameObject.SetActive(true);
        if (!fireControlUI.gameObject.activeSelf) fireControlUI.gameObject.SetActive(true);

        var mainRoot = mainUI.rootVisualElement;
        controlRoot = controlRoomUI.rootVisualElement;
        fireControlRoot = fireControlUI.rootVisualElement;

        controlRoot.style.display = DisplayStyle.None;
        fireControlRoot.style.display = DisplayStyle.None;

        consoleButton = mainRoot.Q<Button>("Console_Button");
        if (consoleButton == null)
        {
            Debug.LogError("❌ Dugme 'Console_Button' nije pronađeno u MainUI!");
            return;
        }
        consoleButton.clicked += ToggleConsole;

        fireControlButton = controlRoot.Q<Button>("Fire_Control_Button");
        if (fireControlButton != null)
        {
            fireControlButton.clicked += OpenFireControl;
        }
        else
        {
            Debug.LogWarning("⚠️ 'FireControl_Button' nije pronađeno u ControlRoomUI!");
        }
    }

    private void ToggleConsole()
    {
        // Ako je FireControl otvoren i kliknemo opet na Console_Button → zatvori sve
        if (fireControlRoot.style.display == DisplayStyle.Flex)
        {
            fireControlRoot.style.display = DisplayStyle.None;
            controlRoot.style.display = DisplayStyle.None;
            isConsoleOpen = false;
            return;
        }

        // Ako nije u FireControl, samo toggluj ControlRoom kao normalno
        isConsoleOpen = !isConsoleOpen;
        controlRoot.style.display = isConsoleOpen ? DisplayStyle.Flex : DisplayStyle.None;

        if (isConsoleOpen)
            controlRoot.BringToFront();
    }

    private void OpenFireControl()
    {
        controlRoot.style.display = DisplayStyle.None;
        fireControlRoot.style.display = DisplayStyle.Flex;
        fireControlRoot.BringToFront();
    }
}
