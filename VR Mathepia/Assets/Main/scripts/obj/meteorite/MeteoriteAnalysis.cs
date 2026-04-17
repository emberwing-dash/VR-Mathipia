using System.Collections.Generic;
using UnityEngine;

public class MeteoriteAnalysis : MonoBehaviour
{
    public Vector3 center;
    public float radius;
    public string shapeType;

    public void Analyze(List<Vector3> points)
    {
        if (points.Count == 0) return;

        // CENTER
        Vector3 sum = Vector3.zero;
        foreach (var p in points)
            sum += p;

        center = sum / points.Count;

        // RADIUS
        float total = 0;
        foreach (var p in points)
            total += Vector3.Distance(center, p);

        radius = total / points.Count;

        // SHAPE
        float variance = 0;
        foreach (var p in points)
        {
            float d = Vector3.Distance(center, p);
            variance += Mathf.Pow(d - radius, 2);
        }

        variance /= points.Count;

        shapeType = (variance < 0.05f) ? "Sphere-like" : "Irregular";
    }
}