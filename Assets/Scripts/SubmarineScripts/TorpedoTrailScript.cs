using UnityEngine;

public class TorpedoWaterDecalSpawner : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private GameObject decalPrefab;
    [SerializeField] private float spawnDelay = 0.2f;
    [SerializeField] private float decalLifetime = 3f;
    [SerializeField] private float distanceBack = 1.5f;

    [Header("Height Range")]
    [SerializeField] private float maxHeight = 5f;
    [SerializeField] private float minHeight = -4f;

    private float timer;

    void Update()
    {
        float y = transform.position.y;

        // In valid water height
        if (y < minHeight || y > maxHeight)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnDelay)
        {
            timer = 0f;
            SpawnDecal();
        }
    }

    private void SpawnDecal()
    {
        // Torpedo moves in -transform.right → so decal must spawn behind in +right
        Vector3 spawnPos = transform.position + transform.right * distanceBack;

        // Decal must always align flat with water, not follow torpedo's tilt
        Quaternion spawnRot = Quaternion.Euler(90f, transform.eulerAngles.y, 0f);

        GameObject decal = Instantiate(decalPrefab, spawnPos, spawnRot);
        Destroy(decal, decalLifetime);
    }
}
