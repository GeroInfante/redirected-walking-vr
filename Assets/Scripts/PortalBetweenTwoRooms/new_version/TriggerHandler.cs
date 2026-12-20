using UnityEngine;

public class TriggerHandler
{
    private VRPortal portal;
    private PortalObjectsRegistry portalObjectsRegistry;
    public TriggerHandler(VRPortal portal)
    {
        this.portal = portal;
        this.portalObjectsRegistry = portal.getPortalObjectsRegistry();
    }
    public void HandleTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        { 
            Debug.Log("Entered portal from front"); return; 
        } 
        if(other.CompareTag("Grabbable"))
        {
            GameObject original = other.gameObject; 
            if(portalObjectsRegistry.IsCrossHeldObject(original))
            {
                portalObjectsRegistry.DeleteCrossHeldObject(original);
                return;
            }
            GameObject duplicate = UnityEngine.Object.Instantiate(original);
            duplicate.GetComponent<Renderer>().material = portal.duplicatedMaterial;
            duplicate.GetComponent<Collider>().enabled = false; // Desactivamos el collider del duplicado
            duplicate.tag = "Duplicated"; // Cambiamos la etiqueta para diferenciarlos
            portalObjectsRegistry.RegisterDuplicatedObject(original, duplicate);
        }
    }
    public void HandleTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 playerHeadPosition = other.transform.position;
            Vector3 portalToHead = playerHeadPosition - portal.transform.position;
            bool exitedFromFront = Vector3.Dot(portal.transform.forward, portalToHead) > 0f;
            
            Debug.Log("exitedFromFront: " + exitedFromFront);
            
            if (!exitedFromFront)
            {
                portal.TeleportPlayer();
                portalObjectsRegistry.deleteAllDuplicatedObjects();
            }
            return;
        }

        if (other.CompareTag("Grabbable"))
        {
            Debug.Log("Es agarrable");
            Vector3 objectPosition = other.transform.position;
            Vector3 portalToObject = objectPosition - portal.transform.position;
            bool exitedFromFront = Vector3.Dot(portal.transform.forward, portalToObject) > 0f;
            if (exitedFromFront)
            {
                portalObjectsRegistry.DeleteDuplicatedObject(other.gameObject);
                Debug.Log("Sale por el frente con nombre: " + other.name);
                return;
            }
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabbalbeObject =
                other.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grabbalbeObject != null && grabbalbeObject.isSelected)
            {
                Debug.Log("Es sostenido por el jugador, no teletransporta: " + other.name);
                //Deberia mantener el duplicado hasta que lo suelte en la parte de atras del portal, y ahi si teletransportarlo y eliminar el duplicado
                portalObjectsRegistry.RegisterCrossHeldObject(other.gameObject);
                return;
            }
            else
            {
                Debug.Log("objeto suelto");
                //Es un objeto que lo arrojaron, por lo que lo teletransportamos al otro portal y eliminamos el duplicado
                Debug.Log("Sale por atras, teletransportando: " + other.name);
                GameObject original = other.gameObject;
                portal.TeleportObject(original);
                portalObjectsRegistry.DeleteDuplicatedObject(original);
            }
            return;
        }
    }
}
