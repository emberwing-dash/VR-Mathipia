using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RayShooterController : MonoBehaviour
{
    [Header("Handles")]
    public Transform leftHandle;
    public Transform rightHandle;

    [Header("Grab")]
    public XRGrabInteractable leftGrab;
    public XRGrabInteractable rightGrab;

    [Header("Rotation")]
    public Transform pivot; // rotates (parent of gun)
    public float maxAngle = 45f;
    public float rotationSpeed = 6f;

    void Awake()
    {
        // Enforce that handles stay completely attached to the physical gun 
        // and do not float wildly into space.
        if (leftGrab != null)
        {
            leftGrab.trackPosition = false;
            leftGrab.trackRotation = false;
        }
        if (rightGrab != null)
        {
            rightGrab.trackPosition = false;
            rightGrab.trackRotation = false;
        }
    }

    void Update()
    {
        // Must hold both handles
        if (leftGrab == null || rightGrab == null) return;
        if (!leftGrab.isSelected || !rightGrab.isSelected) return;

        if (pivot == null) return;

        // Get the real hands position
        Vector3 leftHandPos = leftGrab.interactorsSelecting[0].transform.position;
        Vector3 rightHandPos = rightGrab.interactorsSelecting[0].transform.position;

        // Midpoint of hands
        Vector3 mid = (leftHandPos + rightHandPos) * 0.5f;

        // --- PITCH --- (Up/Down aiming)
        // Calculated by vertically raising or lowering your hands
        Vector3 dir = mid - pivot.position;
        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion worldLookRot = Quaternion.LookRotation(dir);
        Quaternion localLookRot = worldLookRot;
        if (pivot.parent != null)
        {
            localLookRot = Quaternion.Inverse(pivot.parent.rotation) * worldLookRot;
        }

        // We solely extract Pitch from LookRotation to allow flawless up/down nodding
        float pitch = Normalize(localLookRot.eulerAngles.x);

        // --- YAW --- (Side-to-Side steering)
        // Calculated like a steering wheel/AA gun: twisting hands clockwise/counter-clockwise
        Vector3 handsRight = rightHandPos - leftHandPos;
        Vector3 localHandsRight = handsRight;
        if (pivot.parent != null)
        {
            localHandsRight = pivot.parent.InverseTransformDirection(handsRight);
        }

        // Project the left-to-right hand vector onto the XZ (horizontal) plane
        Vector2 horizontalRight = new Vector2(localHandsRight.x, localHandsRight.z);
        
        // Default to traditional tracking if player stacks hands perfectly vertically
        float yaw = Normalize(localLookRot.eulerAngles.y); 
        
        if (horizontalRight.sqrMagnitude > 0.001f)
        {
            // Atan2 extracts the exact clockwise rotation of their hands!
            yaw = Mathf.Atan2(-horizontalRight.y, horizontalRight.x) * Mathf.Rad2Deg;
        }

        // Clamp
        pitch = Mathf.Clamp(pitch, -maxAngle, maxAngle);
        yaw = Mathf.Clamp(yaw, -maxAngle, maxAngle);

        // Calculate final constrained target rotation
        Quaternion targetLocalRot = Quaternion.Euler(pitch, yaw, 0f);

        // Smoothly rotate the pivot.
        pivot.localRotation = Quaternion.Slerp(pivot.localRotation, targetLocalRot, Time.deltaTime * rotationSpeed);
    }

    float Normalize(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}