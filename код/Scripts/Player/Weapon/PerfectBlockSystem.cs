using UnityEngine;

public class PerfectBlockSystem : MonoBehaviour
{
    [Header("Perfect Block Settings")]
    [SerializeField] private float perfectBlockWindow = 0.3f;
    
    public Parameters parameters;
    
    private float enemyAttackStartTime = 0f;
    private bool isPerfectBlockWindowActive = false;

    public void Initialize(Parameters playerParameters)
    {
        parameters = playerParameters;
    }

    public void UpdateSystem()
    {
        UpdatePerfectBlockWindow();
    }

    private void UpdatePerfectBlockWindow()
    {
        // Автоматически закрываем окно через заданное время
        if (isPerfectBlockWindowActive && Time.time - enemyAttackStartTime > perfectBlockWindow)
        {
            isPerfectBlockWindowActive = false;
        }
    }



    public void ExecutePerfectBlock()
    {
        /*isPerfectBlockWindowActive = false;
        
        // Прерываем атаку врага
        if (parameters.enemy != null)
        {
            Enemy enemy = parameters.enemy.GetComponent<Enemy>();
            enemy?.InterruptAttack();
        }*/
    }

    // Вызывается когда видим, что враг начал атаку (через визуальные подсказки)
    public void OnEnemyAttackIndicatorShown()
    {
        enemyAttackStartTime = Time.time;
        isPerfectBlockWindowActive = true;
    }
}