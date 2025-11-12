using UnityEngine;

public class Torpedo : MonoBehaviour
{
    [Header("Motion")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifetime = 20f;

    [Header("Leveling near surface")]
    [SerializeField] private float surfaceY = -1f;      // visina na kojoj krene poravnanje
    [SerializeField] private float tiltResetSpeed = 3f; // brzina ispravljanja (Slerp)

    private Rigidbody rb;
    private bool leveling = false;      // da li smo u režimu izravnavanja blizu površine
    private bool initialized = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        if (rb != null)
        {
            rb.isKinematic = false;

            // Tvoj model gleda u +X, a želiš kretanje UNAZAD (u -X)
            rb.linearVelocity = -transform.right * speed;
            initialized = true;
        }

        Invoke(nameof(DestroySelf), lifetime);
    }

    private void Update()
    {
        if (!initialized) return;

        // Ako smo blizu ili iznad zadate "površine", uđi u leveling režim
        if (transform.position.y >= surfaceY)
            leveling = true;

        if (leveling)
        {
            // 1) Drži torpedo TAČNO na surfaceY (da ne izviri iz vode)
            Vector3 p = transform.position;
            if (p.y > surfaceY) p.y = surfaceY;
            transform.position = p;

            // 2) Kreći se pravo, paralelno sa površinom (bez Y komponente)
            //    Pravac kretanja je lokalni -right (jer idemo u -X), ali ga "spljoštimo" po horizontali
            Vector3 dir = -transform.right;
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-6f) dir = Vector3.forward; // fallback ako bi nekako nestao vektor
            dir.Normalize();
            rb.linearVelocity = dir * speed;   // NEMA Y komponente → neće izlaziti iz vode

            // 3) Postepeno poravnaj rotaciju tako da je yaw ispravan, bez pitch-a (paralelno sa površinom)
            //    Želimo da RIGHT osa objekta bude = dir, a UP = (0,1,0).
            //    Ako postavimo FORWARD = up x right, onda će RIGHT = dir.
            Vector3 flatRight = dir;
            Vector3 flatForward = Vector3.Cross(Vector3.up, flatRight); // forward = up × right
            Quaternion targetRot = Quaternion.LookRotation(flatForward, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * tiltResetSpeed);

            // Ako želiš da posle poravnanja isključi leveling, otkomentariši:
            // if (Quaternion.Angle(transform.rotation, targetRot) < 0.5f) leveling = false;
        }
        // Ako nismo u leveling režimu, ništa posebno – torpedo ide po svojoj putanji
    }

    public void IgnoreSubmarine(Collider subCollider)
    {
        Collider myCollider = GetComponent<Collider>();
        if (myCollider != null && subCollider != null)
            Physics.IgnoreCollision(myCollider, subCollider);
    }

    private void DestroySelf()
    {
        Destroy(gameObject);
    }
}
