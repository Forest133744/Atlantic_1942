using UnityEngine;
using UnityEngine.UIElements;
public class CourseControl : MonoBehaviour
{

    public Transform submarine; // dodeli u Inspectoru tvoj objekat podmornice
    private Label courseLabel;

    void OnEnable()
    {
        // Uzimamo referencu na UI dokument
        var root = GetComponent<UIDocument>().rootVisualElement;
        courseLabel = root.Q<Label>("Course_Value"); // tražimo label po imenu
    }




    // Update is called once per frame
    void Update()
    {
        if (submarine != null && courseLabel != null)
        {
            float course = submarine.eulerAngles.y;
            courseLabel.text = $"{Mathf.RoundToInt(course)}";
        }
    }
}
