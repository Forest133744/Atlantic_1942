using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class CourseSetControl : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private UIDocument mainUI;
    [SerializeField] private Transform submarine;

    [Header("Settings")]
    [SerializeField] private float turnSpeed = 20f; // stepeni po sekundi

    private Label hundredsLabel;
    private Label tensLabel;
    private Label onesLabel;
    private Button setCourseButton;

    private Label currentCourseMain;
    private Label currentCourseControl;

    private int hundreds;
    private int tens;
    private int ones;

    private float targetCourse = 0f;
    private Coroutine turnRoutine;

    private void OnEnable()
    {
        if (controlRoomUI == null || mainUI == null || submarine == null)
        {
            Debug.LogError("❌ Poveži ControlRoomUI, MainUI i Submarine u Inspectoru!");
            return;
        }

        var controlRoot = controlRoomUI.rootVisualElement;
        var mainRoot = mainUI.rootVisualElement;

        hundredsLabel = controlRoot.Q<Label>("HundredsCourse");
        tensLabel     = controlRoot.Q<Label>("TensCourse");
        onesLabel     = controlRoot.Q<Label>("OnesCourse");
        setCourseButton = controlRoot.Q<Button>("Set_Course");

        // Labeli za prikaz trenutnog kursa
        currentCourseMain   = mainRoot.Q<Label>("Course_Value");
        currentCourseControl= controlRoot.Q<Label>("CurrentCourse");

        if (hundredsLabel == null || tensLabel == null || onesLabel == null || setCourseButton == null)
        {
            Debug.LogError("❌ CourseSetControl: UI elementi nisu pronađeni!");
            return;
        }

        // inicijalne vrednosti iz labela
        hundreds = ParseLabelValue(hundredsLabel);
        tens     = ParseLabelValue(tensLabel);
        ones     = ParseLabelValue(onesLabel);

        setCourseButton.clicked += SetTargetCourse;
    }

    private int ParseLabelValue(Label label)
    {
        int val;
        if (int.TryParse(label.text, out val))
            return Mathf.Clamp(val, 0, 9);
        return 0;
    }

    private void Update()
    {
        HandleLabelClick(hundredsLabel, ref hundreds, isHundreds: true);
        HandleLabelClick(tensLabel, ref tens, isHundreds: false);
        HandleLabelClick(onesLabel, ref ones, isHundreds: false);

        ApplyCourseLimits();

        // U svakom trenutku ažuriraj trenutni kurs na UI-ju
        float currentY = submarine.eulerAngles.y;
        int roundedCourse = Mathf.RoundToInt(currentY) % 360;
        UpdateCourseLabels(roundedCourse);
    }

    private void HandleLabelClick(Label label, ref int value, bool isHundreds)
    {
        if (label == null) return;

        var rect = label.worldBound;
        Vector2 mousePos = Input.mousePosition;
        mousePos.y = Screen.height - mousePos.y;

        if (rect.Contains(mousePos))
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (isHundreds)
                    value = (value + 1) % 4; // 0–3
                else
                    value = (value + 1) % 10;
            }
            else if (Input.GetMouseButtonDown(1))
            {
                if (isHundreds)
                    value = (value - 1 + 4) % 4;
                else
                    value = (value - 1 + 10) % 10;
            }

            label.text = value.ToString();
        }
    }

    private void ApplyCourseLimits()
    {
        // Ako su stotine 3, desetine idu samo do 6
        if (hundreds == 3 && tens > 6)
        {
            tens = 6;
            tensLabel.text = "6";
        }

        // Ako su stotine 3 i desetine 6, jedinica mora biti 0
        if (hundreds == 3 && tens == 6)
        {
            ones = 0;
            onesLabel.text = "0";
        }
    }

    private void SetTargetCourse()
    {
        int combined = hundreds * 100 + tens * 10 + ones;
        if (combined >= 360) combined -= 360;

        targetCourse = combined;
        Debug.Log($"🎯 Target course set to {targetCourse}°");

        if (turnRoutine != null)
            StopCoroutine(turnRoutine);

        turnRoutine = StartCoroutine(TurnToCourse());
    }

    private IEnumerator TurnToCourse()
    {
        float currentY = submarine.eulerAngles.y;
        float shortestDelta = Mathf.DeltaAngle(currentY, targetCourse); 
        // bira kraći put

        while (Mathf.Abs(Mathf.DeltaAngle(submarine.eulerAngles.y, targetCourse)) > 0.5f)
        {
            float step = Mathf.Sign(shortestDelta) * turnSpeed * Time.deltaTime;
            float newY = submarine.eulerAngles.y + step;

            submarine.rotation = Quaternion.Euler(
                submarine.eulerAngles.x,
                newY,
                submarine.eulerAngles.z
            );

            yield return null;
        }

        submarine.rotation = Quaternion.Euler(submarine.eulerAngles.x, targetCourse, submarine.eulerAngles.z);
        Debug.Log($"✅ Course reached: {targetCourse}°");
    }

    private void UpdateCourseLabels(int course)
    {
        // Ažurira prikaz trenutnog kursa (0–359)
        string text = $"{course:000}";
        if (currentCourseMain != null)
            currentCourseMain.text = text;
        if (currentCourseControl != null)
            currentCourseControl.text = text;
    }
}
