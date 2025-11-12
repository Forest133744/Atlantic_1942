using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class DepthSetControl : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private UIDocument mainUI;

    [Header("Submarine")]
    [SerializeField] private Transform submarine;
    [SerializeField] private float diveSpeed = 2f;

    private Label hundredsLabel;
    private Label tenthsLabel;
    private Label onesLabel;
    private Button setDepthButton;

    private Label currentDepthMain;
    private Label currentDepthControl;

    private int hundreds;
    private int tenths;
    private int ones;

    private float targetDepth = 0f;
    private Coroutine diveRoutine;

    private VisualElement root;

    private void OnEnable()
    {
        root = controlRoomUI.rootVisualElement;

        hundredsLabel = root.Q<Label>("HundredsDepth");
        tenthsLabel   = root.Q<Label>("TensDepth");
        onesLabel     = root.Q<Label>("OnesDepth");
        setDepthButton = root.Q<Button>("Set_Depth_Button");

        currentDepthMain    = mainUI.rootVisualElement.Q<Label>("Depth_Value");
        currentDepthControl = root.Q<Label>("CurrentDepth");

        if (hundredsLabel == null || tenthsLabel == null || onesLabel == null || setDepthButton == null)
        {
            Debug.LogError("❌ DepthSetControl: UI elementi nisu pronađeni!");
            return;
        }

        // ✅ Uzmi trenutne vrednosti iz labela (da ne počinje od 000)
        hundreds = ParseLabelValue(hundredsLabel);
        tenths   = ParseLabelValue(tenthsLabel);
        ones     = ParseLabelValue(onesLabel);

        setDepthButton.clicked += SetTargetDepth;
    }

    private int ParseLabelValue(Label label)
    {
        if (label == null) return 0;
        int value;
        if (int.TryParse(label.text, out value))
            return Mathf.Clamp(value, 0, 9);
        return 0;
    }

    private void Update()
    {
        HandleLabelClick(hundredsLabel, ref hundreds);
        HandleLabelClick(tenthsLabel, ref tenths);
        HandleLabelClick(onesLabel, ref ones);
    }

    private void HandleLabelClick(Label label, ref int value)
    {
        if (label == null) return;

        // Fix za UI Toolkit middle element: koristi pick mode i full bounds
        var rect = label.worldBound;
        Vector2 mousePos = Input.mousePosition;
        mousePos.y = Screen.height - mousePos.y;

        if (rect.Contains(mousePos))
        {
            // ✅ Da se sigurno registruje klik i kad je label “u sredini”
            if (Input.GetMouseButtonDown(0))
            {
                value = (value + 1) % 10;
                label.text = value.ToString();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                value = (value - 1 + 10) % 10;
                label.text = value.ToString();
            }
        }
    }

    private void SetTargetDepth()
    {
        int combined = hundreds * 100 + tenths * 10 + ones;
        targetDepth = -combined;

        Debug.Log($"🎯 Target depth set to {combined} meters");

        if (diveRoutine != null)
            StopCoroutine(diveRoutine);

        diveRoutine = StartCoroutine(MoveToDepth());
    }

    private IEnumerator MoveToDepth()
    {
        while (Mathf.Abs(submarine.position.y - targetDepth) > 0.05f)
        {
            float newY = Mathf.MoveTowards(submarine.position.y, targetDepth, diveSpeed * Time.deltaTime);
            submarine.position = new Vector3(submarine.position.x, newY, submarine.position.z);

            int depthValue = Mathf.RoundToInt(Mathf.Abs(submarine.position.y));
            UpdateDepthLabels(depthValue);

            yield return null;
        }

        Debug.Log($"✅ Reached target depth: {Mathf.Abs(targetDepth)} m");
    }

    private void UpdateDepthLabels(int depth)
    {
        if (currentDepthMain != null)
            currentDepthMain.text = $"{depth}";
        if (currentDepthControl != null)
            currentDepthControl.text = $"{depth}";
    }
}
