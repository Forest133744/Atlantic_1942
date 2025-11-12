using UnityEngine;
using UnityEngine.UIElements;

public class CourseSync : MonoBehaviour
{
    [Header("UI Documents")]
    [SerializeField] private UIDocument MainUI;
    [SerializeField] private UIDocument ControlRoomUI;

    [Header("Submarine Object")]
    [SerializeField] private Transform submarine;

    private Label courseValueLabel;     
    private Label currentCourseLabel;   

    private void OnEnable()
    {
        var mainRoot = MainUI.rootVisualElement;
        var controlRoot = ControlRoomUI.rootVisualElement;

        
        courseValueLabel = mainRoot.Q<Label>("Course_Value");
        currentCourseLabel = controlRoot.Q<Label>("CurrentCourse");
    }

    private void Update()
    {
        if (submarine == null) return;

        
        float course = submarine.eulerAngles.y;
        string courseText = $"{Mathf.RoundToInt(course)}°";

        
        if (courseValueLabel != null)
            courseValueLabel.text = courseText;

        if (currentCourseLabel != null)
            currentCourseLabel.text = courseText;
    }
}
