using UnityEngine;

public class FragmentCleanup : MonoBehaviour
{
    public float lifetime = 5f;
    private float timer = 0f;
    
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
    
    // Опционально: визуальный эффект исчезновения
    void OnDestroy()
    {
        // Можно добавить эффекты: частицы, fade out и т.д.
    }
}