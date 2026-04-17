using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class HandleHandRestrictor : MonoBehaviour
{
    [Header("Hand Restriction")]
    [Tooltip("Check this if the object should only be grabbed by the left hand. Uncheck for right hand.")]
    public bool restrictToLeftHand = true;

    private XRGrabInteractable grab;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrab);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrab);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        // Try to get the interactor's component to search for XRHandTag
        Component interactorComponent = args.interactorObject as Component;
        if (interactorComponent != null)
        {
            XRHandTag handTag = interactorComponent.GetComponentInParent<XRHandTag>();

            // If wrong hand tries to grab or no tag is found
            if (handTag == null || handTag.isLeftHand != restrictToLeftHand)
            {
                // Force release safely 
                grab.enabled = false;
                grab.enabled = true;
            }
        }
    }
}