using UnityEngine;

public class DestructionSegment : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;
    
    [Header("Visual States - Assign in Inspector")]
    public GameObject intactVisual;
    public GameObject damagedVisual;  
    public GameObject destroyedVisual;
    public GameObject leftEdgeDamaged;
    public GameObject rightEdgeDamaged;
    public GameObject bothEdgesDamaged;
    
    [Header("Destruction Effects")]
    public GameObject destructionEffect;
    
    [Header("Collision Settings")]
    public Collider mainCollider;
    public bool becomesPassableWhenDestroyed = true;
    
    
    private DestructionSegment leftNeighbor;
    private DestructionSegment rightNeighbor;
    
    
    private bool isLeftEdgeDamaged = false;
    private bool isRightEdgeDamaged = false;
    private bool isFullyDestroyed = false;
    private bool destructionEffectPlayed = false;

   

    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        Debug.Log($"TakeDamage called: {damage} damage at {hitPoint}. Current health: {currentHealth}");
        
        if (isFullyDestroyed)
        {
            Debug.Log("Segment already destroyed, ignoring damage");
            return;
        }
        
        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"Health after damage: {currentHealth}");
        
        CheckEdgeDamage(hitPoint);
        UpdateVisualState();
        
        if (currentHealth <= 0 && !isFullyDestroyed)
        {
            Debug.Log("Segment destroyed!");
            DestroySegment();
        }
    }

    void CheckEdgeDamage(Vector3 hitPoint)
    {
        Vector3 localHitPoint = transform.InverseTransformPoint(hitPoint);
        float edgeThreshold = 0.6f;
        
        Debug.Log($"Local hit point: {localHitPoint}, edge threshold: {edgeThreshold}");
        
        
        if (localHitPoint.x < -edgeThreshold && !isLeftEdgeDamaged && leftNeighbor != null)
        {
            isLeftEdgeDamaged = true;
            Debug.Log("Left edge damaged, notifying neighbor");
            leftNeighbor.NotifyRightEdgeDamaged();
        }
        
        
        if (localHitPoint.x > edgeThreshold && !isRightEdgeDamaged && rightNeighbor != null)
        {
            isRightEdgeDamaged = true;
            Debug.Log("Right edge damaged, notifying neighbor");
            rightNeighbor.NotifyLeftEdgeDamaged();
        }
    }

    public void NotifyLeftEdgeDamaged()
    {
        if (isFullyDestroyed) return; 
        
        isLeftEdgeDamaged = true;
        UpdateVisualState();
    }
    
    public void NotifyRightEdgeDamaged()
    {
        if (isFullyDestroyed) return; 
        
        isRightEdgeDamaged = true;
        UpdateVisualState();
    }

    void UpdateVisualState()
    {
        
        SetAllVisualsInactive();
        
        if (isFullyDestroyed)
        {
            if (destroyedVisual != null) destroyedVisual.SetActive(true);
            
            
            if (destructionEffect != null && !destructionEffectPlayed)
            {
                destructionEffect.SetActive(true);
                destructionEffectPlayed = true;
            }
            return;
        }
        
        float healthPercent = currentHealth / maxHealth;
        
        
        if (healthPercent > 0.6f)
        {
            
            if (isLeftEdgeDamaged && isRightEdgeDamaged)
            {
                if (bothEdgesDamaged != null) bothEdgesDamaged.SetActive(true);
                else if (intactVisual != null) intactVisual.SetActive(true);
            }
            else if (isLeftEdgeDamaged)
            {
                if (leftEdgeDamaged != null) leftEdgeDamaged.SetActive(true);
                else if (intactVisual != null) intactVisual.SetActive(true);
            }
            else if (isRightEdgeDamaged)
            {
                if (rightEdgeDamaged != null) rightEdgeDamaged.SetActive(true);
                else if (intactVisual != null) intactVisual.SetActive(true);
            }
            else
            {
                if (intactVisual != null) intactVisual.SetActive(true);
            }
        }
        else if (healthPercent > 0.3f)
        {
            
            if (damagedVisual != null) damagedVisual.SetActive(true);
            else if (intactVisual != null) intactVisual.SetActive(true);
        }
        else if (healthPercent > 0f)
        {
            
            if (destroyedVisual != null) destroyedVisual.SetActive(true);
            else if (damagedVisual != null) damagedVisual.SetActive(true);
            else if (intactVisual != null) intactVisual.SetActive(true);
        }
        
        Debug.Log($"Visual state updated. Health: {healthPercent * 100}%");
    }

    void SetAllVisualsInactive()
    {
        GameObject[] allVisuals = {
            intactVisual, damagedVisual, destroyedVisual,
            leftEdgeDamaged, rightEdgeDamaged, bothEdgesDamaged
        };
        
        foreach (GameObject visual in allVisuals)
        {
            if (visual != null) 
                visual.SetActive(false);
        }
    }

    void DestroySegment()
    {
        isFullyDestroyed = true;
        
        
        if (becomesPassableWhenDestroyed && mainCollider != null)
        {
            mainCollider.isTrigger = true;
        }
        
        UpdateVisualState();
        
        
        leftNeighbor?.OnNeighborDestroyed(false);
        rightNeighbor?.OnNeighborDestroyed(true);
    }

    public void OnNeighborDestroyed(bool neighborOnLeft)
    {
        if (isFullyDestroyed) return; 
        
        if (neighborOnLeft)
        {
            
            isLeftEdgeDamaged = true;
        }
        else
        {
            
            isRightEdgeDamaged = true;
        }
        
        UpdateVisualState();
    }

    
    public void Repair(float repairAmount)
    {
        if (isFullyDestroyed) return;
        
        currentHealth = Mathf.Min(maxHealth, currentHealth + repairAmount);
        
        
        if (currentHealth >= maxHealth)
        {
            isLeftEdgeDamaged = false;
            isRightEdgeDamaged = false;
        }
        
        UpdateVisualState();
        
        
        if (currentHealth > 0 && mainCollider != null)
        {
            mainCollider.isTrigger = false;
        }
        
        
        destructionEffectPlayed = false;
    }

    
    public bool IsFullyDestroyed() => isFullyDestroyed;
    public bool IsLeftEdgeDamaged() => isLeftEdgeDamaged;
    public bool IsRightEdgeDamaged() => isRightEdgeDamaged;
    public float GetHealthPercent() => currentHealth / maxHealth;
}