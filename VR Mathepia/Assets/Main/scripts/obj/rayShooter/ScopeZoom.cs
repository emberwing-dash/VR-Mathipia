using UnityEngine;

public class ScopeZoom : MonoBehaviour
{
    public Camera playerCamera;

    public float zoomFOV = 20f;
    public float normalFOV = 60f;
    public float zoomSpeed = 5f;

    private bool isZooming = false;

    void Update()
    {
        if (playerCamera == null) return;

        float targetFOV = isZooming ? zoomFOV : normalFOV;

        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFOV,
            Time.deltaTime * zoomSpeed
        );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isZooming = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isZooming = false;
        }
    }
}