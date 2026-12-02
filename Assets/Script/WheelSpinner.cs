using UnityEngine;
using UnityEngine.InputSystem;

public class WheelSpinner : MonoBehaviour
{
    [Header("Rotazione sul centro")]
    public float spinSpeed = 360f;
    public float turnSpinFactor = 0.6f; // Quanto girano le ruote quando premi A/D
    public Vector3 rotationAxis = Vector3.right; // Prova (1,0,0), (0,1,0) o (0,0,1)
    public bool invertDirection = false;

    [Header("Centro di rotazione")]
    public Transform customPivot; // Opzionale: se vuoi usare un oggetto vuoto come centro
    public Vector3 centerOffset = Vector3.zero; // Micro-aggiustamento se serve

    private Renderer _renderer;

    void Awake()
    {
        _renderer = GetComponent<Renderer>();
        if (_renderer == null)
        {
            _renderer = GetComponentInChildren<Renderer>();
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float moveInput = 0f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput -= 1f;

        float turnInput = 0f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) turnInput += 1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) turnInput -= 1f;

        // Combina avanzamento/retromarcia e rotazione del mezzo
        float driveFactor = moveInput + (turnInput * turnSpinFactor);

        if (Mathf.Approximately(driveFactor, 0f)) return;

        float dir = invertDirection ? -1f : 1f;
        float angle = driveFactor * spinSpeed * dir * Time.deltaTime;

        Vector3 pivotPoint = GetPivotPoint();
        Vector3 worldAxis = transform.TransformDirection(rotationAxis.normalized);

        transform.RotateAround(pivotPoint, worldAxis, angle);
    }

    private Vector3 GetPivotPoint()
    {
        if (customPivot != null)
        {
            return customPivot.position + centerOffset;
        }

        if (_renderer != null)
        {
            return _renderer.bounds.center + centerOffset;
        }

        return transform.position + centerOffset;
    }
}