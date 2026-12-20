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
    private TriggerHandler triggerHandler;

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
        triggerHandler = new TriggerHandler(this);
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

    public void deleteDuplicatedObject(GameObject original)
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
    public void deleteAllDuplicatedObjects()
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

    public void Teleport()
    {
        turnOnPortalCameras();
        // Calculamos el offset basándonos en la posición actual de la raíz completa
        Vector3 positionOffset = xrOriginRoot.position - transform.position;
        
        // Movemos la raíz, lo que arrastrará a la cámara consigo manteniendo su posición relativa
        xrOriginRoot.position = destinationPortal.transform.position + positionOffset;
        destinationPortal.turnOffPortalCameras();
    }
    public void TeleportObject(GameObject original)
    {
        // Calculamos el offset basándonos en la posición actual del objeto
        Vector3 positionOffset = original.transform.position - transform.position;
        
        // Movemos el objeto al otro portal manteniendo su posición relativa
        original.transform.position = destinationPortal.transform.position + positionOffset;
    }
    public TriggerHandler getTriggerHandler()
    {
        return triggerHandler;
    }

}