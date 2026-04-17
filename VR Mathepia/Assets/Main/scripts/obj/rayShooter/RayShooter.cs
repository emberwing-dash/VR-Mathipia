using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RayShooter : MonoBehaviour
{
    public enum RayMode { Shape, Precision }

    public RayMode currentMode = RayMode.Shape;

    public Transform firePoint;
    public LineRenderer lineRenderer;
    public Material rayMaterial;

    public XRGrabInteractable leftGrab;
    public XRGrabInteractable rightGrab;

    public GameObject meteor;
    public ShapeAnalysisScenario shapeScenario;
    public _3DCoordinateScenario coordinateScenario;

    public float rayDistance = 2000f; // Extremely long to reach the meteorite
    public int requiredScanPoints = 300;

    public bool hasHit = false;

    private InputDevice rightHand, leftHand;

    void Start()
    {
        rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
    }

    void Update()
    {
        if (!leftGrab.isSelected || !rightGrab.isSelected)
        {
            DisableRay();
            return;
        }

        if (!rightHand.isValid || !leftHand.isValid)
        {
            rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        }

        if (IsTriggerPressed())
        {
            if (currentMode == RayMode.Shape)
                ShootCone();
            else
                ShootPrecision();
        }
        else DisableRay();
    }

    bool IsTriggerPressed()
    {
        float r, l;
        return (rightHand.TryGetFeatureValue(CommonUsages.trigger, out r) && r > 0.1f) ||
               (leftHand.TryGetFeatureValue(CommonUsages.trigger, out l) && l > 0.1f);
    }

    void ShootCone()
    {
        if (meteor == null || firePoint == null) return;

        lineRenderer.enabled = true;
        // Make the line look like a wide Cone beam for Shape Analysis
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 4.0f;

        Vector3 start = firePoint.position;
        Vector3 forward = firePoint.forward;
        Vector3 meteorPos = meteor.transform.position;
        Vector3 dirToMeteor = (meteorPos - start).normalized;

        // Alignment hit tolerance so it doesn't fail on colliders or distant bounds
        float alignment = Vector3.Dot(forward, dirToMeteor);
        bool hit = alignment >= 0.98f;

        if (hit)
        {
            SetRayColor(Color.green);
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, meteorPos);

            if (!hasHit)
            {
                hasHit = true;

                // REAL GAMETIME DYNAMIC RAYCAST OBSERVATION
                List<Vector3> realPoints = new List<Vector3>();
                for (int i = 0; i < 300; i++)
                {
                    Vector2 spread = Random.insideUnitCircle * 2.0f; // Cone spread angle
                    Vector3 rayDir = Quaternion.Euler(spread.x, spread.y, 0) * forward;
                    
                    RaycastHit hitData;
                    if (Physics.Raycast(start, rayDir, out hitData, rayDistance))
                    {
                        if (hitData.collider.gameObject == meteor || hitData.collider.transform.IsChildOf(meteor.transform))
                        {
                            realPoints.Add(hitData.point);
                        }
                    }
                }

                // Fallback to true bounds if mesh collider is totally missing on meteor
                if (realPoints.Count == 0)
                {
                    Renderer rnd = meteor.GetComponentInChildren<Renderer>();
                    if (rnd != null)
                    {
                        Bounds b = rnd.bounds;
                        realPoints.Add(b.min);
                        realPoints.Add(b.max);
                    }
                    else
                    {
                       realPoints.Add(meteorPos); 
                    }
                }

                if (shapeScenario != null)
                    shapeScenario.OnShapeScanComplete(realPoints);
            }
        }
        else
        {
            SetRayColor(Color.red);
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, start + forward * rayDistance);
        }
    }

    void ShootPrecision()
    {
        if (meteor == null || firePoint == null) return;

        lineRenderer.enabled = true;
        // Keep it thin and precise like a laser
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;

        Vector3 start = firePoint.position;
        Vector3 forward = firePoint.forward;
        Vector3 meteorPos = meteor.transform.position;
        Vector3 dirToMeteor = (meteorPos - start).normalized;

        float alignment = Vector3.Dot(forward, dirToMeteor);
        bool hit = alignment >= 0.98f;

        if (hit)
        {
            SetRayColor(Color.green);
            
            // Do a real literal precision raycast to grab dynamic vertex hit point
            Vector3 finalHitPoint = meteorPos;
            RaycastHit realHit;
            if (Physics.Raycast(start, forward, out realHit, rayDistance))
            {
                finalHitPoint = realHit.point;
            }
            
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, finalHitPoint);

            if (!hasHit)
            {
                hasHit = true;
                if (coordinateScenario != null)
                    coordinateScenario.OnRayHitMeteor(finalHitPoint);
            }
        }
        else
        {
            SetRayColor(Color.red);
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, start + forward * rayDistance);
        }
    }

    void SetRayColor(Color c)
    {
        lineRenderer.startColor = c;
        lineRenderer.endColor = c;

        if (rayMaterial != null && rayMaterial.HasProperty("_Color"))
        {
            rayMaterial.color = c;
        }
    }

    void DisableRay()
    {
        if (lineRenderer != null)
            lineRenderer.enabled = false;
    }

    public void ResetHit()
    {
        hasHit = false;
        SetRayColor(Color.red);
    }
}