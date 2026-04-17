using UnityEngine;

public class Meteorite : MonoBehaviour
{
    public float rotationSpeed = 30f;
    public float floatAmplitude = 0.2f;
    public float floatSpeed = 1f;

    [SerializeField] private Transform targetShip; // assign in inspector
    [SerializeField] private float moveSpeed = 0.5f; // slow movement

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Rotate
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        // Floating motion (local offset)
        float offset = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        Vector3 floatOffset = new Vector3(0, offset, 0);

        // Move toward ship slowly
        if (targetShip != null)
        {
            Vector3 direction = (targetShip.position - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        // Apply floating on top of movement
        transform.position += floatOffset * Time.deltaTime;
    }
}