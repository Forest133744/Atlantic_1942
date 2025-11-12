using UnityEngine;

public class SonarScanner : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 60f;
    [SerializeField] private float sonarRange = 1500f;
    [SerializeField] private float detectAngleTolerance = 1.5f;

    [Header("References")]
    [SerializeField] private SonarBlipSystem blipSystem;
    [SerializeField] private AudioSource pingAudio;

    private float currentAngle = 0f; // lokalni ugao (rotacija u odnosu na brod)
    private float worldAngle = 0f;   // world-space ugao (potreban za UI)

    private void Update()
    {
        // 1️⃣ Lokalna rotacija sonara
        currentAngle += rotationSpeed * Time.deltaTime;
        if (currentAngle >= 360f) currentAngle -= 360f;

        // 2️⃣ Izračunaj world-space ugao sonara
        worldAngle = (transform.eulerAngles.y + currentAngle) % 360f;

        // 3️⃣ Pronađi mete
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            Vector3 localDir = transform.InverseTransformPoint(enemy.transform.position);
            float distance = localDir.magnitude;
            if (distance > sonarRange) continue;

            float angleToEnemy = Mathf.Atan2(localDir.x, localDir.z) * Mathf.Rad2Deg;
            if (angleToEnemy < 0f) angleToEnemy += 360f;

            if (Mathf.Abs(Mathf.DeltaAngle(currentAngle, angleToEnemy)) < detectAngleTolerance)
            {
                if (pingAudio != null && !pingAudio.isPlaying)
                    pingAudio.Play();

                
            }
        }
    }

    public float WorldAngle => worldAngle;
}
