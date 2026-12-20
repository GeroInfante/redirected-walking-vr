using System.Collections.Generic;
using UnityEngine;

public class PortalObjectsRegistry
{
    private List<DuplicatedObjects> duplicatedObjects;
    private List<DuplicatedObjects> crossHeldObjects;
    private VRPortal portal;
    public PortalObjectsRegistry(VRPortal portal)
    {
        this.portal = portal;
        duplicatedObjects = new List<DuplicatedObjects>();
        crossHeldObjects = new List<DuplicatedObjects>();
    }

    public void RegisterDuplicatedObject(GameObject original, GameObject duplicate)
    {
        duplicatedObjects.Add(new DuplicatedObjects { original = original, duplicate = duplicate });
    }
    public void RegisterCrossHeldObject(GameObject original)
    {
        DuplicatedObjects pair = SearchObjectPair(original);
        if (pair.original != null && pair.duplicate != null)
        {
            crossHeldObjects.Add(pair);
        }
    }
    public bool IsCrossHeldObject(GameObject original)
    {
        foreach (var pair in crossHeldObjects)
        {
            if (pair.original.Equals(original))
            {
                return true;
            }
        }
        return false;
    }
    private DuplicatedObjects SearchObjectPair(GameObject original)
    {
        DuplicatedObjects pairToReturn = new DuplicatedObjects();
        foreach (var pair in duplicatedObjects)
        {
            if (pair.original.Equals(original))
            {
                pairToReturn = pair;
            }
        }

        return pairToReturn;
    }
    public void DeleteDuplicatedObject(GameObject original)
    {
        for (int i = 0; i < duplicatedObjects.Count; i++)
        {
            if (duplicatedObjects[i].original.Equals(original))
            {
                UnityEngine.Object.Destroy(duplicatedObjects[i].duplicate);
                duplicatedObjects.RemoveAt(i);
                break;
            }
        }
    }

    public void DeleteCrossHeldObject(GameObject original)
    {
        for (int i = 0; i < crossHeldObjects.Count; i++)
        {
            if (crossHeldObjects[i].original.Equals(original))
            {
                crossHeldObjects.RemoveAt(i);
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
                UnityEngine.Object.Destroy(obj.duplicate);
            }
        }
        duplicatedObjects.Clear();
    }

    public void UpdateDuplicatedObjectsPositions()
    {
        foreach (var obj in duplicatedObjects)
        {
            if (obj.original != null && obj.duplicate != null)
            {
                Vector3 positionOffset = obj.original.transform.position - portal.transform.position;
                obj.duplicate.transform.position = portal.destinationPortal.transform.position + positionOffset;
            }
        }
    }
}
