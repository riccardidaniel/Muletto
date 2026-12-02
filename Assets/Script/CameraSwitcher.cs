using UnityEngine;

public class CameraSeguiOggetto : MonoBehaviour
{
    [Header("Oggetto da seguire")]
    public Transform oggetto;

    [Header("Posizione della camera")]
    public float distanzaDietro = 6f;
    public float altezza = 3f;

    [Header("Fluidità del movimento")]
    public float velocitaSeguito = 5f;

    private void LateUpdate()
    {
        if (oggetto == null)
            return;

        // Calcola la posizione desiderata della camera:
        // dietro l'oggetto e leggermente sopra di esso
        Vector3 posizioneDesiderata =
            oggetto.position
            - oggetto.forward * distanzaDietro
            + Vector3.up * altezza;

        // Muove la camera fluidamente verso la posizione desiderata
        transform.position = Vector3.Lerp(
            transform.position,
            posizioneDesiderata,
            velocitaSeguito * Time.deltaTime
        );

        // La camera guarda sempre l'oggetto
        transform.LookAt(oggetto);
    }
}