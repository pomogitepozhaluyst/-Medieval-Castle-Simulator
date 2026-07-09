using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [Header("Grid Settings")]
    public Terrain terrain;
    public float cellSize = 2.0f;

    private Dictionary<Vector2Int, GameObject> occupiedCells = new Dictionary<Vector2Int, GameObject>();
    private Dictionary<GameObject, List<Vector2Int>> objectCellsCache = new Dictionary<GameObject, List<Vector2Int>>();
    private Dictionary<Vector2Int, GameObject> gridVisuals = new Dictionary<Vector2Int, GameObject>();
    private List<GameObject> selectedObjects = new List<GameObject>();

    [Header("Build Zones")]
    public List<BoxCollider> buildZones = new List<BoxCollider>();

    [Header("Materials")]
    public Material defaultMaterial;
    public Material activeMaterial;
    public Material occupiedMaterial;

    [Header("Build Mode")]
    public bool buildMode = false;

    public Vector2Int currentActiveCell { get; private set; }
    private Vector2Int lastActiveCell;

    public Parameters parameters;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CreateGrid();
        SetGridVisibility(false);
    }

    void Update()
    {
        if (!buildMode) return;
        UpdateActiveCell();
        UpdateActiveVisual();
    }

    void CreateGrid()
    {
        foreach (var visual in gridVisuals.Values)
        {
            if (visual != null) Destroy(visual);
        }
        gridVisuals.Clear();

        if (buildZones == null || buildZones.Count == 0)
        {
            Debug.LogError("No build zones!");
            return;
        }

        foreach (var zone in buildZones)
        {
            if (zone == null) continue;
            
            Bounds bounds = zone.bounds;
            
            int cellsX = Mathf.CeilToInt(bounds.size.x / cellSize);
            int cellsZ = Mathf.CeilToInt(bounds.size.z / cellSize);
            
            Vector3 minPoint = bounds.min;
            
            for (int x = 0; x < cellsX; x++)
            {
                for (int z = 0; z < cellsZ; z++)
                {
                    
                    float posX = minPoint.x + x * cellSize + cellSize * 0.5f;
                    float posZ = minPoint.z + z * cellSize + cellSize * 0.5f;
                    Vector3 cellCenter = new Vector3(posX, 0, posZ);
                    
                    if (!bounds.Contains(cellCenter))
                        continue;
                    
                    
                    Vector2Int cell = new Vector2Int(x, z);
                    
                    
                    float terrainHeight = terrain != null ? terrain.SampleHeight(cellCenter) : 0;
                    cellCenter.y = terrainHeight + 0.1f;
                    
                    GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    quad.name = $"GridCell_{cell.x}_{cell.y}";
                    quad.transform.position = cellCenter;
                    quad.transform.rotation = Quaternion.Euler(90, 0, 0);
                    quad.transform.localScale = new Vector3(cellSize * 0.9f, cellSize * 0.9f, 1);
                    
                    Renderer renderer = quad.GetComponent<Renderer>();
                    if (defaultMaterial != null)
                        renderer.material = defaultMaterial;
                    
                    Destroy(quad.GetComponent<Collider>());
                    quad.SetActive(false);
                    
                    gridVisuals[cell] = quad;
                }
            }
        }
    }

    

    
    
    
public Vector2Int WorldToGrid(Vector3 worldPos)
{
    foreach (var zone in buildZones)
    {
        if (zone == null) continue;
        
        Bounds bounds = zone.bounds;
        
        if (bounds.Contains(worldPos))
        {
            Vector3 localPos = worldPos - bounds.min;
            
            int x = Mathf.FloorToInt(localPos.x / cellSize);
            int z = Mathf.FloorToInt(localPos.z / cellSize);
            
            
            int maxX = Mathf.CeilToInt(bounds.size.x / cellSize) - 1;
            int maxZ = Mathf.CeilToInt(bounds.size.z / cellSize) - 1;
            
            if (x >= 0 && x <= maxX && z >= 0 && z <= maxZ)
            {
                return new Vector2Int(x, z);
            }
        }
    }
    
    return new Vector2Int(-1, -1);
}

    
    
    
public Vector3 GridToWorld(Vector2Int grid)
{
    
    foreach (var zone in buildZones)
    {
        if (zone == null) continue;
        
        Bounds bounds = zone.bounds;
        
        
        if (grid.x >= 0 && grid.x < Mathf.CeilToInt(bounds.size.x / cellSize) &&
            grid.y >= 0 && grid.y < Mathf.CeilToInt(bounds.size.z / cellSize))
        {
            
            float worldX = bounds.min.x + grid.x * cellSize + cellSize * 0.5f;
            float worldZ = bounds.min.z + grid.y * cellSize + cellSize * 0.5f;
            
            return new Vector3(worldX, 0, worldZ);
        }
    }
    
    return Vector3.zero;
}

    
    
    
    public Vector3 GetSnappedPosition(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / cellSize);
        int z = Mathf.RoundToInt(worldPos.z / cellSize);
        
        return new Vector3(x * cellSize, 0, z * cellSize);
    }

    
    
    
public Vector3 GetActiveCellWorldPosition()
{
    if (currentActiveCell.x >= 0 && currentActiveCell.y >= 0)
        return GridToWorld(currentActiveCell);
    
    return Vector3.zero;
}

void UpdateActiveCell()
{
    Ray ray = Camera.main.ScreenPointToRay(parameters.input.mousePosition);
    
    
    
    int layerMask = LayerMask.GetMask("Terrain"); 
    
    if (terrain != null)
    {
        
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, layerMask))
        {
            Vector3 hitPoint = hit.point;
            currentActiveCell = WorldToGrid(hitPoint);
        }
    }
    else
    {
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        if (plane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            currentActiveCell = WorldToGrid(hitPoint);
        }
    }
}

void UpdateActiveVisual()
{
    if (currentActiveCell == lastActiveCell) return;

    
    if (gridVisuals.ContainsKey(lastActiveCell))
    {
        UpdateCellMaterial(lastActiveCell);
    }

    
    if (gridVisuals.ContainsKey(currentActiveCell))
    {
        UpdateCellMaterial(currentActiveCell);
        
        
        Debug.Log($"Active cell: {currentActiveCell}");
    }
    else
    {
        
        Debug.Log($"Cell {currentActiveCell} is outside build zones");
    }

    lastActiveCell = currentActiveCell;
}

void UpdateCellMaterial(Vector2Int cell)
{
    if (!gridVisuals.ContainsKey(cell)) return;
    
    Renderer renderer = gridVisuals[cell].GetComponent<Renderer>();
    if (renderer == null) return;
    
    
    if (cell == currentActiveCell && activeMaterial != null)
    {
        renderer.material = activeMaterial;
    }
    
    else if (occupiedCells.ContainsKey(cell) && occupiedMaterial != null)
    {
        renderer.material = occupiedMaterial;
    }
    
    else if (defaultMaterial != null)
    {
        renderer.material = defaultMaterial;
    }
}

    

public List<Vector2Int> GetCellsFromObject(GameObject obj)
{
    if (obj == null) return new List<Vector2Int>();

    if (objectCellsCache.ContainsKey(obj))
        return objectCellsCache[obj];

    List<Vector2Int> cells = new List<Vector2Int>();
    
    
    
    BoxCollider col = obj.GetComponent<BoxCollider>();
    if (col == null)
    {
        col = obj.GetComponentInChildren<BoxCollider>();
    }

    if (col == null)
    {
        
        Vector2Int centerCell = WorldToGrid(obj.transform.position);
        if (centerCell.x >= 0 && centerCell.y >= 0)
            cells.Add(centerCell);
    }
    else
    {
        Vector3 min = col.bounds.min;
        Vector3 max = col.bounds.max;
        
        Vector2Int minCell = WorldToGrid(min);
        Vector2Int maxCell = WorldToGrid(max);
        
        
        int startX = Mathf.Min(minCell.x, maxCell.x);
        int endX = Mathf.Max(minCell.x, maxCell.x);
        int startZ = Mathf.Min(minCell.y, maxCell.y);
        int endZ = Mathf.Max(minCell.y, maxCell.y);
        
        for (int x = startX; x <= endX; x++)
        {
            for (int z = startZ; z <= endZ; z++)
            {
                Vector2Int cell = new Vector2Int(x, z);
                if (gridVisuals.ContainsKey(cell))
                {
                    cells.Add(cell);
                }
            }
        }
    }
    
    
    cells = new List<Vector2Int>(new HashSet<Vector2Int>(cells));
    
    if (cells.Count > 0)
        objectCellsCache[obj] = cells;
    
    return cells;
}

    public void InvalidateObjectCache(GameObject obj)
    {
        if (objectCellsCache.ContainsKey(obj))
            objectCellsCache.Remove(obj);
    }

public bool CanPlaceObject(GameObject obj)
{
    var cells = GetCellsFromObject(obj);
    
    Debug.Log($"Checking placement for {obj.name}. Cells count: {cells.Count}");
    
    foreach (var cell in cells)
    {
        Debug.Log($"Cell: {cell}, Occupied: {occupiedCells.ContainsKey(cell)}, HasVisual: {gridVisuals.ContainsKey(cell)}");
        
        if (occupiedCells.ContainsKey(cell))
        {
            Debug.Log($"FAIL: Cell {cell} is occupied by {occupiedCells[cell].name}");
            return false;
        }
        
        if (!gridVisuals.ContainsKey(cell))
        {
            Debug.Log($"FAIL: Cell {cell} is not in build zone");
            return false;
        }
    }
    
    Debug.Log($"SUCCESS: Can place object");
    return true;
}

public void OccupyCells(GameObject obj)
{
    var cells = GetCellsFromObject(obj);
    
    Debug.Log($"OccupyCells for {obj.name}. Cells count: {cells.Count}");
    
    foreach (var cell in cells)
    {
        if (!occupiedCells.ContainsKey(cell))
        {
            occupiedCells[cell] = obj;
            UpdateCellMaterial(cell);
            Debug.Log($"  Occupied cell: {cell}");
        }
        else
        {
            Debug.LogWarning($"  Cell {cell} already occupied by {occupiedCells[cell].name}");
        }
    }
}

    public void FreeCells(GameObject obj)
    {
        if (!objectCellsCache.ContainsKey(obj)) return;
        
        var cells = objectCellsCache[obj];
        
        foreach (var cell in cells)
        {
            if (occupiedCells.ContainsKey(cell) && occupiedCells[cell] == obj)
            {
                occupiedCells.Remove(cell);
                UpdateCellMaterial(cell);
            }
        }
        
        objectCellsCache.Remove(obj);
    }

    public GameObject GetObjectAtCell(Vector2Int cell)
    {
        return occupiedCells.ContainsKey(cell) ? occupiedCells[cell] : null;
    }

    public List<GameObject> GetObjectsInArea(Vector2Int start, Vector2Int end)
    {
        HashSet<GameObject> objects = new HashSet<GameObject>();
        
        int minX = Mathf.Min(start.x, end.x);
        int maxX = Mathf.Max(start.x, end.x);
        int minZ = Mathf.Min(start.y, end.y);
        int maxZ = Mathf.Max(start.y, end.y);
        
        for (int x = minX; x <= maxX; x++)
        {
            for (int z = minZ; z <= maxZ; z++)
            {
                GameObject obj = GetObjectAtCell(new Vector2Int(x, z));
                if (obj != null) objects.Add(obj);
            }
        }
        
        return new List<GameObject>(objects);
    }

    public void SetBuildMode(bool enabled)
    {
        buildMode = enabled;
        SetGridVisibility(enabled);
    }

    void SetGridVisibility(bool visible)
    {
        foreach (var kvp in gridVisuals)
        {
            if (kvp.Value != null)
                kvp.Value.SetActive(visible);
        }
    }

    public void AddToSelection(GameObject obj)
    {
        if (!selectedObjects.Contains(obj))
            selectedObjects.Add(obj);
    }

    public void ClearSelection()
    {
        selectedObjects.Clear();
    }

    public List<GameObject> GetSelectedObjects()
    {
        return selectedObjects;
    }
}

