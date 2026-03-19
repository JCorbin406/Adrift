using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraTargetRotation : MonoBehaviour
{
    [Header("Input")]
    public InputManager inputManager;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float sensitivity = 1.0f;
    [Range(-85f, 0f)]
    public float verticalMin = -89f;
    [Range(0f, 85f)]
    public float verticalMax = 89f;

    [Header("Gravity Reference")]
    public Transform worldUpReference;  // should match -gravityDirection

    private float yaw;    // rotation around gravity up
    private float pitch;  // rotation around horizontal axis

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject frame = GameObject.Find("PlayerGravityFrame");
        if (frame != null)
        {
            worldUpReference = frame.transform;
            Debug.Log("[CameraTargetRotation] Gravity frame set to: " + frame.name);
        }
        else
        {
            Debug.LogWarning("[CameraTargetRotation] No GravityFrame found in scene.");
            worldUpReference = null;
        }
    }

    public void SyncToCurrentRotation()
    {
        if (worldUpReference == null) return;

        Vector3 up = worldUpReference.up;
        Vector3 flatForward = Vector3.ProjectOnPlane(transform.forward, up).normalized;

        yaw = Quaternion.LookRotation(flatForward, up).eulerAngles.y;

        Vector3 right = Vector3.Cross(up, flatForward).normalized;
        float signedAngle = Vector3.SignedAngle(flatForward, transform.forward, right);
        pitch = Mathf.Clamp(signedAngle, verticalMin, verticalMax);
    }

    void Update()
    {
        if (worldUpReference == null || inputManager == null) return;

        Vector2 lookInput = inputManager.lookInput;

        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;
        pitch = Mathf.Clamp(pitch, verticalMin, verticalMax);

        ApplyStableRotation();
    }

    void ApplyStableRotation()
    {
        Vector3 up = worldUpReference.up;

        Quaternion yawRotation = Quaternion.AngleAxis(yaw, up);

        Vector3 refForward = Vector3.Cross(Vector3.right, up);
        if (refForward.sqrMagnitude < 1e-4f)
            refForward = Vector3.Cross(Vector3.forward, up);

        refForward.Normalize();

        Vector3 baseForward = yawRotation * refForward;
        Vector3 right = Vector3.Cross(up, baseForward).normalized;

        if (right.sqrMagnitude < 1e-4f)
        {
            Debug.LogWarning("Camera right vector is unstable — skipping rotation update this frame.");
            return;
        }

        Quaternion pitchRotation = Quaternion.AngleAxis(pitch, right);
        Vector3 finalForward = pitchRotation * baseForward;

        transform.rotation = Quaternion.LookRotation(finalForward, up);
    }
}
