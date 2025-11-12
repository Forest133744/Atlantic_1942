using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class SonarBlipSystem : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private Transform submarine;
    [SerializeField] private float sonarRange = 1500f;
    [SerializeField] private float sonarRadiusPixels = 1500f;

    [Header("Blip Visuals")]
    [SerializeField] private Color blipColor = new Color(0f, 1f, 0f, 0.9f);

    private VisualElement sonarRoot;
    private Dictionary<GameObject, VisualElement> blips = new();
    private float pixelsPerUnit;
    public bool SonarActive { get; private set; } = false;

    private void OnEnable()
    {
        sonarRoot = controlRoomUI.rootVisualElement.Q<VisualElement>("Sonar");
        if (sonarRoot == null)
        {
            Debug.LogError("❌ Sonar VisualElement nije pronađen u UI!");
            return;
        }

        pixelsPerUnit = sonarRadiusPixels / sonarRange;
        StartCoroutine(UpdateBlips());
    }

    public void SetSonarState(bool state)
    {
        SonarActive = state;

        if (!state)
        {
            // ukloni sve blipove sa sonara
            foreach (var blip in blips.Values)
                sonarRoot.Remove(blip);

            blips.Clear();
        }
    }

    private IEnumerator UpdateBlips()
    {
        while (true)
        {
            if (SonarActive)
                UpdateTargets();

            yield return new WaitForSeconds(0.05f);
        }
    }

    private void UpdateTargets()
    {
        if (sonarRoot == null) return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(submarine.position, enemy.transform.position);

            if (distance > sonarRange)
            {
                if (blips.ContainsKey(enemy))
                {
                    sonarRoot.Remove(blips[enemy]);
                    blips.Remove(enemy);
                }
                continue;
            }

            if (!blips.ContainsKey(enemy))
            {
                var blip = new VisualElement();
                blip.style.position = Position.Absolute;
                blip.style.width = 10;
                blip.style.height = 10;

                blip.style.borderTopLeftRadius = 5;
                blip.style.borderTopRightRadius = 5;
                blip.style.borderBottomLeftRadius = 5;
                blip.style.borderBottomRightRadius = 5;

                blip.style.backgroundColor = new StyleColor(blipColor);
                sonarRoot.Add(blip);
                blips[enemy] = blip;
            }

            Vector3 localPos = submarine.InverseTransformPoint(enemy.transform.position);
            Vector2 flatPos = new Vector2(-localPos.z, localPos.x);
            Vector2 sonarPos = -flatPos * pixelsPerUnit;

            float centerX = sonarRoot.resolvedStyle.width / 2f;
            float centerY = sonarRoot.resolvedStyle.height / 2f;

            blips[enemy].style.left = centerX + sonarPos.x - 5;
            blips[enemy].style.top = centerY - sonarPos.y - 5;
        }
    }
}
