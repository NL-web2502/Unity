using UnityEngine;
using System.Collections.Generic;

public class Navigation : MonoBehaviour
{
    [Header("Границы комнаты")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minZ = -10f;
    public float maxZ = 10f;

    [Header("Сетка")]
    public float cellSize = 2f;
    public LayerMask obstacleMask;

    private List<Vector3> path = new List<Vector3>();
    private int currentIndex = 0;

    void Start()
    {
        BuildPath();
    }

    // построение пути
    void BuildPath()
    {
        path.Clear();
        bool moveRight = true;
 
        for (float z = minZ; z <= maxZ; z += cellSize)
        {
            float startX = moveRight ? minX : maxX;
            float endX   = moveRight ? maxX : minX;
            float stepX  = moveRight ? cellSize : -cellSize; 
 
            for (float x = startX; moveRight ? x <= endX : x >= endX; x += stepX)
            {
                Vector3 point = new Vector3(x, 0.1f, z);
 
                if (!Physics.CheckSphere(point, cellSize * 0.6f, obstacleMask))
                {
                    path.Add(point);
                }
            }
             
            moveRight = !moveRight;
        }
        
        Debug.Log($"[Navigator] Маршрут из {path.Count} точек.");
    }
       
    public Vector3? GetNextPoint(Vector3 currentPosition)
    {
        if (currentIndex >= path.Count)
            return null;

        Vector3 target = path[currentIndex];
        Vector3 currentFlat = new Vector3(currentPosition.x, 0, currentPosition.z);
        Vector3 targetFlat = new Vector3(target.x, 0, target.z);

        if (Vector3.Distance(currentFlat, targetFlat) < 0.5f)
        {
            currentIndex++;
            if (currentIndex >= path.Count) return null;
            target = path[currentIndex];
        }

        return target;
    }

    void OnDrawGizmos()
    {
        if (path == null || path.Count == 0) return;
        
        Gizmos.color = Color.green;
        
        for (int i = 0; i < path.Count - 1; i++)
        {
            Gizmos.DrawLine(path[i], path[i+1]);
            Gizmos.DrawSphere(path[i], 0.1f);
        }
    }
}