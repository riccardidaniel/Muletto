using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [Header("DriveCam (Guidatore)")]
    public Vector3 driverLocalPos = new Vector3(-0.006f, 0.298f, -0.603f);
    public Vector3 driverLocalEuler = new Vector3(0f, 0f, 0f);

    [Header("AltCam (Dall'alto / alternativa)")]
    public Vector3 altLocalPos = new Vector3(0f, 4.22f, -0.79f);
    public Vector3 altLocalEuler = new Vector3(75f, 0f, 0f);

    [Header("ThirdPersonCam (Terza persona)")]
    public Vector3 thirdPersonLocalPos = new Vector3(0f, 1.8f, -5.08f);
    public Vector3 thirdPersonLocalEuler = new Vector3(0f, 0f, 0f);

    [Header("Visuale iniziale (0 = DriveCam, 1 = AltCam, 2 = ThirdPersonCam)")]
    public int startCameraIndex = 2;

    private Camera[] _cameras = new Camera[3];
    private int _currentIndex;
    private float _cooldownTimer;

    void Start()
    {
        // Disattiva eventuali altre telecamere già presenti in scena per evitare conflitti o doppioni
        Camera[] allExistingCameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera existingCam in allExistingCameras)
        {
            if (existingCam != null && existingCam.transform.parent != transform)
            {
                existingCam.gameObject.SetActive(false);
            }
        }

        // Crea le 3 telecamere con le misure impostate
        _cameras[0] = CreateCleanCamera("DriveCam", driverLocalPos, driverLocalEuler, false);
        _cameras[1] = CreateCleanCamera("AltCam", altLocalPos, altLocalEuler, false);
        _cameras[2] = CreateCleanCamera("ThirdPersonCam", thirdPersonLocalPos, thirdPersonLocalEuler, true);

        _currentIndex = Mathf.Clamp(startCameraIndex, 0, 2);
        ApplyCamera(_currentIndex);
    }

    private Camera CreateCleanCamera(string camName, Vector3 localPos, Vector3 localEuler, bool isMain)
    {
        GameObject camObj = new GameObject(camName);
        camObj.transform.SetParent(transform, false);
        camObj.transform.localPosition = localPos;
        camObj.transform.localRotation = Quaternion.Euler(localEuler);

        Camera cam = camObj.AddComponent<Camera>();
        cam.enabled = true;

        if (isMain)
        {
            camObj.tag = "MainCamera";
        }

        AudioListener listener = camObj.AddComponent<AudioListener>();
        listener.enabled = false;

        return cam;
    }

    void Update()
    {
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.unscaledDeltaTime;
        }

        if (Keyboard.current == null) return;

        if (Keyboard.current.vKey.wasPressedThisFrame && _cooldownTimer <= 0f)
        {
            _cooldownTimer = 0.12f;
            _currentIndex = (_currentIndex + 1) % _cameras.Length;
            ApplyCamera(_currentIndex);
        }
    }

    private void ApplyCamera(int index)
    {
        for (int i = 0; i < _cameras.Length; i++)
        {
            if (_cameras[i] == null) continue;

            bool active = (i == index);
            _cameras[i].gameObject.SetActive(active);
            _cameras[i].enabled = active;

            AudioListener listener = _cameras[i].GetComponent<AudioListener>();
            if (listener != null)
            {
                listener.enabled = active;
            }
        }
    }
}