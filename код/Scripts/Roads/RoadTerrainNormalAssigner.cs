using UnityEngine;

[ExecuteInEditMode]
public class RoadTerrainNormalAssigner : MonoBehaviour
{
    [SerializeField] private Terrain targetTerrain;
    [SerializeField] private bool updateColors = true;


    void Start()
    {
        targetTerrain = GameObject.Find("Terrain").GetComponent<Terrain>();

        ApplyNormalsToVertexColors();
    }

    void Update()
    {
        if (updateColors)
        {
            ApplyNormalsToVertexColors();
            updateColors = false;
        }
    }

    public void ApplyNormalsToVertexColors()
    {
        if (targetTerrain == null) targetTerrain = Terrain.activeTerrain;
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null || targetTerrain == null) return;

        Mesh mesh = mf.sharedMesh;
        Vector3[] vertices = mesh.vertices;
        Color[] colors = new Color[vertices.Length];

        TerrainData td = targetTerrain.terrainData;
        Vector3 tPos = targetTerrain.transform.position;
        Vector3 tSize = td.size;

        for (int i = 0; i < vertices.Length; i++)
        {
            // Получаем мировую позицию вершины
            Vector3 worldPos = transform.TransformPoint(vertices[i]);
            
            // Считаем координаты на террейне
            float nx = (worldPos.x - tPos.x) / tSize.x;
            float nz = (worldPos.z - tPos.z) / tSize.z;
            
            // Получаем нормаль
            Vector3 n = td.GetInterpolatedNormal(nx, nz);
            
            // Упаковываем нормаль [-1, 1] в цвет [0, 1]
            colors[i] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
        }

        mesh.colors = colors;
        Debug.Log("Нормали записаны в Vertex Colors!");
    }
}