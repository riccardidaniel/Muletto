using UnityEngine;

public class SollevatoreSemplice : MonoBehaviour
{
    [Header("Parti del muletto")]
    public Transform forcaSinistra;
    public Transform forcaDestra;
    public Transform gata;

    [Header("Impostazioni")]
    public KeyCode tasto = KeyCode.E;
    public string tagBancale = "Bancale";
    public float altezzaMassima = 0.8f;
    public float altezzaMinima = -0.06f;
    public float velocitaMovimento = 2f;

    private bool forcheAlzate = false;
    private float altezzaAttuale = 0f;

    private Transform bancaleInZona;
    private Transform bancaleAgganciato;

    private void OnTriggerEnter(Collider other)
    {
        Transform b = TrovaBancale(other.transform);
        if (b != null) bancaleInZona = b;
    }

    private void OnTriggerExit(Collider other)
    {
        Transform b = TrovaBancale(other.transform);
        if (b != null && b == bancaleInZona && bancaleAgganciato == null)
            bancaleInZona = null;
    }

    private Transform TrovaBancale(Transform t)
    {
        while (t != null)
        {
            if (t.CompareTag(tagBancale)) return t;
            t = t.parent;
        }
        return null;
    }

    private void Update()
    {
        if (Input.GetKeyDown(tasto))
        {
            if (!forcheAlzate)
            {
                if (bancaleInZona != null)
                {
                    bancaleAgganciato = bancaleInZona;
                    Rigidbody rb = bancaleAgganciato.GetComponent<Rigidbody>();
                    if (rb != null) rb.isKinematic = true;
                }
                forcheAlzate = true;
            }
            else
            {
                forcheAlzate = false;
            }
        }

        float altezzaDesiderata = forcheAlzate ? altezzaMassima : altezzaMinima;
        float nuovaAltezza = Mathf.MoveTowards(
            altezzaAttuale,
            altezzaDesiderata,
            velocitaMovimento * Time.deltaTime
        );
        float delta = nuovaAltezza - altezzaAttuale;
        altezzaAttuale = nuovaAltezza;

        MuoviLocale(forcaSinistra, altezzaAttuale);
        MuoviLocale(forcaDestra, altezzaAttuale);
        MuoviLocale(gata, altezzaAttuale);

        if (bancaleAgganciato != null)
        {
            bancaleAgganciato.position += transform.up * delta;

            if (!forcheAlzate && Mathf.Approximately(altezzaAttuale, altezzaMinima))
            {
                Rigidbody rb = bancaleAgganciato.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = false;
                bancaleAgganciato = null;
            }
        }
    }

    private void MuoviLocale(Transform t, float y)
    {
        if (t == null) return;
        Vector3 p = t.localPosition;
        p.y = y;
        t.localPosition = p;
    }
}