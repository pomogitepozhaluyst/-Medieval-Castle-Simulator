/*using UnityEngine;

public class BuildableWall : BuildableObject
{
    [Header("Wall Specific Settings")]
    public float wallHeight = 3f;
    
public override bool CanPlaceAtPosition(Vector3 worldPosition)
{
    // Проверка поверхности
    if (requiresFlatSurface)
    {
        Ray ray = new Ray(worldPosition + Vector3.up * 0.5f, Vector3.down);
        float rayLength = 1f;
        
        if (Physics.Raycast(ray, out RaycastHit hit, rayLength))
        {
            float angle = Vector3.Angle(hit.normal, Vector3.up);
            if (angle > maxSurfaceAngle) return false;
        }
        else
        {
            return false;
        }
    }
    
    // Простая проверка - только если canOverlapWalls выключен
    if (!canOverlapWalls)
    {
        // Минимальная проверка на очень близкие объекты
        float checkDistance = 0.1f;
        Collider[] colliders = Physics.OverlapSphere(worldPosition, checkDistance);
        
        foreach (Collider collider in colliders)
        {
            BuildableObject otherObject = collider.GetComponent<BuildableObject>();
            if (otherObject != null && otherObject != this && otherObject.IsPlaced)
            {
                return false;
            }
        }
    }
    
    return true;
} 
    public override void OnPlace()
    {
        Debug.Log($"Wall '{objectName}' placed");
        CompleteBuild();
        OnPlaced?.Invoke();
    }
    
    public override void OnRemove()
    {
        Debug.Log($"Wall '{objectName}' removed");
        OnRemoved?.Invoke();
    }
}*/