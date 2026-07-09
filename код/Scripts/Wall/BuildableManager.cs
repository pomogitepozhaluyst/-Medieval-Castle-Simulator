using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance;
    public GameObject UIBuildingManager;
    [Header("References")]
    public List<GameObject> buildableObjects;
    public Camera mainCamera;

    [Header("Settings")]
    public float buildHeightOffset = 0.1f;

    [Header("Cameras")]
    public GameObject defaultCamera;
    public GameObject buildingCamera;

    [Header("Selection")]
    public int currentObjectIndex = 0;

    private GameObject currentGhost;
    private bool isBuildingMode;
    private bool isDragging;
    private Vector3 dragStartPos;
private float massRemovalTimer = 0f;
private const float massRemovalDelay = 0.1f;
private bool isRemoving = false;
    private List<GameObject> placedObjects = new List<GameObject>();
    private List<GameObject> dragPreview = new List<GameObject>();

    public GridManager grid;
    private List<Renderer> ghostRenderers = new List<Renderer>();

    public GameObject CurrentPrefab => buildableObjects.Count > 0 ? buildableObjects[currentObjectIndex] : null;
    public Parameters parameters;
    void Awake()
    {
        Instance = this;
        
        if (grid == null)
            grid = FindAnyObjectByType<GridManager>();
    }

void Update()
{
    if (parameters.input.rotateCamera)
        {
            buildingCamera.transform.eulerAngles += new Vector3(0f, 45f, 0f);
        }
        parameters.input.rotateCamera = false;
    if (!isBuildingMode) return;

    HandleSelectionInput();
    HandleRotation();

    if (Input.GetKeyDown(KeyCode.Escape))
        ExitBuildingMode();

    UpdateGhost();

    HandleBuildInput();
    HandleRemoval(); 
}

void HandleRemoval()
{
    if (IsPointerOverUI()) return;
    
    if (Input.GetMouseButton(1))
    {
        if (!isRemoving)
        {
            isRemoving = true;
            massRemovalTimer = 0f;
        }
        
        massRemovalTimer += Time.deltaTime;
        
        if (massRemovalTimer >= massRemovalDelay)
        {
            massRemovalTimer = 0f;
            RemoveAtCursor();
        }
    }
    else
    {
        isRemoving = false;
        massRemovalTimer = 0f;
    }
}


    public void ToggleBuildingMode()
    {
        isBuildingMode = !isBuildingMode;

        if (isBuildingMode) EnterBuildingMode();
        else ExitBuildingMode();
    }

    void EnterBuildingMode()
    {
        Debug.Log("Enter Building Mode");
        buildingCamera.transform.rotation = Quaternion.Euler(35.264f, 45f, 0f);
        if (defaultCamera) defaultCamera.SetActive(false);
        if (buildingCamera) buildingCamera.SetActive(true);

        UIBuildingManager.SetActive(true);

        grid.SetBuildMode(true);
        CreateGhost();
    }

    void ExitBuildingMode()
    {
        Debug.Log("Exit Building Mode");
        
        grid.SetBuildMode(false);

        if (defaultCamera) defaultCamera.SetActive(true);
        if (buildingCamera) buildingCamera.SetActive(false);

        UIBuildingManager.SetActive(false);
        

        if (currentGhost) Destroy(currentGhost);
        currentGhost = null;
        isDragging = false;

        ClearDragPreview();
        ghostRenderers.Clear();
    }

    void CreateGhost()
    {
        if (CurrentPrefab == null)
        {
            Debug.LogError("No prefab selected!");
            return;
        }
        
        currentGhost = Instantiate(CurrentPrefab);
        currentGhost.name = "Ghost_" + CurrentPrefab.name;
        
        
        ghostRenderers.Clear();
        var allRenderers = currentGhost.GetComponentsInChildren<Renderer>(true);
        ghostRenderers.AddRange(allRenderers);
        
        Debug.Log($"Ghost created with {ghostRenderers.Count} renderers");
        
        
        foreach (var r in ghostRenderers)
        {
            if (r != null)
                r.enabled = true;
        }
        
        
        
    
    placedObjects.Add(obj);
    
    
    grid.InvalidateObjectCache(obj);
    
    
    grid.OccupyCells(obj);
    
    Debug.Log($"Placed {obj.name} at {pos}");
}
void HandleRemovalInput()
{
    
    if (Input.GetMouseButtonDown(1) && !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))
    {
        RemoveAtCursor();
    }
}

void RemoveAtCursor()
{
    Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
    RaycastHit hit;
    
    if (Physics.Raycast(ray, out hit, 1000f, (int)LayerMask.GetMask("Buildings"), QueryTriggerInteraction.Collide))
    {
        GameObject hitObject = hit.collider.gameObject;
        GameObject rootObject = hitObject.transform.root.gameObject;
        
        if (placedObjects.Contains(rootObject))
        {
            RemoveObject(rootObject);
            return;
        }
        
        Transform parent = hitObject.transform.parent;
        while (parent != null)
        {
            if (placedObjects.Contains(parent.gameObject))
            {
                RemoveObject(parent.gameObject);
                return;
            }
            parent = parent.parent;
        }
    }
    
    
    Vector3 mousePos = GetMouseWorldPosition();
    Vector2Int cell = grid.WorldToGrid(mousePos);
    if (cell.x >= 0 && cell.y >= 0)
    {
        GameObject obj = grid.GetObjectAtCell(cell);
        if (obj != null && placedObjects.Contains(obj))
        {
            RemoveObject(obj);
        }
    }
}

void RemoveObject(GameObject obj)
{
    if (obj == null) return;
    
    Debug.Log($"Removing object: {obj.name}");
    
    placedObjects.Remove(obj);
    grid.FreeCells(obj);
    Destroy(obj);
}

void HandleMassRemoval()
{
    
    if (Input.GetMouseButton(1) && (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)))
    {
        massRemovalTimer += Time.deltaTime;
        
        if (massRemovalTimer >= massRemovalDelay)
        {
            massRemovalTimer = 0f;
            RemoveAtCursor();
        }
    }
    else
    {
        massRemovalTimer = 0f;
    }
}

List<Vector3> GetLine(Vector3 start, Vector3 end)
{
    List<Vector3> result = new List<Vector3>();
    
    
    Vector2Int startCell = grid.WorldToGrid(start);
    Vector2Int endCell = grid.WorldToGrid(end);
    
    
    if (startCell.x < 0 || startCell.y < 0 || endCell.x < 0 || endCell.y < 0)
        return result;
    
    
    int dx = Mathf.Abs(endCell.x - startCell.x);
    int dz = Mathf.Abs(endCell.y - startCell.y);
    
    
    int stepX = endCell.x > startCell.x ? 1 : -1;
    int stepZ = endCell.y > startCell.y ? 1 : -1;
    
    int x = startCell.x;
    int z = startCell.y;
    
    
    int error = dx - dz;
    
    while (true)
    {
        
        Vector2Int cell = new Vector2Int(x, z);
        result.Add(grid.GridToWorld(cell));
        
        
        if (x == endCell.x && z == endCell.y)
            break;
        
        int e2 = 2 * error;
        if (e2 > -dz)
        {
            error -= dz;
            x += stepX;
        }
        if (e2 < dx)
        {
            error += dx;
            z += stepZ;
        }
    }
    
    return result;
}

    void ClearDragPreview()
    {
        foreach (var obj in dragPreview)
            if (obj) Destroy(obj);
        
        dragPreview.Clear();
    }

    void HandleSelectionInput()
    {
        for (int i = 0; i < buildableObjects.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                SelectObject(i);
        }
    }

    void HandleRotation()
    {
        if (Input.GetKeyDown(KeyCode.R) && currentGhost)
        {
            currentGhost.transform.Rotate(0, 90, 0);
            grid.InvalidateObjectCache(currentGhost);
        }
    }

    public void SelectObject(int index)
    {
        if (index == currentObjectIndex) return;
        
        currentObjectIndex = index;
        
        if (currentGhost)
        {
            Destroy(currentGhost);
            CreateGhost();
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, Vector3.zero);
        
        if (plane.Raycast(ray, out float distance))
            return ray.GetPoint(distance);
        
        return Vector3.zero;
    }

    float GetTerrainHeight(Vector3 pos)
    {
        if (grid != null && grid.terrain != null)
            return grid.terrain.SampleHeight(pos);
        
        return 0f;
    }
}
