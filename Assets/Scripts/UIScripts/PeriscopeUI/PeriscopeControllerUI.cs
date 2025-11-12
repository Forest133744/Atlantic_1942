using UnityEngine;
using UnityEngine.UIElements;

public class PeriscopeControllerXDdddXD : MonoBehaviour
{
    public UIDocument uiDocument;
    public Camera periscopeCamera;

    private Button valueBtn1;
    private Button valueBtn5;
    private Button valueBtn10;

    private Button leftBtn;
    private Button rightBtn;

    private Button zoomPlusBtn;
    private Button zoomMinusBtn;

    private Label headingLabel;

    private int rotateValue = 1;
    private float headingOffset = 0f; // koliko se rotira klikovima
    private float baseYRotation = 0f; // početna kamera rotacija
    private float zoomStep = 2f;

    private void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        valueBtn1 = root.Q<Button>("Periscope_Value_Button_1");
        valueBtn5 = root.Q<Button>("Periscope_Value_Button_5");
        valueBtn10 = root.Q<Button>("Periscope_Value_Button_10");

        leftBtn = root.Q<Button>("Periscope_Left_Button");
        rightBtn = root.Q<Button>("Periscope_Right_Button");

        zoomPlusBtn = root.Q<Button>("Periscope_Zoom_Plus_Button");
        zoomMinusBtn = root.Q<Button>("Periscope_Zoom_Minus_Button");

        headingLabel = root.Q<Label>("Periscope_Heading");

        valueBtn1.clicked += () => SetRotateValue(1);
        valueBtn5.clicked += () => SetRotateValue(5);
        valueBtn10.clicked += () => SetRotateValue(10);

        leftBtn.clicked += RotateLeft;
        rightBtn.clicked += RotateRight;

        zoomPlusBtn.clicked += ZoomIn;
        zoomMinusBtn.clicked += ZoomOut;

        // ZAPAMTI početnu rotaciju kamere
        baseYRotation = periscopeCamera.transform.eulerAngles.y;

        UpdateCameraRotation();
        UpdateHeadingLabel();
    }

    private void SetRotateValue(int value)
    {
        rotateValue = value;
    }

    private void RotateLeft()
    {
        headingOffset -= rotateValue;
        if (headingOffset < 0) headingOffset += 360;

        UpdateCameraRotation();
        UpdateHeadingLabel();
    }

    private void RotateRight()
    {
        headingOffset += rotateValue;
        if (headingOffset >= 360) headingOffset -= 360;

        UpdateCameraRotation();
        UpdateHeadingLabel();
    }

    private void ZoomIn()
    {
        if (periscopeCamera.fieldOfView > 10)
            periscopeCamera.fieldOfView -= zoomStep;
    }

    private void ZoomOut()
    {
        if (periscopeCamera.fieldOfView < 60)
            periscopeCamera.fieldOfView += zoomStep;
    }

    private void UpdateCameraRotation()
    {
        float finalY = (baseYRotation + headingOffset) % 360f;
        Vector3 current = periscopeCamera.transform.eulerAngles;

        periscopeCamera.transform.eulerAngles = new Vector3(
            current.x, finalY, current.z
        );
    }

    private void UpdateHeadingLabel()
    {
        float finalY = (baseYRotation + headingOffset + 90) % 360f;
        headingLabel.text = $"{Mathf.RoundToInt(finalY):000}";
    }
}
