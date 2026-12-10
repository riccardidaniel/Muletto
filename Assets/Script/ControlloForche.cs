using UnityEngine;
using UnityEngine.InputSystem;

public class SollevatoreSemplice : MonoBehaviour
{
    [Header("Parti del muletto")]
    public Transform forcaSinistra;
    public Transform forcaDestra;
    public Transform gata;

    [Header("Impostazioni")]
    public string tagBancale = "Bancale";
    public float altezzaMassima = 0.8f;
    public float altezzaMinima = -2.333102e-12f;
    public float velocitaMovimento = 2f;

    private bool forcheAlzate = false;
    private float altezzaAttuale;

    private Transform bancaleInZona;
    private Transform bancaleAgganciato;
    private Transform genitoreOriginaleBancale;

    private void Awake()
    {
        altezzaAttuale = altezzaMinima;
        MuoviLocale(forcaSinistra, altezzaAttuale);
        MuoviLocale(forcaDestra, altezzaAttuale);
        MuoviLocale(gata, altezzaAttuale);
    }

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
        // Stick destro: su = alza, giù = abbassa
        float stick = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick).y;
        bool alza = stick > 0.7f;
        bool abbassa = stick < -0.7f;

        // Tasto E, solo per provare nell'editor
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            alza = !forcheAlzate;
            abbassa = forcheAlzate;
        }

        if (alza && !forcheAlzate)
        {
            if (bancaleInZona != null && bancaleAgganciato == null)
                AgganciaBancale(bancaleInZona);
            forcheAlzate = true;
        }
        else if (abbassa && forcheAlzate)
        {
            SganciaBancale();
            forcheAlzate = false;
        }

        float altezzaDesiderata = forcheAlzate ? altezzaMassima : altezzaMinima;
        altezzaAttuale = Mathf.MoveTowards(
            altezzaAttuale,
            altezzaDesiderata,
            velocitaMovimento * Time.deltaTime
        );

        MuoviLocale(forcaSinistra, altezzaAttuale);
        MuoviLocale(forcaDestra, altezzaAttuale);
        MuoviLocale(gata, altezzaAttuale);
    }

    private void AgganciaBancale(Transform bancale)
    {
        bancaleAgganciato = bancale;
        genitoreOriginaleBancale = bancaleAgganciato.parent;

        Rigidbody rb = bancaleAgganciato.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Transform supporto = gata != null ? gata : forcaSinistra;
        if (supporto != null)
        {
            bancaleAgganciato.SetParent(supporto, true);
        }
    }

    private void SganciaBancale()
    {
        if (bancaleAgganciato == null) return;

        bancaleAgganciato.SetParent(genitoreOriginaleBancale, true);

        Rigidbody rb = bancaleAgganciato.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        bancaleAgganciato = null;
        genitoreOriginaleBancale = null;
    }

    private void MuoviLocale(Transform t, float y)
    {
        if (t == null) return;
        Vector3 p = t.localPosition;
        p.y = y;
        t.localPosition = p;
    }
}