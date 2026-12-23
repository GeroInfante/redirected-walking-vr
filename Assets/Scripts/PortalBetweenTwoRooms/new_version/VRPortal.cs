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
    private bool portalCameraStatus = true; // Estado de las cámaras del portal
    private static readonly Matrix4x4 PortalFlip = Matrix4x4.Rotate(Quaternion.Euler(0f, 180f, 0f));
    //Para mostrar 
    public MeshRenderer portalScreenRenderer;
    private TriggerHandler triggerHandler;
    private PortalObjectsRegistry portalObjectsRegistry;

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
    private void Awake()
    {
        portalObjectsRegistry = new PortalObjectsRegistry(this);
        triggerHandler = new TriggerHandler(this);
    }
    private void Start()
    {
        Material portalMat = portalScreenRenderer.material;
        portalMat.SetTexture("_leftTex", destinationPortal.portalCamera.leftRenderTexture);
        portalMat.SetTexture("_RightTex", destinationPortal.portalCamera.rightRenderTexture);
    }

    
    void Update()
    {
        portalObjectsRegistry.UpdateDuplicatedObjectsPositions();
        portalObjectsRegistry.VerifyCrossHeldObjects();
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

    public void TeleportPlayer()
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
        Debug.Log("TeleportObject: " + original.name + "con pos:" + original.transform.position + " en el portal " + transform.name+ " pos: " + transform.position + " Con offset " + positionOffset);
        
        // Movemos el objeto al otro portal manteniendo su posición relativa
        Debug.Log("Posicion del portal destino: " + destinationPortal.transform.position);
        original.transform.position = destinationPortal.transform.position + positionOffset;
        Debug.Log("TeleportObject: New position of object " + original.name + " is " + original.transform.position);
    }

    public void TeleportAllObjects()
    {
        foreach (var obj in portalObjectsRegistry.GetDuplicatedObjects())
        {
            GameObject original = obj.original;

            if (original != null && !portalObjectsRegistry.IsSelected(original))
            {
                original.GetComponent<SphereCollider>().enabled = false; // Desactivamos el collider del objeto original para evitar colisiones durante la teletransportación
                TeleportObject(obj.original);
                original.GetComponent<SphereCollider>().enabled = true; // Reactivamos el collider del objeto original después de la teletransportación
            }
        }
    }
    public TriggerHandler getTriggerHandler()
    {
        return triggerHandler;
    }

    public PortalObjectsRegistry getPortalObjectsRegistry()
    {
        return portalObjectsRegistry;
    }

}