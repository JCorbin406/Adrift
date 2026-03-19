using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GravityManipulator : MonoBehaviour
{
    [Header("Raycast Settings")]
    public Camera playerCamera;
    public float raycastDistance = 10f;
    public LayerMask playerGravitySurfaceLayer;
    public LayerMask objectGravitySurfaceLayer;

    [Header("Player Settings")]
    public Transform playerGravityFrame;
    public float pushOffForce = 3f;
    public float gravityChangeDuration = 0.3f;
    public float minimumGravityChangeAngle = 10f;

    private InputManager inputManager;
    private PlayerManager playerManager;
    private Rigidbody playerRigidbody;
    private bool gravityChangeInProgress = false;

    [Header("Reticle Settings")]
    public Image innerReticle;
    public Image outerReticle;
    public Color defaultInnerColor = Color.white;
    public Color hoverInnerColor = Color.green;
    public Color defaultOuterColor = Color.white;
    public Color hoverOuterColor = Color.green;

    [Header("Outline Material")]
    public Material outlineMaterial;

    private CustomGravityHandler selectedObject = null;
    private OutlineToggler selectedToggler;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerManager = GetComponent<PlayerManager>();
        playerRigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (gravityChangeInProgress) return;

        if (!playerManager.weaponDrawn && !inputManager.sprintInput)
        {
            HandlePlayerGravityInput();
            HandleObjectGravityInput();
        }

        UpdateReticleHoverVisuals();
    }

    // Old code - uses force for pushoff
    private void HandlePlayerGravityInput()
    {
        if (!inputManager.attackPressed || !playerManager.isGrounded)
            return;

        //// Old code - uses force pushoff
        if (RaycastFromCamera(playerGravitySurfaceLayer, out RaycastHit hit))
        {
            Vector3 surfaceNormal = hit.normal;
            Vector3 targetUp = surfaceNormal;
            Vector3 currentUp = playerGravityFrame.up;

            float angle = Vector3.Angle(currentUp, targetUp);
            if (angle < minimumGravityChangeAngle)
            {
                Debug.Log($"[GravityManipulator] Ignored gravity change — angle ({angle:F1}°) < threshold.");
                return;
            }

            playerRigidbody.AddForce(currentUp * pushOffForce, ForceMode.VelocityChange);
            StartCoroutine(SmoothGravityChange(currentUp, targetUp));
        }

        // New code - uses position offset
        //if (RaycastFromCamera(playerGravitySurfaceLayer, out RaycastHit hit))
        //{
        //    Vector3 surfaceNormal = hit.normal;
        //    Vector3 targetUp = surfaceNormal;
        //    Vector3 currentUp = playerGravityFrame.up;

        //    float angle = Vector3.Angle(currentUp, targetUp);
        //    if (angle < minimumGravityChangeAngle)
        //    {
        //        Debug.Log($"[GravityManipulator] Ignored gravity change — angle ({angle:F1}°) < threshold.");
        //        return;
        //    }
        //    Time.timeScale = 0.05f; // 10% speed

        //    // Snap player upward slightly to avoid clipping into new surface during rotation
        //    transform.position += currentUp * 2.0f;

        //    StartCoroutine(SmoothGravityChange(currentUp, targetUp));
    //}

    }


    IEnumerator SmoothGravityChange(Vector3 currentUp, Vector3 targetUp)
    {
        gravityChangeInProgress = true;
        playerManager.isInteracting = true;

        Collider capsule = GetComponent<Collider>();
        capsule.enabled = false;

        Quaternion initialPlayerRot = transform.rotation;
        Quaternion finalPlayerRot = Quaternion.FromToRotation(currentUp, targetUp) * initialPlayerRot;

        Quaternion initialFrameRot = playerGravityFrame.rotation;
        Quaternion finalFrameRot = Quaternion.FromToRotation(currentUp, targetUp) * initialFrameRot;

        float elapsed = 0f;
        while (elapsed < gravityChangeDuration)
        {
            float t = elapsed / gravityChangeDuration;
            transform.rotation = Quaternion.Slerp(initialPlayerRot, finalPlayerRot, t);
            playerGravityFrame.rotation = Quaternion.Slerp(initialFrameRot, finalFrameRot, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.rotation = finalPlayerRot;
        playerGravityFrame.rotation = finalFrameRot;

        Physics.SyncTransforms();
        yield return null;
        capsule.enabled = true;

        gravityChangeInProgress = false;
        playerManager.isInteracting = false;

        Debug.Log("[GravityManipulator] Gravity and orientation successfully updated.");
    }

    private void HandleObjectGravityInput()
    {
        if (inputManager.aimPressed)
        {
            if (selectedObject == null)
            {
                if (RaycastFromCamera(objectGravitySurfaceLayer, out RaycastHit hit))
                {
                    selectedObject = hit.collider.GetComponentInParent<CustomGravityHandler>();
                    if (selectedObject != null)
                    {
                        selectedToggler = selectedObject.GetComponent<OutlineToggler>();
                        selectedToggler?.EnableOutline();
                        Debug.Log($"[GravityManipulator] Selected object: {selectedObject.name}");
                    }
                }
            }
            else
            {
                if (RaycastFromCamera(objectGravitySurfaceLayer, out RaycastHit hit))
                {
                    Vector3 surfaceNormal = hit.normal;
                    selectedObject.gravityFrame.rotation = Quaternion.FromToRotation(Vector3.down, -surfaceNormal);
                    Debug.Log($"[GravityManipulator] Object gravity updated: {selectedObject.name}");

                    selectedToggler?.DisableOutline();
                    selectedObject = null;
                    selectedToggler = null;
                }
            }
        }
    }

    private void UpdateReticleHoverVisuals()
    {
        bool hoveringObject = false;
        bool hoveringSurface = false;

        if (selectedObject == null)
        {
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit objectHit, raycastDistance, objectGravitySurfaceLayer))
            {
                if (objectHit.collider.GetComponentInParent<CustomGravityHandler>() != null)
                {
                    hoveringObject = true;
                }
            }
        }
        else
        {
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit surfaceHit, raycastDistance, objectGravitySurfaceLayer))
            {
                hoveringObject = true;
            }
        }

        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out RaycastHit surfaceRayHit, raycastDistance, playerGravitySurfaceLayer))
        {
            hoveringSurface = true;
        }

        if (innerReticle != null)
            innerReticle.color = hoveringObject ? hoverInnerColor : defaultInnerColor;

        if (outerReticle != null)
            outerReticle.color = hoveringSurface ? hoverOuterColor : defaultOuterColor;
    }

    private bool RaycastFromCamera(LayerMask layerMask, out RaycastHit hit)
    {
        return Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, raycastDistance, layerMask);
    }
}
