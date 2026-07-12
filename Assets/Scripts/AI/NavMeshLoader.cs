using UnityEngine;
using UnityEngine.AI;

public class NavMeshLoader : MonoBehaviour
{
    public NavMeshData navMeshData;
    private NavMeshDataInstance instance;

    void OnEnable()
    {
        if (navMeshData != null)
        {
            instance = NavMesh.AddNavMeshData(navMeshData);
        }
    }

    void OnDisable()
    {
        if (instance.valid)
        {
            NavMesh.RemoveNavMeshData(instance);
        }
    }
}
