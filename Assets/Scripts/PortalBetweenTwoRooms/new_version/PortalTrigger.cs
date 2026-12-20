using UnityEngine;

public class PortalTrigger : MonoBehaviour
{
    public VRPortal parentPortal;
    private TriggerHandler triggerHandler;
    
    private void OnTriggerEnter(Collider other)
    {
        if (parentPortal != null)
        {
            Debug.Log("PortalTrigger: OnTriggerEnter called for " + other.name);
            triggerHandler.HandleTriggerEnter(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (parentPortal != null)
        {
            Debug.Log("PortalTrigger: OnTriggerExit called for " + other.name);
            triggerHandler.HandleTriggerExit(other);
        }
    }
    
    private void Start()
    {
        triggerHandler = parentPortal.getTriggerHandler();
    }
}