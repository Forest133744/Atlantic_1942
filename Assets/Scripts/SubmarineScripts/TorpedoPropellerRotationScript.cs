using UnityEngine;

public class TorpedoPropellerRotationScript : MonoBehaviour
{
    [SerializeField] private float mainRotationSpeed = 900f;   // glavna Z rotacija
    [SerializeField] private float wobbleSpeed = 150f;          // mala X rotacija

    void Update()
    {
        // Z – glavna osovina (dominantno)
        float zRot = mainRotationSpeed * Time.deltaTime;

        // X – blaga, sekundarna rotacija da deluje prirodnije
        float xRot = wobbleSpeed * Time.deltaTime;

        // Y = 0 jer ne želimo rotaciju po Y osi
        transform.Rotate(xRot, 0f, zRot, Space.Self);
    }
}
