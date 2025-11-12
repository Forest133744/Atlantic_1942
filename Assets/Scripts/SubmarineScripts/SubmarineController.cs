using UnityEngine;

public class SubmarineController : MonoBehaviour
{
    private Rigidbody rb;
    public Transform submarine;
    private float curSpeed;
    public float CurrentSpeed => curSpeed;
    public float speedChangeAmount;
    public float maxForwardSpeed;
    public float maxBackwardSpeed;
    public float minSpeed;
    public float turnSpeed;
    public float riseSpeed;
    public float maxTilt = 15f;
    public float tiltSpeed = 30f;
    public float tiltAcceleration = 2f; // koliko brzo "hvata" ugao
    private float currentTilt = 0f;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.W))
        {
            curSpeed -= speedChangeAmount;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            curSpeed += speedChangeAmount;

        }
        else if (Mathf.Abs(curSpeed) <= minSpeed)
        {

            curSpeed = 0;

        }

        curSpeed = Mathf.Clamp(curSpeed, -maxBackwardSpeed, maxForwardSpeed);
        rb.AddForce(transform.right * curSpeed);

        if (Input.GetKey(KeyCode.D))
        {   
            rb.AddTorque(transform.up * turnSpeed); 
        }

        else if(Input.GetKey(KeyCode.A))
        {
            rb.AddTorque(transform.up * -turnSpeed);
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (transform.position.y < -0.8f)
            {
                rb.AddForce(transform.up * riseSpeed);
            }
        }
        else if (Input.GetKey(KeyCode.LeftControl))
        {
            rb.AddForce(transform.up * -riseSpeed);
        }
        
      
            float target = 0f;

            // aktivan pitch samo ispod -1 visine
            if (transform.position.y < -1f)
            {
                if (Input.GetKey(KeyCode.LeftControl)) target = maxTilt;  // nos dole (roni)
                else if (Input.GetKey(KeyCode.LeftShift)) target = -maxTilt; // nos gore (izranja)
            }

            // postepeno prilazi ciljnom uglu (umesto naglo)
            currentTilt = Mathf.Lerp(currentTilt, target, Time.deltaTime * tiltAcceleration);

            // glatko rotiranje podmornice
            Vector3 rot = transform.localEulerAngles;
            rot.z = Mathf.LerpAngle(rot.z, currentTilt, Time.deltaTime * tiltSpeed);
            transform.localEulerAngles = rot;
        

    }
}
