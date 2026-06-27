using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BuildableObject : MonoBehaviour
{
    [Header("Building Settings")]
    public string objectName = "Buildable Object";
    public bool allowDragBuilding = true;
    public bool canRotate = true;

    [Header("Object Type")]
    public SnapPoint.SnapType objectType = SnapPoint.SnapType.None;

    [Header("Moat Settings")]
    public bool modifiesTerrain = false;
    [Range(0.005f, 0.02f)]
    public float terrainDepth = 0.01f;

    [Header("Terrain Modification Data")]
    public List<TerrainModification> terrainModifications = new List<TerrainModification>();

    [Header("Collider Settings")]
    public bool autoGenerateCollider = true;
    public bool isTriggerCollider = false;

    [Header("Trigger Collider")]
    public BoxCollider triggerCollider;


    void Start()
    {
        if (autoGenerateCollider && GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();

            if (objectType == SnapPoint.SnapType.Moat)
            {
                collider.size = new Vector3(1f, 0.5f, 1f);
                isTriggerCollider = true;
                triggerCollider = collider;

                // ДЛЯ РВОВ СРАЗУ ДЕЛАЕМ КОЛЛАЙДЕР ТРИГГЕРОМ
                collider.isTrigger = true;
            }
            else
            {
                collider.size = new Vector3(2f, 1f, 2f);
                // ДЛЯ НЕ-РВОВ коллайдер НЕ триггер
                collider.isTrigger = false;
            }

            collider.center = Vector3.zero;

            if (triggerCollider == null && isTriggerCollider)
            {
                triggerCollider = collider;
            }
        }

        if (objectType == SnapPoint.SnapType.Moat)
        {
            modifiesTerrain = true;

            // Убеждаемся, что все коллайдеры рва - триггеры
            foreach (var collider in GetComponentsInChildren<Collider>())
            {
                collider.isTrigger = true;
            }
        }

        if (objectType == SnapPoint.SnapType.Ladder)
        {
            allowDragBuilding = false;
            canRotate = true;
        }
    }
}

[System.Serializable]
public class TerrainModification
{
    public int x; // Координата X в heightmap
    public int z; // Координата Z в heightmap  
    public float originalHeight; // Оригинальная высота до модификации
    public float appliedDepth; // Глубина, которую мы применили (0-1)
    public float influence; // Сила влияния (0-1)
}
    