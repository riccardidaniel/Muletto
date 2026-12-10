using UnityEngine;

public class ForkliftController : MonoBehaviour
{
    [Header("Velocità")]
    public float moveSpeed = 6f;
    public float turnSpeed = 90f;

    // Valore da -1 a 1, letto da WheelSpinner
    public float Marcia { get; private set; }

    void Update()
    {
        // Analogico del joystick sinistro
        Vector2 stick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick, OVRInput.Controller.Touch);

        // Su/Giù -> avanti e indietro
        float moveInput = stick.y;

        // Sinistra/Destra -> sterzata
        float turnInput = stick.x;

        Marcia = moveInput;

        // Muove avanti o indietro lungo l'asse locale Z del muletto
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime, Space.Self);

        // Ruota attorno all'asse Y locale (sinistra / destra)
        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime, Space.Self);
    }
}   