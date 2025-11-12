using UnityEngine;
using UnityEngine.UIElements;

public class DepthControl : MonoBehaviour
{
    public Transform submarine; // dodeli u Inspectoru tvoj objekat podmornice
    private Label depthLabel;

    void OnEnable()
    {
        // Uzimamo referencu na UI dokument
        var root = GetComponent<UIDocument>().rootVisualElement;
        depthLabel = root.Q<Label>("Depth_Value"); // tražimo label po imenu
    }

    void Update()
    {
        if (submarine != null && depthLabel != null)
        {
            float depth = submarine.position.y;

            // Ako želiš da dubina bude pozitivna kad roni (recimo negativna Y vrednost)
            float displayDepth = -depth;

            // Zaokruži i prikaži tekst
            depthLabel.text = $"{Mathf.RoundToInt(displayDepth)}";

        }
    }
}
