using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class FireControl_Tube1 : MonoBehaviour
{
    [SerializeField] private UIDocument fireControlUI;
    [SerializeField] private UIDocument controlRoomUI; // UI gde je HPAirValue
    [SerializeField] private Transform torpedoTube1;
    [SerializeField] private Collider submarineCollider;

    private Label statusLabel;
    private Button loadButton;
    private Button launchButton;

    private Label hpAirLabel; // ✅ Label za HP Air

    private int torpedoesInTube = 2;
    private const float requiredHP = 21f; // minimum HP Air za launch
    private const float hpCost = 18f;     // HP Air trošak po launchu

    private enum TubeState { Empty, Loading, Ready, Cooldown }
    private TubeState state = TubeState.Empty;

    [Header("Timers")]
    [SerializeField] private float loadTime = 5f;
    [SerializeField] private float cooldownTime = 6f;

    private void OnEnable()
    {
        var root = fireControlUI.rootVisualElement;
        var controlRoot = controlRoomUI.rootVisualElement;

        statusLabel = root.Q<Label>("Torpedo_Tube_1_Status_Label");
        loadButton = root.Q<Button>("Torpedo_Tube_1_Load_Button");
        launchButton = root.Q<Button>("Torpedo_Tube_1_Launch_Button");

        hpAirLabel = controlRoot.Q<Label>("HPAirValue"); // ✅ Ispravljeno ime

        loadButton.clicked += OnLoadClicked;
        launchButton.clicked += OnLaunchClicked;

        UpdateLabel();
    }

    private void OnLoadClicked()
    {
        if (state != TubeState.Empty) return;
        if (torpedoesInTube <= 0) return;

        StartCoroutine(LoadRoutine());
    }

    private IEnumerator LoadRoutine()
    {
        state = TubeState.Loading;
        UpdateLabel();

        yield return new WaitForSeconds(loadTime);

        state = TubeState.Ready;
        torpedoesInTube--;
        UpdateLabel();
    }

    private void OnLaunchClicked()
    {
        if (state != TubeState.Ready) return;

        // ✅ Provera HP Air pre ispaljivanja
        float currentHP = ParseHPValue();
        if (currentHP < requiredHP)
        {
            Debug.Log("❌ Not enough HP Air to launch torpedo! Need at least 21%.");
            return;
        }

        // ✅ Skidamo HP Air
        currentHP -= hpCost;
        currentHP = Mathf.Clamp(currentHP, 0f, 100f);
        UpdateHPLabel(currentHP);

        LaunchTorpedo();
        StartCoroutine(CooldownRoutine());
    }

    private float ParseHPValue()
    {
        string text = hpAirLabel.text.Replace("%", "").Trim();

        if (float.TryParse(text, out float value))
            return value;

        return 0f;
    }

    private void UpdateHPLabel(float newValue)
    {
        hpAirLabel.text = $"{newValue:F0}%";
    }

    private IEnumerator CooldownRoutine()
    {
        state = TubeState.Cooldown;
        UpdateLabel();

        yield return new WaitForSeconds(cooldownTime);

        state = TubeState.Empty;
        UpdateLabel();
    }

    private void LaunchTorpedo()
    {
        foreach (Transform child in torpedoTube1)
        {
            if (!child.gameObject.activeSelf)
            {
                child.gameObject.SetActive(true);
                child.SetParent(null);

                Torpedo torpedoScript = child.GetComponent<Torpedo>();
                if (torpedoScript != null && submarineCollider != null)
                    torpedoScript.IgnoreSubmarine(submarineCollider);

                break;
            }
        }
    }

    private void UpdateLabel()
    {
        statusLabel.text = state switch
        {
            TubeState.Empty => "EMPTY",
            TubeState.Loading => "LOADING",
            TubeState.Ready => "READY",
            TubeState.Cooldown => "COOLDOWN",
            _ => statusLabel.text
        };
    }
}
