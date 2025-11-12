using UnityEngine;

public class PropellerRotation : MonoBehaviour
{
    public float rotationSpeed = 500f; // koliko brzo se vrti
    public Rigidbody submarineRb;      // referenca na Rigidbody podmornice

    void Update()
    {
        // Brzina rotacije raste sa brzinom kretanja podmornice
        float speed = submarineRb.linearVelocity.magnitude;
        transform.Rotate(Vector3.right, rotationSpeed * speed * Time.deltaTime);
    }
}
