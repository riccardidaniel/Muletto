using UnityEngine;

public class VolanteVR : MonoBehaviour
{
    public Transform manoDestra;                    // RightHandAnchor del Camera Rig
    public Vector3 asseRotazione = Vector3.forward; // asse locale del volante
    public float distanzaPresa = 0.3f;              // metri dal centro
    public float angoloMax = 180f;                  // gradi per lato
    public float ritornoAlCentro = 90f;             // gradi/s, 0 = resta dove lo lasci
    public bool invertiSterzo = false;

    // Valore da -1 a 1, letto dal muletto
    public float Sterzo => (invertiSterzo ? -angolo : angolo) / angoloMax;

    Quaternion rotazioneIniziale;
    Vector3 direzionePrecedente;
    float angolo;
    bool afferrato;

    void Awake()
    {
        rotazioneIniziale = transform.localRotation;
    }

    void Update()
    {
        if (manoDestra == null) return;

        // R2 = grilletto indice destro
        float grilletto = OVRInput.Get(OVRInput.Axis1D.SecondaryIndexTrigger);

        if (!afferrato && OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger)
            && Vector3.Distance(manoDestra.position, transform.position) <= distanzaPresa)
        {
            afferrato = true;
            direzionePrecedente = DirezioneMano();
        }
        else if (afferrato && grilletto < 0.3f)
        {
            afferrato = false;
        }

        if (afferrato)
        {
            Vector3 direzione = DirezioneMano();
            float delta = Vector3.SignedAngle(direzionePrecedente, direzione, Asse());
            angolo = Mathf.Clamp(angolo + delta, -angoloMax, angoloMax);
            direzionePrecedente = direzione;
        }
        else
        {
            angolo = Mathf.MoveTowards(angolo, 0f, ritornoAlCentro * Time.deltaTime);
        }

        transform.localRotation = rotazioneIniziale * Quaternion.AngleAxis(angolo, asseRotazione);
    }

    // Asse e mano sono calcolati rispetto al muletto, così il suo movimento non conta
    Vector3 Asse()
    {
        return rotazioneIniziale * asseRotazione.normalized;
    }

    Vector3 DirezioneMano()
    {
        Vector3 p = transform.parent.InverseTransformPoint(manoDestra.position) - transform.localPosition;
        return Vector3.ProjectOnPlane(p, Asse());
    }
}