using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Rendering;

public class VRPortal : MonoBehaviour
{
    public Transform xrOriginRoot; // Lo usamos SOLO para moverlo.
    public Material duplicatedMaterial; 
    public VRPortal destinationPortal;
    public Camera playerCamera; // La cámara del jugador, para calcular la posición relativa al portal
    public vrPortalCamera portalCamera; // Referencia al script que controla las cámaras del portal
    [System.Serializable]
    public struct DuplicatedObjects
    {
        public GameObject original;
        public GameObject duplicate;
    }
    public List<DuplicatedObjects> duplicatedObjects = new List<DuplicatedObjects>();
    private bool portalCameraStatus = true; // Estado de las cámaras del portal
    private static readonly Matrix4x4 PortalFlip = Matrix4x4.Rotate(Quaternion.Euler(0f, 180f, 0f));
    //Para mostrar 
    public MeshRenderer portalScreenRenderer;

    private void OnEnable()
    {
        RenderPipelineManager.beginContextRendering += OnBeginContextRendering;
        Application.onBeforeRender += OnBeforeRender;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginContextRendering -= OnBeginContextRendering;
        Application.onBeforeRender -= OnBeforeRender;
    }

    private void OnBeginContextRendering(ScriptableRenderContext context, List<Camera> cameras)
    {
        if (!IsReady() || !cameras.Contains(playerCamera)) return;
        SyncPortalView();
    }

    private void OnBeforeRender()
    {
        if (IsReady())
            SyncPortalView();
    }

    private bool IsReady()
    {
        return portalCameraStatus &&
               portalCamera != null &&
               playerCamera != null &&
               destinationPortal != null;
    }

    private void SyncPortalView()
    {
        Matrix4x4 destToThis = transform.localToWorldMatrix * PortalFlip * destinationPortal.transform.worldToLocalMatrix;

        portalCamera.transform.SetPositionAndRotation(
            destToThis.MultiplyPoint3x4(playerCamera.transform.position),
            destToThis.rotation * playerCamera.transform.rotation
        );

        portalCamera.SyncStereoEyes(playerCamera, destToThis, this.transform);
    }

    private void Start()
    {
        Material portalMat = portalScreenRenderer.material;
        portalMat.SetTexture("_leftTex", destinationPortal.portalCamera.leftRenderTexture);
        portalMat.SetTexture("_RightTex", destinationPortal.portalCamera.rightRenderTexture);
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
            GameObject duplicate = Instantiate(original);
            duplicate.GetComponent<Renderer>().material = duplicatedMaterial;
            duplicate.GetComponent<Collider>().enabled = false; // Desactivamos el collider del duplicado
            duplicate.tag = "Duplicated"; // Cambiamos la etiqueta para diferenciarlos
            duplicatedObjects.Add(
                new DuplicatedObjects 
                { 
                    original = original, 
                    duplicate = duplicate
                }
            );
        }
    }
    void Update()
    {
        foreach (var obj in duplicatedObjects)
        {
            if (obj.original != null && obj.duplicate != null)
            {
                Vector3 positionOffset = obj.original.transform.position - transform.position;
        
                // Movemos la raíz, lo que arrastrará a la cámara consigo manteniendo su posición relativa
                obj.duplicate.transform.position = destinationPortal.transform.position + positionOffset;
            }
        }
    }
    public void HandleTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 playerHeadPosition = other.transform.position;
            Vector3 portalToHead = playerHeadPosition - transform.position;
            bool exitedFromFront = Vector3.Dot(transform.forward, portalToHead) > 0f;
            
            Debug.Log("exitedFromFront: " + exitedFromFront);
            
            if (!exitedFromFront)
            {
                Teleport();
                deleteAllDuplicatedObjects();
            }
            return;
        }

        if (other.CompareTag("Grabbable"))
        {
            Debug.Log("Es agarrable");
            Vector3 objectPosition = other.transform.position;
            Vector3 portalToObject = objectPosition - transform.position;
            bool exitedFromFront = Vector3.Dot(transform.forward, portalToObject) > 0f;
            if (exitedFromFront)
            {
                deleteDuplicatedObject(other.gameObject);
                Debug.Log("Sale por el frente con nombre: " + other.name);
                return;
            }
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabbalbeObject =
                other.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grabbalbeObject != null && grabbalbeObject.isSelected)
            {
                Debug.Log("Es sostenido por el jugador, no teletransporta: " + other.name);
                return;
            }
            else
            {
                Debug.Log("objeto suelto");
                //Es un objeto que lo arrojaron, por lo que lo teletransportamos al otro portal y eliminamos el duplicado
                Debug.Log("Sale por atras, teletransportando: " + other.name);
                GameObject original = other.gameObject;
                TeleportObject(original);
                deleteDuplicatedObject(original);
            }
            return;
        }
    }
    private void deleteDuplicatedObject(GameObject original)
    {
        for (int i = 0; i < duplicatedObjects.Count; i++)
        {
            if (duplicatedObjects[i].original.Equals(original))
            {
                Destroy(duplicatedObjects[i].duplicate);
                duplicatedObjects.RemoveAt(i);
                break;
            }
        }
    }
    private void deleteAllDuplicatedObjects()
    {
        foreach (var obj in duplicatedObjects)
        {
            if (obj.duplicate != null)
            {
                Destroy(obj.duplicate);
            }
        }
        duplicatedObjects.Clear();
    }

    public void turnOnPortalCameras()
    {
        portalCameraStatus = true;
        portalCamera.turnOnCameras();
    }
    public void turnOffPortalCameras()
    {
        portalCameraStatus = false;
        portalCamera.turnOffCameras();
    }
    public Vector3 getCameraDistanceToPortal()
    {
        return playerCamera.transform.position - transform.position;
    }

    private void Teleport()
    {
        turnOnPortalCameras();
        // Calculamos el offset basándonos en la posición actual de la raíz completa
        Vector3 positionOffset = xrOriginRoot.position - transform.position;
        
        // Movemos la raíz, lo que arrastrará a la cámara consigo manteniendo su posición relativa
        xrOriginRoot.position = destinationPortal.transform.position + positionOffset;
        destinationPortal.turnOffPortalCameras();
    }
    private void TeleportObject(GameObject original)
    {
        // Calculamos el offset basándonos en la posición actual del objeto
        Vector3 positionOffset = original.transform.position - transform.position;
        
        // Movemos el objeto al otro portal manteniendo su posición relativa
        original.transform.position = destinationPortal.transform.position + positionOffset;
    }

}