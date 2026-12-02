using UnityEngine;

public class ForkliftController : MonoBehaviour
{
    [Header("Velocità")]
    public float moveSpeed = 6f;
    public float turnSpeed = 90f;

    void Update()
    {
        // W/S oppure Freccia Su/Giù -> avanti e indietro
        float moveInput = Input.GetAxis("Vertical");

        // A/D oppure Freccia Sinistra/Destra -> sterzata a sinistra/destra
        float turnInput = Input.GetAxis("Horizontal");

        // Muove avanti o indietro lungo l'asse locale Z del muletto
        transform.Translate(Vector3.forward * moveInput * moveSpeed * Time.deltaTime, Space.Self);

        // Ruota attorno all'asse Y locale (sinistra / destra)
        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime, Space.Self);
    }
}