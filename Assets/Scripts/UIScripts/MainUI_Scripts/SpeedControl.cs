using UnityEngine;
using UnityEngine.UIElements;

public class SpeedControl : MonoBehaviour
{
    public SubmarineController submarine; // referenca na skriptu podmornice
    private Label speedLabel; // referenca na UI label iz UI Toolkit-a

    void OnEnable()
    {
        // Dohvati UI dokument
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        // Pronađi label po imenu (#Speed_Value)
        speedLabel = root.Q<Label>("Speed_Value");
    }

    void Update()
    {
        if (submarine != null && speedLabel != null)
        {
            // Pretvori u čvorove (1 m/s = 1.94384 čvora)
            float knots = -submarine.CurrentSpeed;

            // Zaokruži i prikaži samo ceo broj
            speedLabel.text = Mathf.Round(knots).ToString();
        }
    }
}
