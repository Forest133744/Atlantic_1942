using UnityEngine;
using UnityEngine.UIElements;

public class FireControlBackButton : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private UIDocument fireControlUI;

    private Button backButton;
    private VisualElement controlRoot;
    private VisualElement fireRoot;

    private void OnEnable()
    {
        if (!controlRoomUI.gameObject.activeSelf) controlRoomUI.gameObject.SetActive(true);
        if (!fireControlUI.gameObject.activeSelf) fireControlUI.gameObject.SetActive(true);

        controlRoot = controlRoomUI.rootVisualElement;
        fireRoot = fireControlUI.rootVisualElement;

        backButton = fireRoot.Q<Button>("Back_Button");

        if (backButton != null)
        {
            backButton.clicked += BackToControlRoom;
        }
        else
        {
            Debug.LogWarning("⚠️ FireControlBackButton: 'Back_Button' not found in FireControl UI!");
        }
    }

    private void BackToControlRoom()
    {
        fireRoot.style.display = DisplayStyle.None;
        controlRoot.style.display = DisplayStyle.Flex;
        controlRoot.BringToFront();
    }
}
