using UnityEngine;

public class SimpleProjectile : MonoBehaviour
{
    public float damage = 30f;
    public GameObject hitEffect;
    
    public bool hasHit = false;

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit) 
        {
            Debug.Log("Projectile already hit something, ignoring");
            return;
        }
        
        hasHit = true;
        Vector3 hitPoint = collision.contacts[0].point;
        
        Debug.Log($"Projectile hit: {collision.gameObject.name} at point: {hitPoint}");

        // Эффект попадания
        if (hitEffect != null)
        {
            GameObject effect = Instantiate(hitEffect, hitPoint, Quaternion.identity);
            Destroy(effect, 3f);
        }
        
        // Наносим урон сегменту стены
        DestructionSegment segment = collision.gameObject.GetComponent<DestructionSegment>();
        if (segment != null)
        {
            Debug.Log($"Found DestructionSegment! Applying {damage} damage");
            segment.TakeDamage(damage, hitPoint);
        }
        else
        {
            Debug.Log($"No DestructionSegment found on {collision.gameObject.name}");
            
            // Проверяем есть ли компонент в родителях
            segment = collision.gameObject.GetComponentInParent<DestructionSegment>();
            if (segment != null)
            {
                Debug.Log($"Found DestructionSegment in parent! Applying {damage} damage");
                segment.TakeDamage(damage, hitPoint);
            }
            else
            {
                // Проверяем есть ли компонент в детях
                segment = collision.gameObject.GetComponentInChildren<DestructionSegment>();
                if (segment != null)
                {
                    Debug.Log($"Found DestructionSegment in children! Applying {damage} damage");
                    segment.TakeDamage(damage, hitPoint);
                }
                else
                {
                    Debug.Log($"No DestructionSegment found anywhere on {collision.gameObject.name} or its children/parents");
                }
            }
        }
        
        // ВСЁ! Только флаг, больше ничего не меняем
    }
}