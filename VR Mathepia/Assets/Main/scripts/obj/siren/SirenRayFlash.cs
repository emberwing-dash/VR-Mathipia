using UnityEngine;
using System.Collections.Generic;

public class SirenRayFlash : MonoBehaviour
{
    public int rayCount = 2;
    public float rayLength = 10f;
    public float rotationSpeed = 120f;

    public Color colorA = Color.red;
    public Color colorB = new Color(1f, 0.2f, 0.2f);

    private List<LineRenderer> rays = new List<LineRenderer>();

    void Start()
    {
        CreateRays();
    }

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        float t = Mathf.PingPong(Time.time * 4f, 1);
        float width = Mathf.Lerp(0.05f, 0.2f, t);
        Color c = Color.Lerp(colorA, colorB, t);

        foreach (var lr in rays)
        {
            lr.startColor = c;
            lr.endColor = c;
            lr.startWidth = width;
            lr.endWidth = width;
        }
    }

    void CreateRays()
    {
        float angleStep = 360f / rayCount;

        for (int i = 0; i < rayCount; i++)
        {
            GameObject ray = new GameObject("Ray_" + i);
            ray.transform.parent = transform;
            ray.transform.localPosition = Vector3.zero;

            LineRenderer lr = ray.AddComponent<LineRenderer>();
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.positionCount = 2;
            lr.useWorldSpace = false;

            float angle = i * angleStep;
            Vector3 dir = Quaternion.Euler(0, angle, 0) * Vector3.forward;

            lr.SetPosition(0, Vector3.zero);
            lr.SetPosition(1, dir * rayLength);

            rays.Add(lr);
        }
    }
}