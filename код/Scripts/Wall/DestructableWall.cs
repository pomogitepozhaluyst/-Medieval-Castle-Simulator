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
    
    // Соседи
    private DestructionSegment leftNeighbor;
    private DestructionSegment rightNeighbor;
    
    // Состояния
    private bool isLeftEdgeDamaged = false;
    private bool isRightEdgeDamaged = false;
    private bool isFullyDestroyed = false;
    private bool destructionEffectPlayed = false;

   /* void Start()
    {
        currentHealth = maxHealth;
        Debug.Log($"DestructionSegment started with {maxHealth} health on {gameObject.name}");
        
        FindNeighbors();
        
        if (mainCollider == null)
            mainCollider = GetComponent<Collider>();
            
        if (destructionEffect != null)
            destructionEffect.SetActive(false);
            
        UpdateVisualState();
    }

    void FindNeighbors()
    {
        if (GridManager.Instance == null) 
        {
            Debug.Log("GridManager instance not found!");
            return;
        }
        
        Vector2Int currentCell = GridManager.Instance.WorldToGrid(transform.position);
        Debug.Log($"Finding neighbors for cell: {currentCell}");
        
        // Ищем левого соседа
        Vector2Int leftCell = new Vector2Int(currentCell.x - 1, currentCell.y);
        GameObject leftObject = GridManager.Instance.GetObjectAtCell(leftCell);
        if (leftObject != null)
        {
            leftNeighbor = leftObject.GetComponent<DestructionSegment>();
            Debug.Log($"Found left neighbor: {leftNeighbor != null}");
        }
        
        // Ищем правого соседа  
        Vector2Int rightCell = new Vector2Int(currentCell.x + 1, currentCell.y);
        GameObject rightObject = GridManager.Instance.GetObjectAtCell(rightCell);
        if (rightObject != null)
        {
            rightNeighbor = rightObject.GetComponent<DestructionSegment>();
            Debug.Log($"Found right neighbor: {rightNeighbor != null}");
        }
    }*/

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
        
        // Левый край
        if (localHitPoint.x < -edgeThreshold && !isLeftEdgeDamaged && leftNeighbor != null)
        {
            isLeftEdgeDamaged = true;
            Debug.Log("Left edge damaged, notifying neighbor");
            leftNeighbor.NotifyRightEdgeDamaged();
        }
        
        // Правый край
        if (localHitPoint.x > edgeThreshold && !isRightEdgeDamaged && rightNeighbor != null)
        {
            isRightEdgeDamaged = true;
            Debug.Log("Right edge damaged, notifying neighbor");
            rightNeighbor.NotifyLeftEdgeDamaged();
        }
    }

    public void NotifyLeftEdgeDamaged()
    {
        if (isFullyDestroyed) return; // Если уже разрушена, игнорируем
        
        isLeftEdgeDamaged = true;
        UpdateVisualState();
    }
    
    public void NotifyRightEdgeDamaged()
    {
        if (isFullyDestroyed) return; // Если уже разрушена, игнорируем
        
        isRightEdgeDamaged = true;
        UpdateVisualState();
    }

    void UpdateVisualState()
    {
        // Сначала скрываем все
        SetAllVisualsInactive();
        
        if (isFullyDestroyed)
        {
            if (destroyedVisual != null) destroyedVisual.SetActive(true);
            
            // Включаем эффект разрушения один раз
            if (destructionEffect != null && !destructionEffectPlayed)
            {
                destructionEffect.SetActive(true);
                destructionEffectPlayed = true;
            }
            return;
        }
        
        float healthPercent = currentHealth / maxHealth;
        
        // Определяем какое состояние показывать
        if (healthPercent > 0.6f)
        {
            // Целое состояние с возможными повреждениями краев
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
            // Поврежденное состояние
            if (damagedVisual != null) damagedVisual.SetActive(true);
            else if (intactVisual != null) intactVisual.SetActive(true);
        }
        else if (healthPercent > 0f)
        {
            // Сильно поврежденное состояние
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
        
        // Делаем проходимым
        if (becomesPassableWhenDestroyed && mainCollider != null)
        {
            mainCollider.isTrigger = true;
        }
        
        UpdateVisualState();
        
        // Уведомляем соседей о нашем разрушении
        leftNeighbor?.OnNeighborDestroyed(false);
        rightNeighbor?.OnNeighborDestroyed(true);
    }

    public void OnNeighborDestroyed(bool neighborOnLeft)
    {
        if (isFullyDestroyed) return; // Если уже разрушена, игнорируем
        
        if (neighborOnLeft)
        {
            // Сосед слева разрушен
            isLeftEdgeDamaged = true;
        }
        else
        {
            // Сосед справа разрушен
            isRightEdgeDamaged = true;
        }
        
        UpdateVisualState();
    }

    // Для ремонта
    public void Repair(float repairAmount)
    {
        if (isFullyDestroyed) return;
        
        currentHealth = Mathf.Min(maxHealth, currentHealth + repairAmount);
        
        // Восстанавливаем края при полном ремонте
        if (currentHealth >= maxHealth)
        {
            isLeftEdgeDamaged = false;
            isRightEdgeDamaged = false;
        }
        
        UpdateVisualState();
        
        // Восстанавливаем коллайдер
        if (currentHealth > 0 && mainCollider != null)
        {
            mainCollider.isTrigger = false;
        }
        
        // Сбрасываем флаг эффекта разрушения при ремонте
        destructionEffectPlayed = false;
    }

    // Геттеры для проверки состояния
    public bool IsFullyDestroyed() => isFullyDestroyed;
    public bool IsLeftEdgeDamaged() => isLeftEdgeDamaged;
    public bool IsRightEdgeDamaged() => isRightEdgeDamaged;
    public float GetHealthPercent() => currentHealth / maxHealth;
}