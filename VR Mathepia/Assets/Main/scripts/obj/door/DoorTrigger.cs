using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public ShapeAnalysisScenario shapeScenario;
    public DoorSlide[] doorSlides;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            if (doorSlides != null)
            {
                foreach (var slide in doorSlides)
                {
                    if (slide != null) slide.OpenDoor();
                }
            }

            if (shapeScenario != null)
            {
                shapeScenario.StartScenario();
            }
        }
    }
}