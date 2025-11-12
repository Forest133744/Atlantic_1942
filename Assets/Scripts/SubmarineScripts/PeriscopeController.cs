using UnityEngine;

public class PeriscopeController : MonoBehaviour
{
    public float upHeight = 2f;      
    public float speed = 1f;         
    public bool isUp = false;

    private Vector3 startPos;
    private Vector3 targetPos;

    void Start()
    {
        startPos = transform.localPosition;
        targetPos = startPos + Vector3.up * upHeight;
    }

    void Update()
    {
        Vector3 goal = isUp ? targetPos : startPos;
        transform.localPosition = Vector3.Lerp(transform.localPosition, goal, Time.deltaTime * speed);
    }

    public void TogglePeriscope()
    {
        isUp = !isUp;
    }
}
