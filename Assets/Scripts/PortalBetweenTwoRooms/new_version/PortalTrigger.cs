using UnityEngine;

public class PortalTrigger : MonoBehaviour
{
    public VRPortal parentPortal;
    
    private void OnTriggerEnter(Collider other)
    {
        if (parentPortal != null)
        {
            Debug.Log("PortalTrigger: OnTriggerEnter called for " + other.name);
            parentPortal.getTriggerHandler().HandleTriggerEnter(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (parentPortal != null)
        {
            Debug.Log("PortalTrigger: OnTriggerExit called for " + other.name);
            parentPortal.getTriggerHandler().HandleTriggerExit(other);
        }
    }
}