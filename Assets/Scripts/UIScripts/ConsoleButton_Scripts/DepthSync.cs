using UnityEngine;
using UnityEngine.UIElements;

public class DepthSync : MonoBehaviour
{
    [Header("UI Documents")]
    [SerializeField] private UIDocument MainUI;
    [SerializeField] private UIDocument ControlRoomUI;

    [Header("Submarine Reference")]
    [SerializeField] private Transform submarine;

    private Label depthValueLabel;   // iz MainUI
    private Label currentDepthLabel; // iz ControlRoomUI

    private void OnEnable()
    {
        // Uhvati root elemente oba UI-ja
        var mainRoot = MainUI.rootVisualElement;
        var controlRoot = ControlRoomUI.rootVisualElement;

        // Nađi labele po imenima iz UXML-a
        depthValueLabel = mainRoot.Q<Label>("Depth_Value");
        currentDepthLabel = controlRoot.Q<Label>("CurrentDepth");
    }

    private void Update()
    {
        if (submarine == null) return;

        // Pretpostavimo da je dubina negativna po Y osi
        float depth = Mathf.Abs(submarine.position.y);
        string depthText = depth.ToString("F0");

        // Ažuriraj obe labele
        if (depthValueLabel != null)
            depthValueLabel.text = depthText;

        if (currentDepthLabel != null)
            currentDepthLabel.text = depthText;
    }
}
