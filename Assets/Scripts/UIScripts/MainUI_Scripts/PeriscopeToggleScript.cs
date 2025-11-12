using UnityEngine;
using UnityEngine.UIElements;

public class PeriscopeToggler : MonoBehaviour
{
    [Header("KAMERE")]
    public Camera MainCamera;
    public Camera Camera_Periscope;

    [Header("UI Toolkit")]
    public UIDocument MainUI;         // UI sa dugmetom "Periscope" i "Console_Button"
    public UIDocument PeriscopeUI;    // UI sa dugmetom "Periscope_Back_Button"

    [Header("Ostali UI-jevi")]
    public UIDocument ConsoleButtonUI;
    public UIDocument FireControlUI;
    public UIDocument DamageControlUI;

    private VisualElement periscopeRoot;

    private void Start()
    {
        MainCamera.enabled = true;
        Camera_Periscope.enabled = false;

        if (MainUI == null || PeriscopeUI == null || MainCamera == null || Camera_Periscope == null)
        {
            Debug.LogError("Nedostaju reference!");
            return;
        }

        periscopeRoot = PeriscopeUI.rootVisualElement;
        periscopeRoot.style.display = DisplayStyle.None;

        var mainRoot = MainUI.rootVisualElement;

        var periscopeButton = mainRoot.Q<Button>("Periscope");
        var consoleButton = mainRoot.Q<Button>("Console_Button");

        // === Periscope dugme ===
        if (periscopeButton != null)
        {
            periscopeButton.clicked += () =>
            {
                // Gasi sve ostale UI-jeve
                HideUI(ConsoleButtonUI);
                HideUI(FireControlUI);
                HideUI(DamageControlUI);

                EnterPeriscopeMode();
            };
        }

        // === Console dugme ===
        if (consoleButton != null)
        {
            consoleButton.clicked += () =>
            {
                // Ako je Periscope aktivan, ugasi ga i upali Console UI
                if (periscopeRoot.style.display == DisplayStyle.Flex)
                {
                    ExitPeriscopeMode();
                    ShowUI(ConsoleButtonUI);
                    return;
                }

                
            };
        }

        // === Back dugme iz Periscope UI ===
        var backButton = periscopeRoot.Q<Button>("Periscope_Back_Button");

        if (backButton != null)
        {
            backButton.clicked += ExitPeriscopeMode;
        }
    }

    private void EnterPeriscopeMode()
    {
        MainCamera.enabled = false;
        Camera_Periscope.enabled = true;
        periscopeRoot.style.display = DisplayStyle.Flex;
    }

    private void ExitPeriscopeMode()
    {
        Camera_Periscope.enabled = false;
        MainCamera.enabled = true;
        periscopeRoot.style.display = DisplayStyle.None;
    }

    private void HideUI(UIDocument uiDoc)
    {
        if (uiDoc == null) return;
        var root = uiDoc.rootVisualElement;
        if (root.style.display == DisplayStyle.Flex)
        {
            root.style.display = DisplayStyle.None;
        }
    }

    private void ShowUI(UIDocument uiDoc)
    {
        if (uiDoc == null) return;
        var root = uiDoc.rootVisualElement;
        root.style.display = DisplayStyle.Flex;
    }

    private bool IsVisible(UIDocument uiDoc)
    {
        if (uiDoc == null) return false;
        return uiDoc.rootVisualElement.style.display == DisplayStyle.Flex;
    }
}
