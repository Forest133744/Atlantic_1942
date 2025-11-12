using UnityEngine;
using UnityEngine.UIElements;

public class SonarScript : MonoBehaviour
{
    [SerializeField] private UIDocument ControlRoomUI;
    [SerializeField] private SonarBlipSystem blipSystem;
    public float rotationSpeed = 60f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip pingSound;

    private VisualElement SonarLine;
    private float angle = 0f;
    private float lastPingAngle = 0f;

    private void OnEnable()
    {
        var root = ControlRoomUI.rootVisualElement;
        SonarLine = root.Q<VisualElement>("SonarLine");

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!blipSystem.SonarActive) return;
        if (SonarLine == null) return;

        angle += rotationSpeed * Time.deltaTime;

        // rotacija UI linije
        SonarLine.transform.rotation = Quaternion.Euler(0, 0, -angle);

        // kad napravi krug: angle pređe 360
        if (angle - lastPingAngle >= 360f)
        {
            PlayPing();
            lastPingAngle = angle;
        }
    }

    private void PlayPing()
    {
        if (pingSound == null || audioSource == null) return;
        audioSource.PlayOneShot(pingSound);
    }
}
