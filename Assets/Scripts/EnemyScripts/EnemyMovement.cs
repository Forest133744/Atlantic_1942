using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyShipSimpleMove : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float knots = 5f;        // Brzina u čvorovima
    [SerializeField] private float thrustForce = 15f; // Jačina potiska

    private Rigidbody rb;
    private float targetSpeed; // Ciljna brzina u m/s

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Isključi gravitaciju
        rb.useGravity = false;

        // 1 čvor = 0.5144 m/s
        targetSpeed = knots * 0.5144f;
    }

    private void FixedUpdate()
    {
        // Smer kretanja = forward iz scene
        Vector3 direction = transform.forward;
        direction.Normalize();

        // Trenutna horizontalna brzina
        float currentSpeed = rb.linearVelocity.magnitude;

        // Gura brod dok ne dostigne ciljnu brzinu
        if (currentSpeed < targetSpeed)
        {
            rb.AddForce(direction * thrustForce, ForceMode.Force);
        }

        // Ograniči maksimalnu brzinu da ne pređe cilj
        if (rb.linearVelocity.magnitude > targetSpeed)
        {
            rb.linearVelocity = direction * targetSpeed;
        }
    }
}
