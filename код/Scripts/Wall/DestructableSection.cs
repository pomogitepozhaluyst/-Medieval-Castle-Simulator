/*using UnityEngine;
using System.Collections.Generic;

public class WallSection : MonoBehaviour
{
    [Header("Ссылки")]
    public Collider sectionCollider;
    public List<GameObject> fracturePieces = new List<GameObject>();
    
    [Header("Настройки")]
    public float maxHealth = 100f;
    public float fragmentMass = 50f;
    public float fragmentDrag = 0.1f;
    
    public float CurrentHealth => currentHealth;
    
    private float currentHealth;
    private DestructibleWall wallParent;
    private bool isDestroyed = false;
    private MeshRenderer sectionMeshRenderer;

    public void Initialize(float health, DestructibleWall parent)
    {
        maxHealth = health;
        currentHealth = maxHealth;
        wallParent = parent;
        isDestroyed = false;
        
        sectionMeshRenderer = GetComponent<MeshRenderer>();
        if (sectionMeshRenderer != null)
            sectionMeshRenderer.enabled = true;
        
        if (sectionCollider != null)
            sectionCollider.enabled = true;
        
        // ПОДГОТАВЛИВАЕМ ОБЛОМКИ
        foreach (var piece in fracturePieces)
        {
            if (piece != null)
            {
                piece.SetActive(false);
                
                // ДОБАВЛЯЕМ BOX COLLIDER ЕСЛИ НЕТ
                if (piece.GetComponent<Collider>() == null)
                {
                    //piece.AddComponent<BoxCollider>();
                   // MeshCollider meshCol = piece.AddComponent<MeshCollider>();
                   // meshCol.convex = true;
                }
                
                // ДОБАВЛЯЕМ RIGIDBODY ЕСЛИ НЕТ
                Rigidbody rb = piece.GetComponent<Rigidbody>();
                if (rb == null)
                {
                    rb = piece.AddComponent<Rigidbody>();
                    rb.mass = fragmentMass;
                    rb.linearDamping = fragmentDrag;
                    rb.angularDamping = 0.05f;
                    rb.isKinematic = true;
                }
            }
        }
        
        DisableFragmentCollisions();
    }

    void DisableFragmentCollisions()
    {
        for (int i = 0; i < fracturePieces.Count; i++)
        {
            if (fracturePieces[i] == null) continue;
            
            Collider col1 = fracturePieces[i].GetComponent<Collider>();
            if (col1 == null) continue;
            
            for (int j = i + 1; j < fracturePieces.Count; j++)
            {
                if (fracturePieces[j] == null) continue;
                
                Collider col2 = fracturePieces[j].GetComponent<Collider>();
                if (col2 != null)
                {
                    Physics.IgnoreCollision(col1, col2, true);
                }
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed) return;
        
        currentHealth -= damage;
        
        if (wallParent != null)
            wallParent.OnSectionHit(this, damage);
        
        if (currentHealth <= 0)
        {
            DestroySection();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isDestroyed) return;
        
        if (collision.gameObject.CompareTag("Projectile"))
        {
            float damage = 50f;
            TakeDamage(damage);
        }
    }



[Header("Настройки падения")]
public float fragmentsLifetime = 5f;
public float fallSpeed = 2f;
public float maxHorizontalOffset = 0.5f; // Случайное смещение в стороны
public float maxRotationSpeed = 30f; // Случайное вращение

void DestroySection()
{
    if (isDestroyed) return;
    
    isDestroyed = true;
    
    if (sectionMeshRenderer != null)
        sectionMeshRenderer.enabled = false;
    
    foreach (var piece in fracturePieces)
    {
        if (piece != null)
        {
            piece.SetActive(true);
            
            // УБИРАЕМ ВСЕ COLLIDERS
            Collider[] existingColliders = piece.GetComponents<Collider>();
            foreach (Collider col in existingColliders) Destroy(col);
            
            Rigidbody rb = piece.GetComponent<Rigidbody>();
            if (rb != null) Destroy(rb);
            
            // ЗАПУСКАЕМ ЕСТЕСТВЕННОЕ ПАДЕНИЕ СО СЛУЧАЙНЫМИ ПАРАМЕТРАМИ
            StartCoroutine(NaturalFall(piece));
        }
    }
    
    if (sectionCollider != null)
        sectionCollider.enabled = false;
        
    if (wallParent != null)
        wallParent.OnSectionDestroyed(this);
}

System.Collections.IEnumerator NaturalFall(GameObject piece)
{
    float timer = 0f;
    Vector3 startPosition = piece.transform.position;
    
    // СЛУЧАЙНЫЕ ПАРАМЕТРЫ ДЛЯ КАЖДОГО ОБЛОМКА
    Vector3 horizontalOffset = new Vector3(
        Random.Range(-maxHorizontalOffset, maxHorizontalOffset),
        0f,
        Random.Range(-maxHorizontalOffset, maxHorizontalOffset)
    );
    
    float rotationSpeed = Random.Range(-maxRotationSpeed, maxRotationSpeed);
    float individualFallSpeed = fallSpeed * Random.Range(0.8f, 1.2f); // Разная скорость
    
    Quaternion startRotation = piece.transform.rotation;
    
    while (timer < fragmentsLifetime)
    {
        if (piece == null) yield break;
        
        // ПАДЕНИЕ ВНИЗ + СЛУЧАЙНОЕ СМЕЩЕНИЕ + ВРАЩЕНИЕ
        float fallDistance = individualFallSpeed * timer;
        piece.transform.position = startPosition + 
            Vector3.down * fallDistance + 
            horizontalOffset * (fallDistance / 2f); // Смещение увеличивается при падении
        
        // ВРАЩЕНИЕ
        piece.transform.rotation = startRotation * Quaternion.Euler(0f, rotationSpeed * timer, 0f);
        
        timer += Time.deltaTime;
        yield return null;
    }
    
    if (piece != null)
        Destroy(piece);
}
    public void ForceDestroy()
    {
        if (!isDestroyed)
            DestroySection();
    }

    public bool IsAlive()
    {
        return !isDestroyed;
    }
}*/