using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class PeriscopeDepth : MonoBehaviour
{
    [SerializeField] private UIDocument controlRoomUI;
    [SerializeField] private Transform submarine;
    [SerializeField] private float targetDepth = -7f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float tiltAngle = 15f; // nagib po Z osi
    [SerializeField] private float tiltSpeed = 2f;  // brzina reagovanja nagiba

    private Button pdButton;
    private bool isMoving = false;

    private void OnEnable()
    {
        var root = controlRoomUI.rootVisualElement;
        pdButton = root.Q<Button>("PD_Button");

        if (pdButton == null)
        {
            
            return;
        }

        pdButton.clicked += MoveToPeriscopeDepth;
    }

    private void MoveToPeriscopeDepth()
    {
        // Ako već ide prema dubini, ignoriši
        if (isMoving) return;
    
        // Uvek pokreni korutinu (čak i ako si već na -7)
        StartCoroutine(MoveToDepthCoroutine());
    }

    private IEnumerator MoveToDepthCoroutine()
    {
        isMoving = true;

        bool diving = submarine.position.y > targetDepth;
        float startY = submarine.position.y;
        float totalDistance = Mathf.Abs(targetDepth - startY);

        // Ako je već skoro na dubini, ipak simuliraj "zamah"
        if (totalDistance < 0.05f)
            startY = targetDepth + (diving ? -1f : 1f); // dodaj mali offset da se vidi pokret

        // Kreće kretanje i rotacija u isto vreme
        while (Mathf.Abs(submarine.position.y - targetDepth) > 0.05f)
        {
            float currentDistance = Mathf.Abs(submarine.position.y - startY);
            float progress = Mathf.Clamp01(currentDistance / totalDistance);

            // Nagib se postepeno smanjuje
            float currentTilt = (1f - progress) * (diving ? tiltAngle : -tiltAngle);

            Quaternion targetRotation = Quaternion.Euler(
                submarine.localEulerAngles.x,
                submarine.localEulerAngles.y,
                currentTilt
            );
            submarine.localRotation = Quaternion.Lerp(submarine.localRotation, targetRotation, Time.deltaTime * tiltSpeed);

            // Kretanje ka ciljnoj dubini
            Vector3 pos = submarine.position;
            pos.y = Mathf.MoveTowards(pos.y, targetDepth, moveSpeed * Time.deltaTime);
            submarine.position = pos;

            yield return null;
        }

        // Završno poravnanje
        Quaternion endRot = Quaternion.Euler(submarine.localEulerAngles.x, submarine.localEulerAngles.y, 0f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * tiltSpeed;
            submarine.localRotation = Quaternion.Lerp(submarine.localRotation, endRot, t);
            yield return null;
        }

        isMoving = false;
        
    }
}
