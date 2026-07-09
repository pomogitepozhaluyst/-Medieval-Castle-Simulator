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
        
        if (isPerfectBlockWindowActive && Time.time - enemyAttackStartTime > perfectBlockWindow)
        {
            isPerfectBlockWindowActive = false;
        }
    }



    public void ExecutePerfectBlock()
    {
        
    }

    
    public void OnEnemyAttackIndicatorShown()
    {
        enemyAttackStartTime = Time.time;
        isPerfectBlockWindowActive = true;
    }
}