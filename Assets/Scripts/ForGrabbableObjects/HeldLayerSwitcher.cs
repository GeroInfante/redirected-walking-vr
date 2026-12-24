using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public class HeldLayerSwitcher : MonoBehaviour
{
    private XRGrabInteractable grabInteractable;
    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        gameObject.layer = LayerMask.NameToLayer("Default");

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        gameObject.layer = LayerMask.NameToLayer("HeldObject");
    }

    void OnRelease(SelectExitEventArgs args)
    {
        gameObject.layer = LayerMask.NameToLayer("Default");
    }
}
